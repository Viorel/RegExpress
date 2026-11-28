@echo { "use_builder" : false, "pattern" : "(a)(b?)(c)?(d)", "text" : "ad", "options" : { } } | ".\target\release\RustFancyWorker.exe"
@echo { "use_builder" : false, "pattern" : "(?<a>a)(?<b>b?)(?<c>c)?(?<d>d)", "text" : "ad", "options" : { } } | ".\target\release\RustFancyWorker.exe"
