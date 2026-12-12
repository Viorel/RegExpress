@echo off

call :proc .\JRE-min\bin\java.exe -cp .;json-simple-1.1.1.jar JavaWorker
call :proc .\JRE-min\bin\java.exe -cp .;json-simple-1.1.1.jar;joni-2.2.12.jar;jcodings-1.0.67.jar JoniWorker
call :proc .\JRE-min\bin\java.exe -cp .;json-simple-1.1.1.jar;safere-1.2.0.jar SafeREWorker
call :proc .\JRE-min\bin\java.exe -cp .;json-simple-1.1.1.jar;re2j-1.9.jar RE2JWorker
call :proc .\JRE-min\bin\java.exe -cp .;json-simple-1.1.1.jar;reggie-0.5.0.jar;asm-9.9.1.jar;asm-commons-9.9.1.jar;asm-util-9.9.1.jar ReggieWorker

goto :eof
:proc
@echo -------
@echo { "pattern" : ".", "text" : "a" } | %*
@echo { "pattern" : "(.)", "text" : "a" } | %*
@echo { "pattern" : "(?<na>.)", "text" : "a" } | %*
exit /b
