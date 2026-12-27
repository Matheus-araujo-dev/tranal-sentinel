# Prova da pasta do app, sem instalar nada e sem tocar no Sentinel instalado.
# Rode num PowerShell comum (sem administrador): é ele o "programa comum" que
# tenta trocar o executável. Tudo acontece numa pasta nova dentro de -Raiz, que
# deve herdar "Modificar" (qualquer pasta fora do disco do Windows serve).
param([Parameter(Mandatory)][string]$Raiz)
$ErrorActionPreference = 'Stop'

$eu = [Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()
if ($eu.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) { throw 'Rode sem administrador: como administrador a troca sempre passa.' }

$iscc = @("$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe", "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
          "$env:ProgramFiles\Inno Setup 6\ISCC.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) { throw 'Inno Setup não encontrado.' }

$base   = Join-Path $Raiz ('prova-pasta-' + [guid]::NewGuid().ToString('N').Substring(0, 8))
$grupo  = "$base\Tranal Group"
$pasta  = "$grupo\Tranal Sentinel"
$exe    = "$pasta\TranalSentinel.exe"
$fora   = "$base\fora"
$outra  = "$base\Outra pasta"
$atalho = "$pasta\atalho"
$script:falhas = 0

function Conferir([string]$nome, $obtido, $esperado) {
    $ok = "$obtido" -eq "$esperado"
    if (-not $ok) { $script:falhas++ }
    '{0}  {1}: {2} (esperado {3})' -f $(if ($ok) { 'OK   ' } else { 'FALHA' }), $nome, $obtido, $esperado
}
# Quantas de 5 tentativas passaram.
function Tentar([scriptblock]$acao) {
    $n = 0
    1..5 | ForEach-Object { try { & $acao $_ | Out-Null; $n++ } catch { } }
    $n
}
function Sddl([string]$c) { (Get-Acl -LiteralPath $c).GetSecurityDescriptorSddlForm('Access') }
function Proteger([string]$alvo, [string]$log) {
    Start-Process "$base\proteger-pasta-teste.exe" -ArgumentList '/VERYSILENT', '/SUPPRESSMSGBOXES', "/PASTA=`"$alvo`"", "/LOG=`"$log`"" -Wait
}

try {
    New-Item -ItemType Directory -Path $pasta, "$pasta\sub", $fora, $outra | Out-Null
    foreach ($f in $exe, "$pasta\LEIA-ME.txt", "$pasta\sub\x.dll", "$fora\alheio.txt", "$outra\doc.txt") { [IO.File]::WriteAllText($f, 'original') }
    New-Item -ItemType Junction -Path $atalho -Target $fora | Out-Null
    # Uma permissão posta à mão: cortar a herança não basta para tirá-la.
    & icacls.exe $pasta /grant '*S-1-1-0:(OI)(CI)M' /Q | Out-Null

    & $iscc /Q "/DOutputDir=$base" "$PSScriptRoot\proteger-pasta-teste.iss"
    if ($LASTEXITCODE -ne 0) { throw "O iscc falhou ($LASTEXITCODE)." }

    '--- ANTES'
    & icacls.exe $pasta
    Conferir 'trocas do .exe que passaram' (Tentar { [IO.File]::WriteAllText($exe, 'trocado') }) 5
    Conferir 'DLLs plantadas'              (Tentar { param($i) [IO.File]::WriteAllText("$pasta\p$i.dll", 'x') }) 5
    $aclFora = Sddl $fora; $aclAlheio = Sddl "$fora\alheio.txt"; $aclGrupo = Sddl $grupo; $aclOutra = Sddl $outra

    Proteger $pasta "$base\1.log"
    Proteger $outra "$base\2.log"

    '--- DEPOIS'
    & icacls.exe $pasta
    & icacls.exe $exe
    Conferir 'permissão da pasta' (Sddl $pasta) 'D:PAI(A;OICI;FA;;;SY)(A;OICI;FA;;;BA)(A;OICI;0x1200a9;;;BU)'
    Conferir 'trocas do .exe que passaram'   (Tentar { [IO.File]::WriteAllText($exe, 'trocado de novo') }) 0
    Conferir 'exe apagado'                   (Tentar { [IO.File]::Delete($exe); if (Test-Path $exe) { throw 'x' } }) 0
    Conferir 'exe renomeado'                 (Tentar { [IO.File]::Move($exe, "$exe.velho") }) 0
    Conferir 'DLLs plantadas'                (Tentar { param($i) [IO.File]::WriteAllText("$pasta\q$i.dll", 'x') }) 0
    Conferir 'arquivo da subpasta trocado'   (Tentar { [IO.File]::WriteAllText("$pasta\sub\x.dll", 'x') }) 0
    Conferir 'pasta do app renomeada'        (Tentar { [IO.Directory]::Move($pasta, "$pasta-x") }) 0
    Conferir 'leitura continua'              (Tentar { [IO.File]::ReadAllText($exe) }) 5
    Conferir 'destino do atalho intacto'     ((Sddl $fora) -eq $aclFora -and (Sddl "$fora\alheio.txt") -eq $aclAlheio) $true
    Conferir 'pasta do grupo intacta'        ((Sddl $grupo) -eq $aclGrupo) $true
    Conferir 'pasta de outro nome intacta'   ((Sddl $outra) -eq $aclOutra) $true

    '--- LIMITE CONHECIDO (o app avisa; o instalador não corrige)'
    $trocou = try { [IO.Directory]::Move($grupo, "$grupo-x"); [IO.Directory]::Move("$grupo-x", $grupo); $true } catch { $false }
    "pasta de cima (Tranal Group) pode ser renomeada: $trocou"
    '--- LOG DO CÓDIGO DO INSTALADOR'
    Get-Content "$base\1.log", "$base\2.log" | Where-Object { $_ -match 'icacls|RESULTADO|fechada|alterada' }
}
finally {
    # Quem criou a pasta de teste é o dono dela, e por isso consegue desfazer.
    # O atalho sai primeiro, para a limpeza nunca entrar no destino dele.
    if (Test-Path -LiteralPath $pasta) {
        & icacls.exe $pasta /reset /Q | Out-Null
        if (Test-Path -LiteralPath $atalho) { & icacls.exe $atalho /reset /L /Q | Out-Null; [IO.Directory]::Delete($atalho) }
    }
    if (Test-Path -LiteralPath $base) { Remove-Item -LiteralPath $base -Recurse -Force }
}
"FALHAS: $script:falhas"
exit $script:falhas
