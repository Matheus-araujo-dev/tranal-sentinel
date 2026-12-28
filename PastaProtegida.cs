using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.Win32;

namespace TranalSentinel;

/// <summary>O que a conferência da pasta do app encontrou.</summary>
public enum EstadoDaPasta
{
    /// <summary>Só administradores e o próprio Windows trocam os arquivos.</summary>
    Fechada,

    /// <summary>Um programa sem administrador grava na pasta ou no executável.</summary>
    Aberta,

    /// <summary>
    /// A pasta do app está fechada, mas uma das pastas de cima pode ser renomeada
    /// por um programa sem administrador: ele põe outra no lugar, com outro .exe.
    /// </summary>
    PastaDeCimaAberta,

    /// <summary>Não deu para ler a permissão. É diferente de "está fechada".</summary>
    NaoConferida,
}

/// <summary>O resultado da conferência: o estado, a pasta (ou arquivo) em questão e o motivo.</summary>
public sealed record ResultadoDaPasta(EstadoDaPasta Estado, string Caminho, string Detalhe = "");

/// <summary>
/// Diz se um programa comum consegue trocar os arquivos do app.
/// </summary>
/// <remarks>
/// O app abre como administrador no logon, sem pedir UAC (tarefa agendada). Quem
/// consegue trocar o <c>TranalSentinel.exe</c>, ou pôr uma DLL ao lado dele, ganha
/// administrador. Quem fecha a pasta é o instalador
/// (<c>installer\proteger-pasta.iss</c>); aqui o app só confere e avisa.
/// </remarks>
public static class PastaProtegida
{
    private const int GravarDados = 0x2;          // no diretório: criar arquivo
    private const int AcrescentarDados = 0x4;     // no diretório: criar subpasta
    private const int ApagarFilho = 0x40;
    private const int Apagar = 0x10000;           // é também o direito de renomear
    private const int MudarPermissao = 0x40000;
    private const int TomarPosse = 0x80000;
    private const int GenericoTudo = 0x10000000;
    private const int GenericoGravar = 0x40000000;

    /// <summary>Direitos que, na pasta do app ou no executável, deixam trocar o programa.</summary>
    internal const int DireitosDeGravar = GravarDados | AcrescentarDados | ApagarFilho | Apagar
        | MudarPermissao | TomarPosse | GenericoTudo | GenericoGravar;

    /// <summary>
    /// Direitos que, numa pasta de cima, deixam pôr outra no lugar. Criar arquivo ou
    /// subpasta ali não basta: o nome da pasta do app já está ocupado.
    /// </summary>
    internal const int DireitosDeTrocarPasta = ApagarFilho | Apagar | MudarPermissao | TomarPosse | GenericoTudo;

    /// <summary>A entrada de desinstalação do instalador (Inno): o AppId do <c>.iss</c>, que nunca muda.</summary>
    private const string ChaveInstalacao =
        @"Software\Microsoft\Windows\CurrentVersion\Uninstall\{6E2B9C41-7D3A-4F18-B05E-93A1C47D2F86}_is1";

    /// <summary>Quem já manda no PC: administradores, o sistema e o TrustedInstaller.</summary>
    private static readonly HashSet<string> Confiaveis = new(StringComparer.OrdinalIgnoreCase)
    {
        "S-1-5-32-544",
        "S-1-5-18",
        "S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464",
    };

    /// <summary>
    /// Quem, fora os confiáveis, tem algum dos <paramref name="direitos"/> (função pura).
    /// </summary>
    /// <remarks>
    /// O dono conta sempre: ele pode mudar a permissão mesmo sem estar na lista. Entradas
    /// de negação são ignoradas: na dúvida a conta é por "aberta", nunca por "fechada".
    /// </remarks>
    internal static List<string> QuemAltera(RawSecurityDescriptor descritor, int direitos)
    {
        var quem = new List<string>();

        void Juntar(SecurityIdentifier? sid)
        {
            if (sid is not null && !Confiaveis.Contains(sid.Value) && !quem.Contains(sid.Value)) quem.Add(sid.Value);
        }

        Juntar(descritor.Owner);

        // Sem lista de permissão, o Windows libera tudo para todos.
        if (descritor.DiscretionaryAcl is null)
        {
            Juntar(new SecurityIdentifier(WellKnownSidType.WorldSid, null));
            return quem;
        }

        foreach (GenericAce ace in descritor.DiscretionaryAcl)
        {
            if (ace is not QualifiedAce { AceQualifier: AceQualifier.AccessAllowed } permite) continue;
            if ((ace.AceFlags & AceFlags.InheritOnly) != 0) continue;   // só vale para os filhos
            if ((permite.AccessMask & direitos) != 0) Juntar(permite.SecurityIdentifier);
        }
        return quem;
    }

