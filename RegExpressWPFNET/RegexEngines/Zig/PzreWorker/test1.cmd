@echo { "pattern": ".", "text": "abc", "flags": { } } | "zig-out\bin\ZigPzreWorker.exe"
@echo { "pattern": "(.)", "text": "abc", "flags": { } } | "zig-out\bin\ZigPzreWorker.exe"
@echo { "pattern": "(?<na>.)", "text": "abc", "flags": { } } | "zig-out\bin\ZigPzreWorker.exe"
