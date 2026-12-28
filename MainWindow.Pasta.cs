using System.Windows;

namespace TranalSentinel;

/// <summary>O aviso de pasta aberta, na lateral. A regra mora em <see cref="PastaProtegida"/>.</summary>
public partial class MainWindow
{
    /// <summary>Confere a pasta da instalação em segundo plano; só aparece algo se houver problema.</summary>
    public async void ConferirPastaDaInstalacao()
    {
        ResultadoDaPasta? r = await Task.Run(PastaProtegida.ConferirInstalacao);
        if (r is null || r.Estado == EstadoDaPasta.Fechada) return;

        RegistroDiario.Registrar($"Pasta do app: {r.Estado} em {r.Caminho} ({r.Detalhe}).", "SEGURANCA");

        string aviso = PastaProtegida.Aviso(r);
        if (aviso.Length == 0) return;
        PastaWarnText.Text = aviso;
        PastaWarn.Visibility = Visibility.Visible;
    }
}
