@echo { "pattern": ".", "text": "abc" } | "zig-out\bin\EziGexWorker.exe"
@echo { "pattern": "(.)", "text": "abc" } | "zig-out\bin\EziGexWorker.exe"
@echo { "pattern": "(?<na>.)", "text": "abc" } | "zig-out\bin\EziGexWorker.exe"
@echo { "pattern": "z", "text": "abc" } | "zig-out\bin\EziGexWorker.exe"
