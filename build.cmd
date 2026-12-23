@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo Missing .NET Framework 4.x C# compiler.
  popd
  exit /b 1
)
if not exist build mkdir build
"%CSC%" /nologo /codepage:65001 /optimize+ /target:winexe /out:build\GiftSort.exe /resource:features8.bin,features.bin Sorter.cs Tracking.cs
set "STATUS=%ERRORLEVEL%"
if "%STATUS%"=="0" echo Built build\GiftSort.exe
popd
exit /b %STATUS%
