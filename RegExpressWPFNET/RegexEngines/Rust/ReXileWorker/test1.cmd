@echo { "pattern" : ".", "text" : "abc", "options" : { } } | ".\target\release\ReXileWorker.exe"
@echo { "pattern" : "(.)", "text" : "abc", "options" : { } } | ".\target\release\ReXileWorker.exe"
@echo { "pattern" : "(?<na>.)", "text" : "abc", "options" : { } } | ".\target\release\ReXileWorker.exe"

