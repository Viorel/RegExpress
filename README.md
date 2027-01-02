# RegExpress

This is a collection of Regular Expression engines, a playground, and a comparison chart.

The comparison chart is an Excel file:

![Feature Matrix](FM.png)

<br/>

The Playground is a desktop application:

![Screenshot of RegExpress](Screenshot1.png)

<br/>

The following engines are included:

* **.NET**:
  * [_Regex_](https://learn.microsoft.com/en-us/dotnet/api/system.text.regularexpressions.regex?view=net-10.0) from .NET 11, .NET 10 and .NET Framework 4.8,
  * [_RE#_](https://www.nuget.org/packages/Resharp) 1.0.6,
  * [_Scout_](https://www.nuget.org/packages/Scout) 0.8.0,
  * [_Lokad.Utf8Regex_](https://www.nuget.org/packages/Lokad.Utf8Regex) 0.5.0,
  * [_GregsEx_](https://www.nuget.org/packages/GregsEx) 0.7.2,
  * [_Corvus.Regex.Ecma262_](https://www.nuget.org/packages/Corvus.Regex.Ecma262) 1.0.15,
  * [_FuzzyRegex_](https://www.nuget.org/packages/FuzzyRegex) 1.2.0,
  * [_Regine_](https://www.nuget.org/packages/Regine) 0.3.1.
* [**basic_regex**](https://docs.microsoft.com/en-us/cpp/standard-library/regex) class in C++:
  * MSVC _wregex_, 
  * GCC _wregex_,
  * [_SRELL_](https://www.akenotsuki.com/misc/srell/en/) _u8regex_ 2026.11,
  * [_SRELL linear_](https://www.akenotsuki.com/misc/srell/en/#linear) _u8regex_ 2026.09.
* [**Boost.Regex**](https://www.boost.org/library/1.93.0/regex/) from Boost C++ Libraries 1.93.0.
* [**PCRE2**](https://github.com/PCRE2Project/pcre2) Open Source Regex Library 10.50 (in C).
* [**RE2**](https://github.com/google/re2) Library 2025-11-05 from Google (in C++).
* [**Oniguruma**](https://github.com/kkos/oniguruma) Regular Expression Library 6.9.10 (in C++).
* [**SubReg**](https://github.com/mattbucknall/subreg) 2024-08-11 (in C).
* **JavaScript** [**RegExp**](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/RegExp):
  * Microsoft Edge [_WebView2_](https://docs.microsoft.com/en-us/microsoft-edge/webview2/), 
  * _V8_ \(via [Node.js](https://nodejs.org)\) 14.6.202,
  * [_QuickJs_](https://bellard.org/quickjs/) 2026-06-04,
  * [_SpiderMonkey_](https://spidermonkey.dev/) C145.0,
  * _JavaScriptCore_ (via [Bun 1.3.13](https://bun.sh/)[^1]),
  * [_RE2JS_](https://github.com/le0pard/re2js) 2.13.1,
  * [_Regex+_](https://github.com/slevithan/regex) 6.1.0,
  * [_Jint_](https://github.com/sebastienros/jint) 4.20.1.
* **VB RegExp**:
  * [**RegExp**](https://learn.microsoft.com/en-us/previous-versions/yab2dx62(v=vs.85)) object used in Publisher, Word, Excel, Access, VBScript,
  * [**tbRegExp**](https://github.com/GCuser99/tbRegExp) 1.7.0.0 for **twinBASIC**.
* [**Hyperscan**](https://github.com/intel/hyperscan) 5.4.2 from Intel (in C).
* [**Chimera**](http://intel.github.io/hyperscan/dev-reference/chimera.html), a hybrid of Hyperscan and PCRE 8.41 (in C).
* [**ICU Regular Expressions**](https://icu.unicode.org/) 79.1 (in C++).
* **Rust** 1.100.1:
  * [_regex_](https://crates.io/crates/regex) 1.13.2,
  * [_regex-lite_](https://crates.io/crates/regex-lite) 0.1.9,
  * [_fancy-regex_](https://crates.io/crates/fancy-regex) 0.22.0, 
  * [_regress_](https://crates.io/crates/regress) 0.12.0,
  * [_resharp_](https://crates.io/crates/resharp) 0.8.2,
  * [_anre_](https://crates.io/crates/regex-anre) 3.0.0,
  * [_real-regex_](https://crates.io/crates/real-regex) 2026.10.19,
  * [_java_regex_](https://crates.io/crates/java_regex) 0.1.0,
  * [_regexr_](https://crates.io/crates/regexr) 0.7.1,
  * [_rexile_](https://crates.io/crates/rexile) 0.7.4,
  * [_iregexp-rs_](https://github.com/strefethen/iregexp-rs) 0.1.0 (RFC 9485),
  * [_ferroni_](https://crates.io/crates/ferroni) 2.9.2,
  * [_rusty\_expressions_](https://crates.io/crates/rusty_expressions) 0.2.7,
  * [_derivre_](https://crates.io/crates/derivre) 0.3.13,
  * [_corvus-regex-ecma262_](https://crates.io/crates/corvus-regex-ecma262) 0.2.7.
* **Java** 26.0.2.1:
  * [_java.util.regex_](https://docs.oracle.com/en/java/javase/26/docs/api/java.base/java/util/regex/package-summary.html),
  * [_RE2/J_](https://github.com/google/re2j) 1.9 ,
  * [_SafeRE_](https://github.com/eaftan/safere) 1.2.0,
  * [_Reggie_](https://github.com/DataDog/java-reggie) 0.5.0,
  * [_Joni_](https://github.com/jruby/joni) 2.2.12,
  * [_regulator_](https://github.com/airlift/regulator) 2.5,
  * [_corvus-regex-ecma262_](https://github.com/corvus-dotnet/corvus-regex-ecma262-java) 0.1.4.
* [**Python**](https://www.python.org/) 3.15.3:
  * _re_,
  * [_regex_](https://pypi.org/project/regex) 2026.12.19,
  * [_real-regex_](https://pypi.org/project/real-regex/) 2026.12.0,
  * [_corvus-regex-ecma262_](https://pypi.org/project/corvus-regex-ecma262/) 0.2.5.
* [**D**](https://dlang.org/phobos/std_regex.html) 2.114.0 (*std.regex* module).
* [**Perl**](https://perldoc.perl.org/perlreref) 5.40.2 (Strawberry Perl).
* **Fortran** (Intel® Fortran Compiler 2026.2.0):
  * [_Forgex_](https://github.com/ShinobuAmasaki/forgex) 4.6,
  * [_Fregex_](https://github.com/jacobwilliams/fregex) 0.3.0, 
  * [_corvus-regex-ecma262_](https://github.com/corvus-dotnet/corvus-regex-ecma262-fortran) 0.2.5. 
* [**TRE**](https://github.com/laurikari/tre) 0.9.0 (in C).
* **tiny\-regex\-c** (in C):
  * [_kokke_](https://github.com/kokke/tiny-regex-c) 2021-02-15 (original),
  * [_rurban_](https://github.com/rurban/tiny-regex-c) 2022-06-21,
  * [_gyrovorbis_](https://github.com/gyrovorbis/tiny-regex-c) 2026-09-22.
* **Ada GNAT.Regpat** 26.0.0.
* [**TRegEx**](https://docwiki.embarcadero.com/Libraries/Florence/en/System.RegularExpressions) type (based on PCRE2) 29.0 (C++Builder, Delphi).
* [**QRegularExpression**](https://doc.qt.io/qt-6/qregularexpression.html) class (based on PCRE2) from Qt 6.9.3 (in C++).
* **Compile-time Regular Expressions (CTRE)**:
  * [_compile-time-regular-expressions_](https://github.com/hanickadot/compile-time-regular-expressions)[^2] 3.11.0 (in C++),
  * [_mregex_](https://github.com/iulian-rusu/mregex)[^2] 2026-10-29 (in C++).
* **GRETA** 2.6.4 (in C++).
* **Zig** 0.17.0:
  * [_zig-regex_](https://github.com/zig-utils/zig-regex) 0.5.6, 
  * [_mvzr_](https://github.com/mnemnion/mvzr) 0.3.13,
  * _PZRE_ 0.2.3,
  * [_ezi-gex_](https://github.com/shaik-abdul-thouhid/ezi-gex) 0.8.0,
  * [_zoptia0regex_](https://github.com/zoptia/zoptia0regex) 0.8.1,
  * [_z-regex_](https://github.com/carlos-sweb/z-regex) 1.0.1,
  * [_zregex_](https://github.com/jcollie/zregex) 2026.10.05,
  * [_regex.zig_](https://github.com/muhammad-fiaz/regex.zig) 0.0.2,
  * [_spectra_](https://github.com/pedronaugusto/spectra) 0.3.1,
  * [_stdx.regex_](https://github.com/c4milo/stdx) 0.14.0,
  * [_regex-zig_](https://github.com/BearzRobotics/regex-zig) 0.9.0,
* **Go** 1.27.4:
  * [_regexp_](https://pkg.go.dev/regexp) 1.27.4,
  * [_regexp2_](https://pkg.go.dev/github.com/dlclark/regexp2/v2) 2.13.2,
  * [_rexa_](https://pkg.go.dev/github.com/himclix/rexa) 0.1.0,
  * [_coregex_](https://pkg.go.dev/github.com/coregx/coregex) 0.12.30,
  * [_onigmo go-regexp_](https://pkg.go.dev/github.com/go-regexp/engine) 0.4.2,
  * [_tre_](https://pkg.go.dev/github.com/go-embedded-r/tre) 0.1.3,
  * [_go-ecma-regexp_](https://pkg.go.dev/github.com/faustbrian/go-ecma-regexp/v2) 2.0.2,
  * [_re7_](https://pkg.go.dev/github.com/tom96da/re7) 0.0.9,
  * [_corvus-regex-ecma262_](https://pkg.go.dev/github.com/corvus-dotnet/corvus-regex-ecma262-go) 0.1.6.
* **Dart** 3.14.1:
  * [_RegExp_](https://api.dart.dev/dart-core/RegExp-class.html),
  * [_oniguruma\_dart_](https://pub.dev/packages/oniguruma_dart) 1.0.1,
  * [_iregexp_](https://pub.dev/packages/iregexp) 0.3.0 (RFC 9485). 
* [**REAL**](https://github.com/RECHE23/real-regex) 2026.12.0 (in C++),
* [**PocketRegex**](https://github.com/pocket-libs/pocket-regex) 0.1.0 (in C).

## Running the playground

The program can be built using Visual Studio 2026 and .NET 10. 
The following Visual Studio workloads are required:

* .NET desktop development.
* Desktop development with C++.

Engines that require other software are precompiled, therefore no additional 
installations are required.

To build the program, open the **RegExpressWPFNET.slnx** solution. Right-click 
the **RegExpressWPFNET** project in Solution Explorer and select “Set as Startup Project”. 
Select “Rebuild Solution” from BUILD menu. Then the program can be started.


#### Details

* Principal GIT branch: **main**.
* Solution file: **RegExpressWPFNET.slnx**.
* Startup project: **RegExpressWPFNET**.
* Configurations: **“Debug, Any CPU”** or **“Release, Any CPU”**. The C++ projects use **“x64”**.
* .NET: **10**.
* Operating Systems: **Windows 11**, **Windows 10**.
* Main languages: C#, C++.

> [!NOTE]
> After loading the solution file in Visual Studio, make sure that 
> the **RegExpressWPFNET** project is set as Startup Project.

> [!NOTE]
> To avoid compilation errors after acquiring new releases, use the “Rebuild Solution” command 
instead of “Build Solution”.

#### Usage

Enter the pattern and text to textboxes. The results are updated automatically. 
The found matches are colourised.

Use the **Options** area to select and configure the Regular Expression engines.

Press the “➕” button to open more tabs. 

Currently the regular expressions are saved and loaded automatically.

<br/>

## Comparison chart

The comparison chart (“Feature Matrix”) is an Excel file showing the key differences between engines[^3]:

* [RegexFeatureMatrix.xlsx](RegexFeatureMatrix.xlsx)


<br/>


## Betterments

There is a notable advancement from several perspectives:

* [https://github.com/mitchcapper/RegExpress](https://github.com/mitchcapper/RegExpress)


[^1]: The **Bun** engine requires a modern 64-bit processor.
[^2]: The **CTRE** engines are available in selected environments only and cannot run without Visual Studio.
[^3]: The development of some included engines was almost certainly based on abnormal intelligence.

<br/>
<br/>
