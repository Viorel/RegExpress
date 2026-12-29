@set W="zig-out\bin\Regex_ZigWorker.exe"
@echo { "pattern": ".", "text": "abc" } | %W%
@echo { "pattern": "(.)", "text": "abc" } | %W%
