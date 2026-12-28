; Teste do proteger-pasta.iss: roda o MESMO código do instalador numa pasta de
; teste e sai no InitializeSetup. Não instala, não copia arquivo, não grava no
; registro e não pede administrador. Quem chama é o provar-pasta.ps1.
;   proteger-pasta-teste.exe /VERYSILENT /PASTA="X:\...\Tranal Sentinel" /LOG="..."

#ifndef OutputDir
  #error Informe /DOutputDir
#endif

[Setup]
AppName=Teste da pasta do Sentinel
AppVersion=0
CreateAppDir=no
Uninstallable=no
PrivilegesRequired=lowest
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir={#OutputDir}
OutputBaseFilename=proteger-pasta-teste

[Code]
#include "..\proteger-pasta.iss"

function InitializeSetup(): Boolean;
begin
  if ProtegerPasta(ExpandConstant('{param:PASTA}'), 'Tranal Sentinel') then
    Log('RESULTADO: fechada')
  else
    Log('RESULTADO: nao alterada');
  Result := False;
end;
