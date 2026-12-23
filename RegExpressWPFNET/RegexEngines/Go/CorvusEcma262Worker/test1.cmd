@echo off
set W="CorvusEcma262Worker.exe"
echo { "pattern" : "z", "Text" : "abc" } | %W%
echo { "pattern" : ".", "Text" : "abc" } | %W%
echo { "pattern" : "(.)", "Text" : "abc" } | %W%
