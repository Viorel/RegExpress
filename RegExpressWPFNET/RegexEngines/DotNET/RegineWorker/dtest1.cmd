@echo off
@set WORKER="bin\Debug\net10.0\RegineWorker.exe"

echo { "pattern" : ".", "text" : "abc", "func" : "exec",     "options" : { "HasIndices" : true, "Global" : true } } | %WORKER%
echo { "pattern" : ".", "text" : "abc", "func" : "matchAll", "options" : { "HasIndices" : true, "Global" : true } } | %WORKER%
