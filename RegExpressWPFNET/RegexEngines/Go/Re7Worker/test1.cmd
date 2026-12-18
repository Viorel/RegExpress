@echo off
set PROG=Re7Worker.exe
echo { "syntax" : "regexp", "pattern" : "z", "Text" : "abc" } | %PROG%
echo { "syntax" : "regexp", "pattern" : ".", "Text" : "abc" } | %PROG%
echo { "syntax" : "regexp", "pattern" : "(.)", "Text" : "abc" } | %PROG%

echo { "syntax" : "ecma", "pattern" : "z", "Text" : "abc" } | %PROG%
echo { "syntax" : "ecma", "pattern" : ".", "Text" : "abc" } | %PROG%
echo { "syntax" : "ecma", "pattern" : "(.)", "Text" : "abc" } | %PROG%