    /// <summary>Confere o executável, a pasta dele e as pastas de cima. Nunca lança.</summary>
    public static ResultadoDaPasta Conferir(string exe)
    {
        try
        {
            string pasta = Path.GetDirectoryName(Path.GetFullPath(exe))!;

            // Num atalho de pasta (junction), a permissão lida é a do destino e nada
            // diz sobre quem troca o atalho: não dá para afirmar que está fechada.
            if ((File.GetAttributes(pasta) & FileAttributes.ReparsePoint) != 0)
                return new(EstadoDaPasta.NaoConferida, pasta, "a pasta é um atalho para outra");

            var quem = QuemAltera(Ler(new FileInfo(exe).GetAccessControl(Secoes)), DireitosDeGravar);
            if (quem.Count > 0) return new(EstadoDaPasta.Aberta, exe, string.Join(", ", quem));

            quem = QuemAltera(Ler(new DirectoryInfo(pasta).GetAccessControl(Secoes)), DireitosDeGravar);
            if (quem.Count > 0) return new(EstadoDaPasta.Aberta, pasta, string.Join(", ", quem));

            for (DirectoryInfo? acima = Directory.GetParent(pasta); acima is not null; acima = acima.Parent)
            {
                // A raiz do disco não é renomeada: ali só pesa mexer nos filhos.
                int direitos = acima.Parent is null ? DireitosDeTrocarPasta & ~Apagar : DireitosDeTrocarPasta;
                quem = QuemAltera(Ler(acima.GetAccessControl(Secoes)), direitos);
                if (quem.Count > 0) return new(EstadoDaPasta.PastaDeCimaAberta, acima.FullName, string.Join(", ", quem));
            }
            return new(EstadoDaPasta.Fechada, pasta);
        }
        catch (Exception ex)
        {
            // A conferência é um aviso: se o Windows recusar a leitura, o app abre do
            // mesmo jeito, e o motivo vai para o diário.
            return new(EstadoDaPasta.NaoConferida, exe, ex.Message);
        }
    }

    /// <summary>O texto do aviso na lateral. Vazio quando não há o que avisar.</summary>
    public static string Aviso(ResultadoDaPasta r) => r.Estado switch
    {
        EstadoDaPasta.Aberta =>
            $"Qualquer programa consegue trocar {r.Caminho}, e o app abre como administrador. "
            + "Rode o instalador (TranalSentinel-Setup.exe) de novo para fechar a pasta.",
        EstadoDaPasta.PastaDeCimaAberta =>
            $"Qualquer programa consegue trocar a pasta {r.Caminho}, onde o app está, e o app abre como administrador. "
            + "Para corrigir, desinstale e instale em Arquivos de Programas do disco do Windows. Suas configurações ficam.",
        _ => "",
    };

    /// <summary>
    /// O executável é o instalado? A cópia portátil não abre sozinha como
    /// administrador, e quem escolhe a pasta dela é o usuário: ali não há aviso.
    /// </summary>
    internal static bool EhOInstalado(string? pastaDoRegistro, string exe)
        => !string.IsNullOrWhiteSpace(pastaDoRegistro)
           && string.Equals(Path.TrimEndingDirectorySeparator(pastaDoRegistro),
                            Path.GetDirectoryName(exe), StringComparison.OrdinalIgnoreCase);

    /// <summary>Confere a pasta deste executável; <c>null</c> quando ele não é o instalado.</summary>
    public static ResultadoDaPasta? ConferirInstalacao()
    {
        string exe = Environment.ProcessPath ?? "";
        try
        {
            using var raiz = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
            using var chave = raiz.OpenSubKey(ChaveInstalacao);
            return EhOInstalado(chave?.GetValue("InstallLocation") as string, exe) ? Conferir(exe) : null;
        }
        catch (Exception ex)
        {
            // Registro ilegível: o app abre do mesmo jeito, e o motivo vai para o diário.
            return new(EstadoDaPasta.NaoConferida, exe, ex.Message);
        }
    }

    private const AccessControlSections Secoes = AccessControlSections.Owner | AccessControlSections.Access;

    private static RawSecurityDescriptor Ler(FileSystemSecurity s) => new(s.GetSecurityDescriptorBinaryForm(), 0);
}
