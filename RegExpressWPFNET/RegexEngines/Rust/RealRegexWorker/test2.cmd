@echo { "use_builder" : true, "pattern" : "(a)(b?)(c)?(d)", "text" : "ad", "options" : { "unicode" : true } } | ".\target\release\RustRealRegexWorker.exe"
@echo { "use_builder" : true, "pattern" : "(?<na>a)(?<nb>b?)(?<nc>c)?(?<nd>d)", "text" : "ad", "options" : { "unicode" : true } } | ".\target\release\RustRealRegexWorker.exe"
