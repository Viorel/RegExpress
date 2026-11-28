@echo { "pattern" : "(a)(b?)(c)?(d)", "text" : "ad", "options" : { } } | ".\target\release\ReXileWorker.exe"
@echo { "pattern" : "(?<na>a)(?<nb>b?)(?<nc>c)?(?<nd>d)", "text" : "ad", "options" : { } } | ".\target\release\ReXileWorker.exe"
