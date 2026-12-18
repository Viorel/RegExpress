@echo off
set PROG=Re7Worker.exe
rem LATIN SMALL LETTER I WITH CIRCUMFLEX (U+00EE), utf-8: C3 AE
echo { "syntax" : "regexp", "Pattern" : ".", "Text" : "a\u00EEc" } | %PROG%
rem PRETZEL (U+1F968), \uD83E\uDD68, utf-8: F0 9F A5 A8
echo { "syntax" : "regexp", "Pattern" : ".", "Text" : "a\uD83E\uDD68c" } | %PROG%

rem LATIN SMALL LETTER I WITH CIRCUMFLEX (U+00EE), utf-8: C3 AE
echo { "syntax" : "ecma", "Pattern" : ".", "Text" : "a\u00EEc", "Unicode" : true } | %PROG%
rem PRETZEL (U+1F968), \uD83E\uDD68, utf-8: F0 9F A5 A8
echo { "syntax" : "ecma", "Pattern" : ".", "Text" : "a\uD83E\uDD68c", "Unicode" : true } | %PROG%
