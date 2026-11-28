@echo { "pattern" : "(.)", "text" : "abc", "options" : {  } } | ".\target\release\RustyExpressionsWorker.exe"
@echo { "pattern" : "(.)(?<n1>.)(.)(?<n2>.)", "text" : "abcd", "options" : { "CAPTURE_GROUP": false, "FindAll" : true } } | ".\target\release\RustyExpressionsWorker.exe"
@echo { "pattern" : "(.)(?<n1>.)(.)(?<n2>.)", "text" : "abcd", "options" : { "CAPTURE_GROUP": true, "FindAll" : true } } | ".\target\release\RustyExpressionsWorker.exe"

