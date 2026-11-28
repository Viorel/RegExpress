@echo { "pattern" : ".", "text" : "abc", "options" : { "Global" : true, "HasIndices" : true, "UnicodeVersion" : "Default" } } | "bin\Debug\net10.0\CorvusEcma262Worker.exe"
@echo { "pattern" : "(.)", "text" : "abc", "options" : { "Global" : true, "HasIndices" : true, "UnicodeVersion" : "Default" } } | "bin\Debug\net10.0\CorvusEcma262Worker.exe"
@echo { "pattern" : "(.)+", "text" : "abc", "options" : { "Global" : true, "HasIndices" : true, "UnicodeVersion" : "Default" } } | "bin\Debug\net10.0\CorvusEcma262Worker.exe"
