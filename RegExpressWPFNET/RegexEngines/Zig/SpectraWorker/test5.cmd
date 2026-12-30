@echo { "pattern": "..", "text": "abc", "options" : { "overlapping" : true } } | "zig-out\bin\SpectraWorker.exe"
@echo { "pattern": "a+|ba", "text": "aabaa", "options" : { "overlapping" : true } } | "zig-out\bin\SpectraWorker.exe"
