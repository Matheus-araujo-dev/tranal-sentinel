using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using TranalSentinel;
using Xunit;

namespace TranalSentinel.Tests;

/// <summary>
/// O app roda como administrador: uma DLL que qualquer programa consegue plantar não pode ser carregada.
/// </summary>
[Collection("Configuracoes")]
public class CargaDeDllTestes : IDisposable
{
    private const string Dll = "iCUESDK.x64_2019.dll";
    private readonly string _pasta = Path.Combine(Path.GetTempPath(), "tranal-testes-dll-" + Guid.NewGuid().ToString("N"));

    public CargaDeDllTestes()
    {
        Directory.CreateDirectory(_pasta);
        AppSettings.PastaOverride = _pasta;
    }

    public void Dispose()
    {
        AppSettings.PastaOverride = null;
        try { Directory.Delete(_pasta, true); }
        catch { /* a pasta temporária vai embora sozinha */ }
    }

    [Fact]
    public void DllSemAssinaturaERecusada()
    {
        File.Copy(typeof(CargaDeDllTestes).Assembly.Location, Path.Combine(_pasta, Dll));
        var sdk = new CorsairSdk();

        string? problema = sdk.LoadDll();

        Assert.False(sdk.DllLoaded);
        Assert.Null(sdk.LoadedFrom);
        Assert.Contains("não tem assinatura digital", problema);
        Assert.True(sdk.DllRecusada);
    }

    [Fact]
    public void DllAssinadaPorOutroFabricanteERecusada()
    {
        File.Copy(Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), "coreclr.dll"), Path.Combine(_pasta, Dll));
        var sdk = new CorsairSdk();

        string? problema = sdk.LoadDll();

        Assert.Null(sdk.LoadedFrom);
        Assert.Contains("outro fabricante", problema);
    }

    [Fact]
    public void DllAusenteNaoEConfundidaComRecusada()
    {
        var sdk = new CorsairSdk();
        Assert.Contains("Não encontrei", sdk.LoadDll());
        Assert.False(sdk.DllRecusada);
    }

    /// <summary>Um atalho de pasta pode mudar de destino depois da conferência: a carga usa o caminho de verdade.</summary>
    [Fact]
    public void AtalhoDePastaViraOCaminhoDeVerdade()
    {
        string alvo = Path.Combine(_pasta, "alvo"), atalho = Path.Combine(_pasta, "atalho");
        Directory.CreateDirectory(alvo);
        File.WriteAllText(Path.Combine(alvo, "x.dll"), "x");
        using (var p = Process.Start(new ProcessStartInfo("cmd.exe", $"/c mklink /J \"{atalho}\" \"{alvo}\"") { CreateNoWindow = true })!)
            p.WaitForExit();

        using var preso = File.OpenRead(Path.Combine(atalho, "x.dll"));

        Assert.EndsWith(@"\alvo\x.dll", CargaDeDll.CaminhoReal(preso), StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(@"\\?\UNC\servidor\pasta\x.dll", true)]
    [InlineData(@"\\servidor\pasta\x.dll", true)]
    [InlineData(@"\\?\C:\pasta\x.dll", false)]
    [InlineData(@"C:\pasta\x.dll", false)]
    public void PastaDeRedeEReconhecida(string caminho, bool rede) => Assert.Equal(rede, CargaDeDll.EmRede(caminho));

    [Fact]
    public void ImportacoesDoAppSoProcuramNoSystem32()
    {
        var a = typeof(CorsairSdk).Assembly.GetCustomAttribute<DefaultDllImportSearchPathsAttribute>();
        Assert.Equal(DllImportSearchPath.System32, a?.Paths);
    }

    [Fact]
    public void DllPeloNomeSoVemDoSystem32()
    {
        Assert.True(CargaDeDll.TentarDoWindows("hid.dll", out _));
        File.Copy(typeof(CargaDeDllTestes).Assembly.Location, Path.Combine(_pasta, "tranal-plantada.dll"));
        string antes = Environment.GetEnvironmentVariable("PATH")!;
        Environment.SetEnvironmentVariable("PATH", _pasta + ";" + antes);
        try { Assert.False(CargaDeDll.TentarDoWindows("tranal-plantada.dll", out _)); }
        finally { Environment.SetEnvironmentVariable("PATH", antes); }
    }
}
