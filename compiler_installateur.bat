@echo off
chcp 65001 >nul
rem Compile la solution en Release puis cree l'installateur Inno Setup.
rem Resultat : Installateur\Sortie\Setup_TechDefense.exe
cd /d "%~dp0"

set MSB="C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe"
set ISCC="C:\Program Files (x86)\Inno Setup 6\ISCC.exe"

if not exist %MSB% (
    echo MSBuild introuvable : installe Visual Studio ou corrige le chemin dans ce fichier.
    pause
    exit /b 1
)
if not exist %ISCC% (
    echo Inno Setup 6 introuvable : installe-le ou corrige le chemin dans ce fichier.
    pause
    exit /b 1
)

echo === 1/2 Compilation de la solution (Release) ===
%MSB% cuenca_techdefense.sln -p:Configuration=Release -v:m -nologo
if errorlevel 1 (
    echo Erreur de compilation.
    pause
    exit /b 1
)

echo.
echo === 2/2 Creation de l'installateur ===
if exist Installateur\Fichiers rmdir /S /Q Installateur\Fichiers
mkdir Installateur\Fichiers
copy /Y "cuenca_techdefense\bin\Release\cuenca_boutique.exe" Installateur\Fichiers\ >nul
copy /Y "cuenca_techdefense\bin\Release\cuenca_boutique.exe.config" Installateur\Fichiers\ >nul
copy /Y "cuenca_techdefense\bin\Release\*.dll" Installateur\Fichiers\ >nul

%ISCC% Installateur\TechDefense.iss
if errorlevel 1 (
    echo Erreur Inno Setup.
    pause
    exit /b 1
)

echo.
echo Termine : Installateur\Sortie\Setup_TechDefense.exe
echo Pour le mettre sur le site : copier ce fichier dans le dossier "outils" du site (voir LISEZ-MOI du site).
pause
