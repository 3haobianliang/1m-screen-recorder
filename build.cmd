@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /unsafe /optimize+ /win32icon:rec.ico /out:LightRecorder.exe Capture.cs Media.cs Sound.cs UI.cs
exit /b %errorlevel%
