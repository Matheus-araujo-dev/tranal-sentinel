using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Win32;
using TranalSentinel;
using Xunit;

namespace TranalSentinel.Tests;

/// <summary>
/// "Restaurar originais": o que falhou continua guardado, o que não é ajuste não é apagado, e o valor
/// volta com o tipo que tinha.
/// </summary>
[Collection("Configuracoes")]
public class WindowsTweaksRestauracaoTestes : IDisposable
{
    private readonly string _pasta = Path.Combine(Path.GetTempPath(), "tranal-testes-ajustes-" + Guid.NewGuid().ToString("N"));
    private readonly string _chave = @"Software\TranalSentinelTestes-" + Guid.NewGuid().ToString("N");

    public WindowsTweaksRestauracaoTestes() => AppSettings.PastaOverride = _pasta;

    public void Dispose()
    {
        AppSettings.PastaOverride = null;
        Registry.CurrentUser.DeleteSubKeyTree(_chave, false);
        try { if (Directory.Exists(_pasta)) Directory.Delete(_pasta, true); }
        catch { /* a pasta temporária vai embora sozinha */ }
    }

    private static Tweak Ajuste(string id, Action<AppSettings> restaurar) => new() { Id = id, Restore = restaurar };

    [Fact]
    public void AjusteQueFalhouContinuaGuardadoEEApontado()
    {
        var s = new AppSettings();
        s.TweakBackup["bom"] = "1";
        s.TweakBackup["ruim"] = "2";
        s.TweakBackup["ruim.parte"] = "3";

        IReadOnlyList<string> falhas = WindowsTweaks.RestoreAll(
            new[] { Ajuste("ruim", _ => throw new UnauthorizedAccessException()), Ajuste("bom", _ => { }) }, s);

        Assert.Equal(new[] { "ruim" }, falhas);
        Assert.Equal(new[] { "ruim", "ruim.parte" }, s.TweakBackup.Keys.OrderBy(k => k));
    }

    [Fact]
    public void CopiaDeServicoSuspensoNaoSaiJunto()
    {
        var s = new AppSettings();
        s.TweakBackup["bom"] = "1";
        s.TweakBackup["servico.AdobeARCSService"] = "2;0;1;C:\\X.exe";
        s.TweakBackup["aspm.plano"] = "1";

        Assert.Empty(WindowsTweaks.RestoreAll(new[] { Ajuste("bom", _ => { }) }, s));

        Assert.Equal(new[] { "aspm.plano", "servico.AdobeARCSService" }, s.TweakBackup.Keys.OrderBy(k => k));
    }

    public static TheoryData<object, RegistryValueKind> Valores() => new()
    {
        { 7, RegistryValueKind.DWord },
        { "texto do usuário", RegistryValueKind.String },
        { @"%SystemRoot%\x", RegistryValueKind.ExpandString },
        { 9_000_000_000L, RegistryValueKind.QWord },
        { new byte[] { 1, 2, 250 }, RegistryValueKind.Binary },
        { new[] { "um", "dois" }, RegistryValueKind.MultiString },
    };

    [Theory]
    [MemberData(nameof(Valores))]
    public void ValorVoltaComOTipoQueTinha(object original, RegistryValueKind tipo)
    {
        using var k = Registry.CurrentUser.CreateSubKey(_chave);
        k.SetValue("V", original, tipo);
        var s = new AppSettings();

        WindowsTweaks.SetDword(s, "t", Registry.CurrentUser, _chave, "V", 1);
        Assert.Equal(1, k.GetValue("V"));
        WindowsTweaks.RestoreDword(s, "t", Registry.CurrentUser, _chave, "V");

        Assert.Equal(tipo, k.GetValueKind("V"));
        Assert.Equal(original, k.GetValue("V", null, RegistryValueOptions.DoNotExpandEnvironmentNames));
    }

    [Fact]
    public void ValorQueNaoExistiaSaiDeNovo()
    {
        var s = new AppSettings();
        WindowsTweaks.SetDword(s, "t", Registry.CurrentUser, _chave, "V", 1);
        WindowsTweaks.RestoreDword(s, "t", Registry.CurrentUser, _chave, "V");
        using var k = Registry.CurrentUser.OpenSubKey(_chave)!;
        Assert.Null(k.GetValue("V"));
    }
}
