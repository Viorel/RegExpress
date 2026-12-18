@echo off
set PROG=Re7Worker.exe
echo { BAD | %PROG%
echo { "syntax" : "regexp", "pattern" : "BAD(", "Text" : "abc" } | %PROG%
echo { "syntax" : "regexp", "pattern" : ".", "Text" : "abc", "Unknown" : 1234 } | %PROG%
