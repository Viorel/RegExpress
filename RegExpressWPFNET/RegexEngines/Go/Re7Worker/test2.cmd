@echo off
set PROG=Re7Worker.exe
@echo { "syntax" : "regexp", "Pattern" : "(a)(b?)(c)?(d)", "Text" : "ad" } | %PROG%
@echo { "syntax" : "regexp", "Pattern" : "(?<na>a)(?<nb>b?)(?<nc>c)?(?<nd>d)", "Text" : "ad" } | %PROG%

@echo { "syntax" : "ecma", "Pattern" : "(a)(b?)(c)?(d)", "Text" : "ad" } | %PROG%
@echo { "syntax" : "ecma", "Pattern" : "(?<na>a)(?<nb>b?)(?<nc>c)?(?<nd>d)", "Text" : "ad" } | %PROG%
