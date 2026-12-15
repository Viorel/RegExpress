@echo off
@set WORKER="bin\Debug\net10.0\RegineWorker.exe"

echo { "pattern" : "(a)(b?)(c)?(d)", "text" : "ad", "func" : "matchAll", "options" : { "HasIndices" : true, "Global" : true } } | %WORKER%
echo { "pattern" : "(?<na>a)(?<nb>b?)(?<nc>c)?(?<nd>d)", "text" : "ad", "func" : "matchAll", "options" : { "HasIndices" : true, "Global" : true } } | %WORKER%
