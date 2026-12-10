@echo off
setlocal EnableExtensions DisableDelayedExpansion
title PSHIGORLINS - Ferramenta de Reparo Geral do Windows 6.1
pushd "%~dp0" || goto :sem_pasta
set "APP=%CD%\Arquivos do programa"
set "RELEASE=0"
cls
echo ==========================================================
echo       PSHIGORLINS - FERRAMENTA DE REPARO DO WINDOWS 6.1
echo ==========================================================
echo.
for /f "tokens=1,2,3" %%A in ('call "%SystemRoot%\System32\reg.exe" query "HKLM\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" /v Release /reg:64 2^>nul') do if /i "%%A"=="Release" if /i "%%B"=="REG_DWORD" set /a RELEASE=%%C >nul 2>&1
if %RELEASE% LSS 528040 goto :framework
if not exist "%APP%\PSHIGORLINS_6.1.exe.config" goto :arquivos
if exist "%APP%\PSHIGORLINS_6.1.exe" goto :abrir
if not exist "%APP%\Codigo-fonte\Compilar.bat" goto :arquivos
echo Primeiro acesso: o Windows vai gerar o executavel localmente.
echo O codigo C# esta disponivel para consulta.
echo Isso nao inicia nenhum reparo.
echo.
"%SystemRoot%\System32\choice.exe" /C SN /N /M "Gerar o programa agora? [S/N] "
if errorlevel 2 goto :fim
if not errorlevel 1 goto :falha
call "%APP%\Codigo-fonte\Compilar.bat" /sem-pausa
if errorlevel 1 goto :falha
:abrir
if not exist "%APP%\PSHIGORLINS_6.1.exe" goto :falha
echo Abrindo a ferramenta. Confirme a solicitacao de administrador.
start "PSHIGORLINS" /D "%APP%" "%APP%\PSHIGORLINS_6.1.exe"
if errorlevel 1 goto :falha
goto :fim
:framework
echo ATENCAO: necessario .NET Framework 4.8 ou superior.
echo Nao e necessario instalar C# separadamente.
"%SystemRoot%\System32\choice.exe" /C SN /N /M "Abrir download oficial Microsoft? [S/N] "
if errorlevel 2 goto :fim
if not errorlevel 1 goto :falha
start "" "https://dotnet.microsoft.com/pt-br/download/dotnet-framework/net48"
echo Instale o Runtime e abra este BAT novamente.
pause
goto :fim
:arquivos
echo Arquivos ausentes. Extraia o ZIP inteiro em uma pasta nova.
:falha
echo Nao foi possivel iniciar a ferramenta.
echo Se houve erro de compilacao, consulte Arquivos do programa\Codigo-fonte\compilacao.log.
pause
popd
exit /b 1
:sem_pasta
echo Nao foi possivel acessar a pasta do programa.
pause
exit /b 1
:fim
popd
exit /b 0
