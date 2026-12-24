@rem TODO: adjust the JDK_ROOT variable; See "Readme".
@set JDK_ROOT="T:\Limbaje\jdk-27"
"%JDK_ROOT%\bin\javac" -cp .;json-simple-1.1.1.jar JavaWorker.java
"%JDK_ROOT%\bin\javac" -cp .;json-simple-1.1.1.jar;re2j-1.9.jar RE2JWorker.java
"%JDK_ROOT%\bin\javac" -cp .;json-simple-1.1.1.jar;safere-1.2.0.jar SafeREWorker.java
"%JDK_ROOT%\bin\javac" -cp .;json-simple-1.1.1.jar;reggie-0.5.0.jar;asm-9.9.1.jar;asm-commons-9.9.1.jar;asm-util-9.9.1.jar ReggieWorker.java
"%JDK_ROOT%\bin\javac" -cp .;json-simple-1.1.1.jar;joni-2.2.12.jar;jcodings-1.0.67.jar JoniWorker.java
"%JDK_ROOT%\bin\javac" -cp .;json-simple-1.1.1.jar;regulator-2.4.jar;slice-2.15.jar RegulatorWorker.java
"%JDK_ROOT%\bin\javac" -cp .;json-simple-1.1.1.jar;corvus-regex-ecma262-0.1.4.jar CorvusEcma262Worker.java
