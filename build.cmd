@echo off
setlocal
cd /d "%~dp0"
set "fx=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
set "mode=/target:winexe /main:Program /out:CodexPromptBar.exe"
if "%~1"=="test" set "mode=/define:TEST /target:exe /main:Checks /out:Checks.exe"
if "%~1"=="editor" set "mode=/define:TEST /target:exe /main:PromptBar /out:TestBar.exe"
"%fx%\csc.exe" /nologo /platform:x64 /codepage:65001 /optimize+ %mode% /r:"%fx%\WPF\UIAutomationClient.dll" /r:"%fx%\WPF\UIAutomationTypes.dll" /r:"%fx%\WPF\WindowsBase.dll" /r:System.Web.Extensions.dll *.cs
exit /b %errorlevel%
