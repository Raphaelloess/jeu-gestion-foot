@echo off
rem Le lanceur de simu pour Windows : simu <commande>
rem NON ESSAYE : ce fichier a ete ecrit sans machine Windows pour le lancer.
setlocal
chcp 65001 >nul
set "GUIDE=operations\guides\01-installer-le-necessaire.md"

where dotnet >nul 2>nul
if errorlevel 1 (
  echo ERREUR : .NET n'est pas installé sur cet ordinateur ^(le programme « dotnet » est introuvable^).
  echo Ce qu'il faut faire : installer le kit .NET 10 ^(voir le guide %GUIDE%, écrit pour le Mac^), puis relancer la même commande.
  exit /b 1
)

set DOTNET_CLI_TELEMETRY_OPTOUT=1
set DOTNET_NOLOGO=1
set DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1

pushd "%~dp0"
set "VERSION="
for /f "delims=" %%v in ('dotnet --version 2^>nul') do set "VERSION=%%v"
if not "%VERSION:~0,5%"=="10.0." (
  echo ERREUR : ce programme a besoin du kit .NET 10 ^(un numéro qui commence par 10.0.^).
  echo Version trouvée sur cet ordinateur : %VERSION%
  echo Ce qu'il faut faire : installer le kit .NET 10, puis relancer la même commande.
  popd
  exit /b 1
)

rem Sous Windows, on prepare a chaque lancement : c'est plus lent, mais plus simple.
if not exist sorties mkdir sorties
dotnet build src\Commande\Commande.csproj -c Release --nologo -v quiet > sorties\preparation.txt 2>&1
if errorlevel 1 (
  echo ERREUR : la préparation du programme a échoué ^(le code ne compile pas^).
  echo Copie ce message et donne-le au CEO. Le détail est dans : sorties\preparation.txt
  popd
  exit /b 1
)

dotnet src\Commande\bin\Release\net10.0\Commande.dll %*
set "CODE=%ERRORLEVEL%"
popd
exit /b %CODE%
