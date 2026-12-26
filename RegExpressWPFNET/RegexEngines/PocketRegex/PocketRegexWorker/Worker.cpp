// Worker.cpp : This file contains the 'main' function. Program execution begins and ends there.
//

#include "pch.h"

#include "BinaryReader.h"
#include "BinaryWriter.h"
#include "StreamWriter.h"
#include "Convert.h"
#include "CheckedCast.h"
#include "SEHFilter.h"

static int32_t PR_MAX_NESTING_variable = 250;
#define PR_MAX_NESTING ((const int32_t&)PR_MAX_NESTING_variable)

static uint64_t PR_STEP_LIMIT_variable = 10000000;
#define PR_STEP_LIMIT ((const uint64_t&)PR_STEP_LIMIT_variable)

// `PR_PATIENCE` not documented
//static uint64_t PR_PATIENCE_variable = 20000;
//#define PR_PATIENCE ((const uint64_t&)PR_PATIENCE_variable)

#define PR_IMPLEMENTATION
#define PR_STATIC
#include "./pocket-regex-min/pocketregex.h"


static void ProcessGroups( BinaryWriterA& outbw, const std::vector<pr_span>& groups, int r )
{
	if( r < 0 )
	{
		switch( r )
		{
		case PR_ELIMIT:
			throw std::exception( "Match failed: PR_ELIMIT" );
		case PR_ENOMEM:
			throw std::exception( "Match failed: PR_ENOMEM" );
		default:
			throw std::exception( std::format( "Match failed: {}", r ).c_str( ) );
		}
	}

	int group_count = r;

	outbw.WriteT<char>( 'm' );
	outbw.WriteT<int32_t>( group_count );

	for( int group_index = 0; group_index < group_count; ++group_index )
	{
		const pr_span& group = groups[group_index];

		outbw.WriteT<int64_t>( group.start );
		outbw.WriteT<int64_t>( group.end );
	}
}

static void DoMatch( BinaryWriterA& outbw, const std::string& pattern, const std::string& text, int compiling_flags, bool use_matching_flags, int matching_flags,
	std::optional<int32_t> opt_PR_MAX_NESTING, std::optional<uint64_t> opt_PR_STEP_LIMIT )
{
	DWORD code;
	char error_text[128] = "";

	__try
	{
		[&]( )
			{
				if( opt_PR_MAX_NESTING.has_value( ) )
				{
					PR_MAX_NESTING_variable = opt_PR_MAX_NESTING.value( );
				}

				if( opt_PR_STEP_LIMIT.has_value( ) )
				{
					PR_STEP_LIMIT_variable = opt_PR_STEP_LIMIT.value( );
				}

				pr_error err;

				pr_regex* re = pr_compile( pattern.c_str( ), pattern.length( ), compiling_flags, &err );

				if( re == nullptr )
				{
					throw std::exception( std::format( "Error at offset {}: {}.", err.offset, err.msg ).c_str( ) );
				}

				outbw.WriteT<char>( 'b' );

				{
					// names

					int name_count = pr_name_count( re );
					outbw.WriteT<char>( 'n' );
					outbw.WriteT<int32_t>( name_count );
					for( int i = 0; i < name_count; ++i )
					{
						int group_index = -1;
						const char* name = pr_name( re, i, &group_index );
						outbw.WriteT<int32_t>( group_index );
						outbw.Write( name );
					}
				}

				std::vector<pr_span> groups( 64 );

				if( !use_matching_flags )
				{
					pr_iter it = pr_begin( re, text.c_str( ), text.length( ) );
					int old_from = -1;

					for( ;;)
					{
						int r = pr_next( &it, groups.data( ), CheckedCast( groups.size( ) ) );

						if( r == PR_NONE ) break;

						const pr_span& group0 = groups[0];
						if( group0.start <= old_from ) throw std::exception( "No advance" );
						old_from = group0.start;

						ProcessGroups( outbw, groups, r );
					}
				}
				else
				{
					for( int from = 0; from <= text.length( );)
					{
						int r = pr_match( re, text.c_str( ), text.length( ), from, groups.data( ), CheckedCast( groups.size( ) ), matching_flags );

						if( r == PR_NONE ) break;

						ProcessGroups( outbw, groups, r );

						const pr_span& group0 = groups[0];
						int old_from = from;

						if( group0.start == group0.end )
						{
							// empty match

							uint32_t c;
							from = CheckedCast( group0.end + pr_get( text.c_str( ), text.length( ), group0.end, &c ) );
						}
						else
						{
							from = CheckedCast( group0.end );
						}

						if( from <= old_from ) throw std::exception( "No advance" );
					}
				}

				outbw.WriteT<char>( 'e' );
			}( );

		return;
	}
	__except( code = GetExceptionCode( ), SEHFilter( code, error_text, _countof( error_text ) ) )
	{
		// things done in filter
	}

	throw std::runtime_error( error_text );
}


