@echo { "pattern" : "(a)(b?)(c)?(d)", "text" : "ad", "options" : { "FindAll" : true } } | ".\target\release\RustyExpressionsWorker.exe"
@echo { "pattern" : "(?<na>a)(?<nb>b?)(?<nc>c)?(?<nd>d)", "text" : "ad", "options" : { "FindAll" : true } } | ".\target\release\RustyExpressionsWorker.exe"
@echo { "pattern" : "(?@a)(?@b?)(?@c)?(?@d)", "text" : "ad", "options" : { "FindAll" : true } } | ".\target\release\RustyExpressionsWorker.exe"

