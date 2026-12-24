@echo off

call :proc .\JRE-min\bin\java.exe -cp .;json-simple-1.1.1.jar JavaWorker
call :proc .\JRE-min\bin\java.exe -cp .;json-simple-1.1.1.jar;joni-2.2.12.jar;jcodings-1.0.67.jar JoniWorker
call :proc .\JRE-min\bin\java.exe -cp .;json-simple-1.1.1.jar;safere-1.2.0.jar SafeREWorker
call :proc .\JRE-min\bin\java.exe -cp .;json-simple-1.1.1.jar;re2j-1.9.jar RE2JWorker
call :proc .\JRE-min\bin\java.exe -cp .;json-simple-1.1.1.jar;reggie-0.5.0.jar;asm-9.9.1.jar;asm-commons-9.9.1.jar;asm-util-9.9.1.jar ReggieWorker
call :proc .\JRE-min\bin\java.exe -cp .;json-simple-1.1.1.jar;regulator-2.4.jar;slice-2.15.jar RegulatorWorker
call :proc .\JRE-min\bin\java.exe -cp .;json-simple-1.1.1.jar;corvus-regex-ecma262-0.1.4.jar CorvusEcma262Worker

goto :eof
:proc
@echo -------
@echo { "kind" : "Java", "pattern" : "(a)(b?)(c)?(d)", "text" : "ad" } | %*
@echo { "kind" : "Java", "pattern" : "(?<na>a)(?<nb>b?)(?<nc>c)?(?<nd>d)", "text" : "ad" } | %*
@echo { "kind" : "Java", "pattern" : "(?<na>a)(b)(?<nc>c)(d)", "text" : "abcd" } | %*
exit /b
