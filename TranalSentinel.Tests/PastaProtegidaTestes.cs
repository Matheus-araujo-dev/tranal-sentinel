using System.IO;
using System.Security.AccessControl;
using Xunit;

namespace TranalSentinel.Tests;

/// <summary>
/// Quem consegue trocar os arquivos do app. As permissões são as medidas no PC
/// do dono em 27/12/2026: a pasta em E:\Program Files herdava "Modificar" para
/// "Usuários autenticados", e o app abre como administrador no logon.
/// </summary>
public class PastaProtegidaTestes
{
    /// <summary>A pasta que o instalador deixa: herança cortada, só administradores e sistema gravam.</summary>
    private const string Fechada = "O:BAD:PAI(A;OICI;FA;;;BA)(A;OICI;FA;;;SY)(A;OICI;0x1200a9;;;BU)";

    /// <summary>A pasta de E:\Program Files, com a herança da raiz do disco.</summary>
    private const string HerdadaDoDisco =
        "O:BAD:AI(A;ID;FA;;;BA)(A;OICIIOID;FA;;;BA)(A;ID;FA;;;SY)(A;OICIIOID;FA;;;SY)" +
        "(A;ID;0x1301bf;;;AU)(A;OICIIOID;0x1301bf;;;AU)(A;ID;0x1200a9;;;BU)(A;OICIIOID;GXGR;;;BU)";

    private static bool Aberta(string sddl, int direitos = PastaProtegida.DireitosDeGravar)
        => PastaProtegida.QuemAltera(new RawSecurityDescriptor(sddl), direitos).Count > 0;

    [Fact]
    public void PastaDoInstalador_EstaFechada() => Assert.False(Aberta(Fechada));

    [Fact]
    public void PastaHerdadaDoDisco_EstaAbertaAosUsuariosAutenticados()
        => Assert.Equal(new[] { "S-1-5-11" },
            PastaProtegida.QuemAltera(new RawSecurityDescriptor(HerdadaDoDisco), PastaProtegida.DireitosDeGravar));

    [Theory]
    [InlineData("O:BAD:P(A;;FA;;;BA)(A;;0x2;;;BU)")]  // só criar arquivo (DLL plantada)
    [InlineData("O:BAD:P(A;;FA;;;BA)(A;;SD;;;BU)")]   // só apagar ou renomear
    [InlineData("O:BAD:P(A;;FA;;;BA)(A;;WD;;;BU)")]   // só mudar a permissão
    [InlineData("O:BAD:P(A;;FA;;;BA)(A;;WO;;;BU)")]   // só tomar posse
    [InlineData("O:BAD:P(A;;FA;;;BA)(A;;GW;;;WD)")]   // gravação genérica para todos
    [InlineData("O:BAD:P(A;;FA;;;BA)(A;;GA;;;WD)")]   // tudo, genérico
    public void UmDireitoSoJaAbreAPasta(string sddl) => Assert.True(Aberta(sddl));

    [Fact]
    public void DonoComum_PodeMudarAPermissao_EntaoEstaAberta()
        => Assert.True(Aberta("O:BUD:P(A;;FA;;;BA)(A;;0x1200a9;;;BU)"));

    [Fact]
    public void SemListaDePermissao_TodosGravam() => Assert.True(Aberta("O:BA"));

    [Fact]
    public void PermissaoSoParaOsFilhos_NaoContaNaPropriaPasta()
        => Assert.False(Aberta("O:BAD:P(A;;FA;;;BA)(A;OICIIO;FA;;;BU)"));

    [Fact]
    public void ProgramFilesDoWindows_EstaFechada()
        // TrustedInstaller é dono; CREATOR OWNER só vale para os filhos.
        => Assert.False(Aberta(
            "O:S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464" +
            "D:PAI(A;;FA;;;S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464)" +
            "(A;;0x1301bf;;;SY)(A;OICIIO;GA;;;SY)(A;;0x1301bf;;;BA)(A;OICIIO;GA;;;BA)" +
            "(A;;0x1200a9;;;BU)(A;OICIIO;GXGR;;;BU)(A;OICIIO;GA;;;CO)"));

    [Fact]
    public void PastaDeCima_SoCriarSubpasta_NaoDeixaTrocar_MasModificarDeixa()
    {
        Assert.False(Aberta("O:BAD:P(A;;FA;;;BA)(A;;0x4;;;AU)", PastaProtegida.DireitosDeTrocarPasta));
        Assert.True(Aberta(HerdadaDoDisco, PastaProtegida.DireitosDeTrocarPasta));
    }

    [Fact]
    public void Conferir_PastaTemporariaDoUsuario_EstaAberta_ENaoLanca()
    {
        string pasta = Directory.CreateTempSubdirectory("tranal-pasta-").FullName;
        try
        {
            string exe = Path.Combine(pasta, "TranalSentinel.exe");
            File.WriteAllText(exe, "teste");
            Assert.Equal(EstadoDaPasta.Aberta, PastaProtegida.Conferir(exe).Estado);
        }
        finally { Directory.Delete(pasta, true); }
    }

    [Fact]
    public void Conferir_ArquivoDoWindows_EstaFechada()
        => Assert.Equal(EstadoDaPasta.Fechada,
            PastaProtegida.Conferir(Path.Combine(Environment.SystemDirectory, "notepad.exe")).Estado);

    [Fact]
    public void Conferir_ArquivoQueNaoExiste_DizQueNaoDeuParaConferir()
        => Assert.Equal(EstadoDaPasta.NaoConferida, PastaProtegida.Conferir(@"C:\nao-existe-tranal\x.exe").Estado);

    [Fact]
    public void Aviso_SoExisteQuandoHaProblema()
    {
        Assert.Equal("", PastaProtegida.Aviso(new(EstadoDaPasta.Fechada, @"C:\x")));
        Assert.Equal("", PastaProtegida.Aviso(new(EstadoDaPasta.NaoConferida, @"C:\x")));
        Assert.Contains("instalador", PastaProtegida.Aviso(new(EstadoDaPasta.Aberta, @"E:\x")));
        Assert.Contains(@"E:\Program Files", PastaProtegida.Aviso(new(EstadoDaPasta.PastaDeCimaAberta, @"E:\Program Files")));
    }

    [Theory]
    [InlineData(@"E:\Tranal Group\Tranal Sentinel\", @"e:\tranal group\tranal sentinel\TranalSentinel.exe", true)]
    [InlineData(@"E:\Tranal Group\Tranal Sentinel\", @"D:\Downloads\TranalSentinel.exe", false)]
    [InlineData(null, @"D:\Downloads\TranalSentinel.exe", false)]
    public void EhOInstalado_SoQuandoAPastaDoRegistroEhADoExe(string? registro, string exe, bool esperado)
        => Assert.Equal(esperado, PastaProtegida.EhOInstalado(registro, exe));
}
