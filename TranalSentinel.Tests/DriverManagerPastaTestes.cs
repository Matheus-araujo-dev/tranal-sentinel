using System;
using System.Diagnostics;
using System.IO;
using System.Security.AccessControl;
using TranalSentinel;
using Xunit;

namespace TranalSentinel.Tests;

/// <summary>O instalador do driver não pode ser trocado entre a conferência da assinatura e a execução.</summary>
public class DriverManagerPastaTestes : IDisposable
{
    private readonly string _pasta = Path.Combine(Path.GetTempPath(), "tranal-testes-driver-" + Guid.NewGuid().ToString("N"));

    public DriverManagerPastaTestes() => Directory.CreateDirectory(_pasta);

    public void Dispose()
    {
        try { Directory.Delete(_pasta, true); }
        catch { /* a pasta temporária vai embora sozinha */ }
    }

    [Fact]
    public void PastaDoDriverSoAceitaAdministradorESistema()
    {
        var bruto = new RawSecurityDescriptor(
            DriverManager.PermissaoDaPasta().GetSecurityDescriptorSddlForm(AccessControlSections.All));
        Assert.Empty(PastaProtegida.QuemAltera(bruto, PastaProtegida.DireitosDeGravar));
        Assert.True((bruto.ControlFlags & ControlFlags.DiscretionaryAclProtected) != 0, "herdaria a permissão da pasta de cima");
    }

    [Fact]
    public void PastaDoDriverFicaForaDoTempESemNomeRepetido()
    {
        string a = DriverManager.NovaPastaDeDriver(), b = DriverManager.NovaPastaDeDriver();
        Assert.NotEqual(a, b);
        Assert.False(a.StartsWith(Path.GetTempPath(), StringComparison.OrdinalIgnoreCase));
        Assert.Equal(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), Path.GetDirectoryName(a));
    }

    [Fact]
    public void ArquivoPresoNaoETrocadoMasAbre()
    {
        string exe = Path.Combine(_pasta, "whoami.exe");
        File.Copy(Path.Combine(Environment.SystemDirectory, "whoami.exe"), exe);
        int solto = CorsairSdkInstaller.WinVerifyTrustFile(exe);

        using (DriverManager.Prender(exe))
        {
            Assert.ThrowsAny<Exception>(() => File.WriteAllText(exe, "trocado"));
            Assert.ThrowsAny<Exception>(() => File.Delete(exe));
            Assert.ThrowsAny<Exception>(() => File.Move(exe, exe + ".velho"));
            Assert.Equal(solto, CorsairSdkInstaller.WinVerifyTrustFile(exe));
            using var p = Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true, WindowStyle = ProcessWindowStyle.Hidden })!;
            Assert.True(p.WaitForExit(20_000));
            Assert.Equal(0, p.ExitCode);
        }
    }
}
