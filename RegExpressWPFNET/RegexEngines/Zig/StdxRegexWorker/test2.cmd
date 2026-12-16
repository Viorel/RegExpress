@echo { "pattern": "(a)(b?)(c)?(d)", "text": "adabcd" } | "zig-out\bin\StdxRegexWorker.exe"
@echo { "pattern": "(?<na>a)(?<nb>b?)(?<nc>c)?(?<nd>d)", "text": "adabcd" } | "zig-out\bin\StdxRegexWorker.exe"
@echo { "pattern": "(a)(?<n>b)", "text": "ab" } | "zig-out\bin\StdxRegexWorker.exe"
