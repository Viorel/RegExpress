@echo { "pattern" : ".", "text" : "abc" } | "bin\Debug\net11.0\DotNET11Worker.exe"
@echo { "pattern" : "(.)", "text" : "abc" } | "bin\Debug\net11.0\DotNET11Worker.exe"
@echo { "pattern" : "(?<na>.)", "text" : "abc" } | "bin\Debug\net11.0\DotNET11Worker.exe"
