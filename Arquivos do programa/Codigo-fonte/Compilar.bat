@echo off
setlocal EnableExtensions DisableDelayedExpansion
pushd "%~dp0" || exit /b 1
set "RELEASE=0"
for /f "tokens=1,2,3" %%A in ('call "%SystemRoot%\System32\reg.exe" query "HKLM\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" /v Release /reg:64 2^>nul') do if /i "%%A"=="Release" if /i "%%B"=="REG_DWORD" set /a RELEASE=%%C >nul 2>&1
if %RELEASE% LSS 528040 goto :framework
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" goto :compiler
if not exist "PSHIGORLINS.cs" goto :files
if not exist "compilar.rsp" goto :files
if not exist "PSHL.ico" goto :files
echo Compilando o codigo-fonte C# em x64...
if exist "PSHIGORLINS.build.exe" del /q "PSHIGORLINS.build.exe"
if exist "PSHIGORLINS.build.exe" goto :falha
"%CSC%" @compilar.rsp > "compilacao.log" 2>&1
set "BUILD_RESULT=%ERRORLEVEL%"
type "compilacao.log"
if not "%BUILD_RESULT%"=="0" goto :falha
if not exist "PSHIGORLINS.build.exe" goto :falha
if not exist "..\PSHIGORLINS_6.1.exe.config" goto :files
move /y "PSHIGORLINS.build.exe" "..\PSHIGORLINS_6.1.exe" >nul
if errorlevel 1 goto :falha
if not exist "..\PSHIGORLINS_6.1.exe" goto :falha
echo EXE gerado na pasta Arquivos do programa.
if /i not "%~1"=="/sem-pausa" pause
popd
exit /b 0
:compiler
echo Compilador C# do .NET Framework nao localizado.
echo Baixe o Developer Pack ou ferramentas de desenvolvimento oficiais.
"%SystemRoot%\System32\choice.exe" /C SN /N /M "Abrir pagina oficial? [S/N] "
if errorlevel 2 goto :falha
start "" "https://dotnet.microsoft.com/pt-br/download/dotnet-framework/net48"
goto :falha
:framework
echo ATENCAO: necessario .NET Framework 4.8 ou superior.
"%SystemRoot%\System32\choice.exe" /C SN /N /M "Abrir download oficial Microsoft? [S/N] "
if errorlevel 2 goto :falha
start "" "https://dotnet.microsoft.com/pt-br/download/dotnet-framework/net48"
goto :falha
:files
echo Arquivos de compilacao ausentes. Extraia o ZIP completo.
:falha
if exist "PSHIGORLINS.build.exe" del /q "PSHIGORLINS.build.exe"
echo Consulte compilacao.log, se disponivel.
echo A compilacao nao foi concluida. Nao distribua um EXE antigo como novo.
if /i not "%~1"=="/sem-pausa" pause
popd
exit /b 1
