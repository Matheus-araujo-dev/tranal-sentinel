{ Fecha a pasta do app: administradores e sistema com controle total, usuários
  só leem e executam.

  Incluído dentro do [Code] do tranal-sentinel.iss e do teste
  (testes\proteger-pasta-teste.iss): os dois rodam o mesmo código.

  Por quê: fora do disco do Windows, "E:\Program Files" herda da raiz o
  "Modificar" para "Usuários autenticados". O app abre como administrador no
  logon, sem UAC: quem troca o .exe (ou põe uma DLL ao lado) vira administrador. }

function RodarIcacls(const Caminho, Parametros: String): Boolean;
var
  Codigo: Integer;
begin
  { /L: num atalho de pasta ou de arquivo, mexe no atalho e nunca no destino. }
  Result := Exec(ExpandConstant('{sys}\icacls.exe'), '"' + Caminho + '" ' + Parametros + ' /L /Q', '',
                 SW_HIDE, ewWaitUntilTerminated, Codigo) and (Codigo = 0);
  if not Result then
    Log('icacls recusou (código ' + IntToStr(Codigo) + '): ' + Caminho + ' ' + Parametros);
end;

{ O que já estava na pasta (atualização) volta a só herdar dela. O dono também
  muda: dono de arquivo pode refazer a permissão. Os atalhos (reparse point) têm
  a própria permissão trocada, mas ninguém entra neles. }
procedure ReporHeranca(const Pasta: String);
var
  Item: TFindRec;
  Caminho: String;
begin
  if not FindFirst(AddBackslash(Pasta) + '*', Item) then
    Exit;
  try
    repeat
      if (Item.Name <> '.') and (Item.Name <> '..') then
      begin
        Caminho := AddBackslash(Pasta) + Item.Name;
        RodarIcacls(Caminho, '/setowner *S-1-5-32-544');
        RodarIcacls(Caminho, '/reset');
        if ((Item.Attributes and FILE_ATTRIBUTE_DIRECTORY) <> 0) and
           ((Item.Attributes and FILE_ATTRIBUTE_REPARSE_POINT) = 0) then
          ReporHeranca(Caminho);
      end;
    until not FindNext(Item);
  finally
    FindClose(Item);
  end;
end;

{ Só a pasta do app é fechada. O destino pode vir de fora da regra do
  PastaNoGrupo (o /DIR= da linha de comando), e fechar uma pasta com outros
  arquivos tiraria o acesso do dono a eles. Se algo falhar, a instalação
  segue: o app confere a pasta ao abrir e avisa. }
function ProtegerPasta(const Pasta, NomeEsperado: String): Boolean;
var
  Item: TFindRec;
begin
  Result := False;
  if CompareText(ExtractFileName(RemoveBackslashUnlessRoot(Pasta)), NomeEsperado) <> 0 then
  begin
    Log('Permissão não alterada (não é a pasta do app): ' + Pasta);
    Exit;
  end;
  if not FindFirst(RemoveBackslashUnlessRoot(Pasta), Item) then
  begin
    Log('Permissão não alterada (a pasta não existe): ' + Pasta);
    Exit;
  end;
  FindClose(Item);
  if (Item.Attributes and FILE_ATTRIBUTE_REPARSE_POINT) <> 0 then
  begin
    Log('Permissão não alterada (a pasta é um atalho para outra): ' + Pasta);
    Exit;
  end;

  { O /reset tira as permissões postas à mão, que o /inheritance:r não tira.
    Os grupos vão pelo SID: o nome muda com o idioma do Windows. }
  RodarIcacls(Pasta, '/setowner *S-1-5-32-544');
  RodarIcacls(Pasta, '/reset');
  Result := RodarIcacls(Pasta, '/inheritance:r /grant:r *S-1-5-32-544:(OI)(CI)F *S-1-5-18:(OI)(CI)F *S-1-5-32-545:(OI)(CI)RX');
  if Result then
  begin
    ReporHeranca(Pasta);
    Log('Pasta do app fechada para quem não é administrador: ' + Pasta);
  end;
end;
