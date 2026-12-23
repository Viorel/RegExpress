@echo off
set W="CorvusEcma262Worker.exe"
echo { "Pattern" : "(a)(b?)(c)?(d)", "Text" : "ad" } | %W%
echo { "Pattern" : "(?<na>a)(?<nb>b?)(?<nc>c)?(?<nd>d)", "Text" : "ad" } | %W%
