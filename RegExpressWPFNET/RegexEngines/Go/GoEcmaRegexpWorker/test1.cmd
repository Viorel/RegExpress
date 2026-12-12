@echo { "Pattern" : ".", "Text" : "abc", "Flags" : "" } | GoEcmaRegexpWorker.exe
@echo { "Pattern" : "(.)", "Text" : "abc", "Flags" : "" } | GoEcmaRegexpWorker.exe
@echo { "Pattern" : "(a)(b?)(c)?(d)", "Text" : "ad", "Flags" : "" } | GoEcmaRegexpWorker.exe
@echo { "Pattern" : "(?<na>a)(?<nb>b?)(?<nc>c)?(?<nd>d)", "Text" : "ad", "Flags" : "" } | GoEcmaRegexpWorker.exe
@echo { "Pattern" : "(a)(?<nb>b?)(c)?(d)", "Text" : "ad", "Flags" : "" } | GoEcmaRegexpWorker.exe

