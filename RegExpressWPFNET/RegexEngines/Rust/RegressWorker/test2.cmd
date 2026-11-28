@echo { "use_builder" : true, "pattern" : ".", "text" : "abc", "options" : { "unicode" : true } } | ".\target\release\RustRegressWorker.exe"
@echo { "use_builder" : true, "pattern" : "(.)", "text" : "abc", "options" : { "unicode" : true } } | ".\target\release\RustRegressWorker.exe"
@echo { "use_builder" : true, "pattern" : "(?<na>.)", "text" : "abc", "options" : { "unicode" : true } } | ".\target\release\RustRegressWorker.exe"

