@echo off
setlocal
cd /d "%~dp0..\.."
set "framework=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
set "src=My project\Assets\SideChairFighters\Scripts"
if not defined SCF_UNITY_EDITOR set "SCF_UNITY_EDITOR=%ProgramFiles%\Unity\Hub\Editor\6000.7.0f1\Editor"
set "mono=%SCF_UNITY_EDITOR%\Data\MonoBleedingEdge"
set "out=Build\VoiceProbe"
if not exist "%out%" mkdir "%out%"
"%mono%\bin\mono.exe" "%mono%\lib\mono\4.5\mcs.exe" -sdk:4.7.2 -target:library -out:"%out%\Voice.dll" ^
  "%src%\Voice\SpeechGate.cs" "%src%\Voice\VoskRecognizer.cs" "%src%\Voice\VoiceFiles.cs" "%src%\Commands\GermanCommands.cs" || exit /b 1
"%framework%\csc.exe" /nologo /target:exe /r:"%out%\Voice.dll" ^
  /r:"%framework%\System.Runtime.WindowsRuntime.dll" /r:"%framework%\System.Runtime.dll" ^
  /r:"%framework%\System.Runtime.InteropServices.WindowsRuntime.dll" ^
  /r:"%SystemRoot%\System32\WinMetadata\Windows.Media.winmd" ^
  /r:"%SystemRoot%\System32\WinMetadata\Windows.Foundation.winmd" ^
  /r:"%SystemRoot%\System32\WinMetadata\Windows.Storage.winmd" ^
  /out:"%out%\VoiceProbe.exe" "%~dp0VoiceProbe.cs" || exit /b 1
"%out%\VoiceProbe.exe" %*
