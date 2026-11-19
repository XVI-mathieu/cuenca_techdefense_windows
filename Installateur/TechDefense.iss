; Script Inno Setup - installateur de l'application Windows TechDefense (back-office)
#define MyAppName "TechDefense Back Office"
#define MyAppVersion "1.2"
#define MyAppPublisher "Mathieu Cuenca"
#define MyAppExeName "cuenca_boutique.exe"
; Fichiers compilés à installer (remplis par compiler_installateur.bat depuis bin\Release)
#define BinDir "Fichiers"

[Setup]
AppId={{3F6B1D84-5C27-4E9A-A1B0-7D42C8E95F10}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\TechDefense
DefaultGroupName=TechDefense
SetupIconFile=logo.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
OutputDir=Sortie
OutputBaseFilename=Setup_TechDefense
Compression=lzma
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest

[Languages]
Name: "french"; MessagesFile: "compiler:Languages\French.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "{#BinDir}\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BinDir}\{#MyAppExeName}.config"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BinDir}\*.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "logo.ico"; DestDir: "{app}"; Flags: ignoreversion
Source: "LISEZ-MOI.txt"; DestDir: "{app}"; Flags: ignoreversion isreadme
; script de la base, à importer dans MySQL (phpMyAdmin) avant la première utilisation
Source: "..\BaseDeDonnees\cuenca_techdefense.sql"; DestDir: "{app}\sql"; Flags: ignoreversion
; réglages de connexion MySQL : créés une seule fois, jamais écrasés ni supprimés (mot de passe éventuel)
Source: "connexion.ini"; DestDir: "{userappdata}\TechDefense"; Flags: onlyifdoesntexist uninsneveruninstall

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\logo.ico"
Name: "{group}\Réglages de connexion MySQL"; Filename: "notepad.exe"; Parameters: """{userappdata}\TechDefense\connexion.ini"""
Name: "{group}\Désinstaller {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\logo.ico"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#MyAppName}}"; Flags: nowait postinstall skipifsilent
