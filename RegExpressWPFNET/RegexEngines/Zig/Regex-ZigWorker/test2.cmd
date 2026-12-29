@set W="zig-out\bin\Regex_ZigWorker.exe"
@echo { "pattern": "(a)(b?)(c)?(d)", "text": "ad", "options" : { "utf8" : true } } | %W%
@echo { "pattern": "(?<na>a)(?<nb>b?)(?<nc>c)?(?<nd>d)", "text": "ad", "options" : { "utf8" : true } } | %W%
@echo { "pattern": "(a)(?<n>b)", "text": "ab" } | %W%
