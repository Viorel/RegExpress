@echo { "pattern" : "(a)(b?)(c)?(d)", "text" : "ad", "options" : { "Global" : true, "HasIndices" : true, "UnicodeVersion" : "Default" } } | "bin\Debug\net10.0\CorvusEcma262Worker.exe"
@echo { "pattern" : "(?<na>a)(?<nb>b?)(?<nc>c)?(?<nd>d)", "text" : "ad", "options" : { "Global" : true, "HasIndices" : true, "UnicodeVersion" : "Default" } } | "bin\Debug\net10.0\CorvusEcma262Worker.exe"

