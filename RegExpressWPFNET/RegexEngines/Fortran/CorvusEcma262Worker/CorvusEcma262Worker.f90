    !  CorvusEcma262Worker.f90
    !
    !  FUNCTIONS:
    !  CorvusEcma262Worker - Entry point of console application.
    !

    !****************************************************************************
    !
    !  PROGRAM: CorvusEcma262Worker
    !
    !  PURPOSE:  Entry point for the console application.
    !
    !****************************************************************************

    program CorvusEcma262Worker

    use, intrinsic :: iso_fortran_env, &
        only: int64, stdin => input_unit, &
        stdout => output_unit, &
        stderr => error_unit

    implicit none

    block

        use corvus_regex_ecma262

        character (:), allocatable :: pattern, text, flags, step_limit_s, result
        character(:), allocatable :: errmsg
        type(regex_t) :: re
        type(match_t), allocatable :: groups(:, :)
        type(match_t) :: match
        integer :: stat, match_index, group_index

        call read_line( stdin, pattern)
        call read_line( stdin, text)
        call read_line( stdin, flags)

        pattern = replace_all( pattern, CHAR(27) // "r", CHAR(13))
        pattern = replace_all( pattern, CHAR(27) // "n", CHAR(10))

        text = replace_all( text, CHAR(27) // "r", CHAR(13))
        text = replace_all( text, CHAR(27) // "n", CHAR(10))

        !print *, pattern
        !print *, text
        !print *, flags
        
        ! parse pattern

        call re%compile(pattern, flags, stat=stat, errmsg=errmsg) ! TODO: more arguments

        if( stat /= CRE_OK) then
            write( stderr, "('Error #', i0, ': ', at)") stat, errmsg
            stop
        end if

        ! names
        
        do group_index = 1, re%group_name_count()
            write( stdout, "('n ', i0, ' ', at)") group_index, re%group_name( group_index)
        end do

        ! find all matches and groups
        
        call re%exec_all( text, groups, stat, errmsg)

        if( stat /= CRE_OK) then
            write( stderr, "('Error #', i0, ': ', at)") stat, errmsg
            stop
        end if
        
        ! output matches and groups

        do match_index = 1, size( groups, 2)
            match = groups( 0, match_index)

            write( stdout, "('m ', i0, ' ', i0)") match%start, match%end

            do group_index = 1, re%group_count()
                match = groups( group_index, match_index)

                if( .not. match%matched) then
                    write( stdout, "('g ', i0, ' ', i0)") -1, -1
                else
                    write( stdout, "('g ', i0, ' ', i0)") match%start, match%end
                endif
            end do
        end do

    end block

    stop

    contains

    subroutine read_line(unit, line) ! https://stackoverflow.com/questions/31084087/using-a-deferred-length-character-string-to-read-user-input

    integer, intent(in) :: unit
    character(:), intent(out), allocatable :: line

    integer :: stat
    character(512) :: buffer
    integer :: size

    line = ""

    do
        read (unit, "(a)", advance='no', iostat=stat, size=size) buffer

        if (stat > 0) then
            write(stderr, *) "error reading line"
            stop
        end if

        line = line // buffer(:size)

        if (stat < 0) return ! end
    end do

    end subroutine read_line

    function replace_all(str, old, new) result(replaced) ! https://learnxbyexample.com/fortran/string-functions/

    character(len=*), intent(in) :: str, old, new
    character(len=:), allocatable :: replaced
    integer :: i
    replaced = str
    do i = 1, len(str) - len(old) + 1
        if (replaced(i:i+len(old)-1) == old) then
            replaced = replaced(:i-1) // new // replaced(i+len(old):)
        end if
    end do

    end function replace_all

    end program CorvusEcma262Worker
