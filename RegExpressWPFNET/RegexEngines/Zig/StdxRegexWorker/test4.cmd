@echo { "pattern": ".{22}", "text": "abc", "options" : { "storageSize" : 1000 } } | "zig-out\bin\StdxRegexWorker.exe"
@echo { "pattern": ".{22}", "text": "abc", "options" : { "storageSize" : 10000 } } | "zig-out\bin\StdxRegexWorker.exe"

