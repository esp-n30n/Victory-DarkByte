@echo off
rem Builds "VIctory DarkByte.exe" with the C# compiler that ships with Windows
rem (.NET Framework 4). Nothing to download.
rem   build.cmd                -> tools\launcher\VIctory DarkByte.exe
rem   build.cmd "C:\out\X.exe" -> that file
setlocal
set "HERE=%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
set "OUT=%~1"
if "%OUT%"=="" set "OUT=%HERE%VIctory DarkByte.exe"
set "ARGS=/nologo /target:winexe /optimize+ /codepage:65001 /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:System.Web.Extensions.dll"
set "ICON=%TEMP%\victory-darkbyte-icon.ico"
rem First without an icon, then the launcher draws its own icon and is built again with it.
"%CSC%" %ARGS% "/out:%OUT%" "%HERE%Launcher.cs" "%HERE%Strings.cs" || exit /b 1
"%OUT%" --write-icon "%ICON%"
if exist "%ICON%" (
  "%CSC%" %ARGS% "/win32icon:%ICON%" "/win32manifest:%HERE%app.manifest" "/out:%OUT%" "%HERE%Launcher.cs" "%HERE%Strings.cs" || exit /b 1
  del "%ICON%"
)