int APIENTRY wWinMain( _In_ HINSTANCE hInstance,
	_In_opt_ HINSTANCE hPrevInstance,
	_In_ LPWSTR    lpCmdLine,
	_In_ int       nCmdShow )
{
	UNREFERENCED_PARAMETER( hPrevInstance );
	UNREFERENCED_PARAMETER( lpCmdLine );

	auto herr = GetStdHandle( STD_ERROR_HANDLE );
	if( herr == INVALID_HANDLE_VALUE )
	{
		auto lerr = GetLastError( );

		return 1;
	}

	StreamWriterA errwr( herr );

	auto hin = GetStdHandle( STD_INPUT_HANDLE );
	if( hin == INVALID_HANDLE_VALUE )
	{
		errwr.WriteString( "Cannot get STDIN" );

		return 2;
	}

	auto hout = GetStdHandle( STD_OUTPUT_HANDLE );
	if( hout == INVALID_HANDLE_VALUE )
	{
		errwr.WriteString( "Cannot get STDOUT" );

		return 3;
	}

	try
	{
		BinaryWriterA outbw( hout );
		BinaryReaderA inbr( hin );

		if( inbr.ReadByte( ) != 'b' ) throw std::runtime_error( "Invalid data [1]." );

		std::string pattern = inbr.ReadString( );
		std::string text = inbr.ReadString( );

		int compiling_flags = 0;
		if( inbr.ReadByte( ) ) compiling_flags |= PR_CASELESS;
		if( inbr.ReadByte( ) ) compiling_flags |= PR_MULTILINE;
		if( inbr.ReadByte( ) ) compiling_flags |= PR_DOTALL;
		if( inbr.ReadByte( ) ) compiling_flags |= PR_EXTENDED;
		if( inbr.ReadByte( ) ) compiling_flags |= PR_EXTENDED_MORE;
		if( inbr.ReadByte( ) ) compiling_flags |= PR_NO_CAPTURE;
		if( inbr.ReadByte( ) ) compiling_flags |= PR_UNGREEDY;
		if( inbr.ReadByte( ) ) compiling_flags |= PR_DUPNAMES;
		if( inbr.ReadByte( ) ) compiling_flags |= PR_UCP;
		if( inbr.ReadByte( ) ) compiling_flags |= PR_BYTES;
		if( inbr.ReadByte( ) ) compiling_flags |= PR_ANCHORED;
		if( inbr.ReadByte( ) ) compiling_flags |= PR_DOLLAR_END;
		if( inbr.ReadByte( ) ) compiling_flags |= PR_LITERAL;

		bool use_matching_flags = inbr.ReadByte( ) != 0;
		int matching_flags = 0;
		if( inbr.ReadByte( ) ) matching_flags |= PR_AT_START;
		if( inbr.ReadByte( ) ) matching_flags |= PR_NOT_EMPTY;
		if( inbr.ReadByte( ) ) matching_flags |= PR_NOT_EMPTY_AT_START;
		if( inbr.ReadByte( ) ) matching_flags |= PR_NOT_BOL;
		if( inbr.ReadByte( ) ) matching_flags |= PR_NOT_EOL;

		std::optional<int32_t> opt_PR_MAX_NESTING = inbr.ReadOptional<int32_t>( );
		std::optional<uint64_t> opt_PR_STEP_LIMIT = inbr.ReadOptional<uint64_t>( );

		if( inbr.ReadByte( ) != 'e' ) throw std::runtime_error( "Invalid data [2]." );

		DoMatch( outbw, pattern, text, compiling_flags, use_matching_flags, matching_flags, opt_PR_MAX_NESTING, opt_PR_STEP_LIMIT );

		return 0;
	}
	// the byte offset is already mentioned in the 'exc.what( )' message; example: "regex_error at 3: ..."
	//catch( const real::regex_error& exc )
	//{
	//	errwr.WriteStringF( "{}\r\nat byte offset {}", exc.what( ), exc.position( ) );

	//	return 11;
	//}
	catch( const std::exception& exc )
	{
		errwr.WriteString( exc.what( ) );

		return 12;
	}
	catch( ... )
	{
		errwr.WriteString( "Internal error" );

		return 14;
	}
}
