@echo { "Pattern" : ".", "Text" : "abc", "Flags" : "" } | GoEcmaRegexp.exe
@echo { "Pattern" : "(.)", "Text" : "abc", "Flags" : "" } | GoEcmaRegexp.exe
@echo { "Pattern" : "(a)(b?)(c)?(d)", "Text" : "ad", "Flags" : "" } | GoEcmaRegexp.exe
@echo { "Pattern" : "(?<na>a)(?<nb>b?)(?<nc>c)?(?<nd>d)", "Text" : "ad", "Flags" : "" } | GoEcmaRegexp.exe
@echo { "Pattern" : "(a)(?<nb>b?)(c)?(d)", "Text" : "ad", "Flags" : "" } | GoEcmaRegexp.exe

