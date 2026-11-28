@echo { "use_builder" : true,  "pattern" : ".", "text" : "abc", "options" : { "unicode" : true, "fallback" : false } } | ".\target\release\RustRealRegexWorker.exe"
@echo { "use_builder" : true,  "pattern" : "(.)", "text" : "abc", "options" : { "unicode" : true, "fallback" : false } } | ".\target\release\RustRealRegexWorker.exe"

