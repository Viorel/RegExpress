@echo { "pattern" : "(a)(b?)(c)?(d)", "text" : "ad", "flags": "g", "func" : "matchAll" } | "..\QuickJsWorker\QuickJs\qjs.exe" RE2JSWorker.js
@echo { "pattern" : "(?<na>a)(?<nb>b?)(?<nc>c)?(?<nd>d)", "text" : "ad", "flags": "g", "func" : "matchAll" } | "..\QuickJsWorker\QuickJs\qjs.exe" RE2JSWorker.js
