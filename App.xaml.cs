using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;

namespace TranalSentinel;

public partial class App : Application
{
    // Uma única instância: abrir o TRANAL SENTINEL de novo só traz a janela que já está aberta para a frente.
    private static Mutex? _single;

    /// <summary>
    /// O app foi aberto junto com o Windows: entra escondido na bandeja,
    /// sem tomar a tela no primeiro momento.
    /// </summary>
    public static bool IniciarComoSistema { get; private set; }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr FindWindow(string? cls, string title);
    [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr h, int cmd);
    [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr h);

    protected override void OnStartup(StartupEventArgs e)
    {
        // Troca do executável quando entra uma versão nova: este processo roda
        // separado e espera o app atual fechar antes de mexer no arquivo.
        int indiceAtualizar = Array.FindIndex(e.Args, a => string.Equals(a, AutoUpdate.ArgumentoAtualizacao, StringComparison.OrdinalIgnoreCase));
        if (indiceAtualizar >= 0)
        {
            string caminhoNovo = indiceAtualizar + 1 < e.Args.Length ? e.Args[indiceAtualizar + 1] : "";
            int pidPai = Argumento(e.Args, "--pid", 0);
            bool reabrir = !Array.Exists(e.Args, a => string.Equals(a, "--sem-reabrir", StringComparison.OrdinalIgnoreCase));
            string destino = ArgumentoTexto(e.Args, "--destino");
            Shutdown(Atualizador.Aplicar(caminhoNovo, pidPai, reabrir, destino));
            return;
        }

        // Diagnóstico pela linha de comando: coleta, comparação e relatório.
        // Reaproveita o mesmo núcleo da aba TRANAL SAÚDE.
        if (Array.Exists(e.Args, a => string.Equals(a, "--saude", StringComparison.OrdinalIgnoreCase)))
        {
            Shutdown(SaudeCli.Executar(e.Args));
            return;
        }

        // Memória pela linha de comando: lê o SPD dos módulos e mostra em texto.
        if (Array.Exists(e.Args, a => string.Equals(a, "--memoria", StringComparison.OrdinalIgnoreCase)))
        {
            Shutdown(MemoriaCli.Executar(e.Args));
            return;
        }

        // S.M.A.R.T. pela linha de comando: lê a tabela de atributos dos
        // discos e mostra em texto.
        if (Array.Exists(e.Args, a => string.Equals(a, "--smart", StringComparison.OrdinalIgnoreCase)))
        {
            Shutdown(SmartCli.Executar(e.Args));
            return;
        }

        // Comparação de benchmarks entre PCs pela linha de comando: exporta
        // os resultados desta máquina ou importa o arquivo de outro PC.
        if (Array.Exists(e.Args, a => string.Equals(a, "--comparar", StringComparison.OrdinalIgnoreCase)))
        {
            Shutdown(CompararCli.Executar(e.Args));
            return;
        }

        // Banco de dados do histórico pela linha de comando: mostra o estado
        // do banco e repara o que estiver estragado.
        if (Array.Exists(e.Args, a => string.Equals(a, "--banco", StringComparison.OrdinalIgnoreCase)))
        {
            Shutdown(BancoCli.Executar(e.Args));
            return;
        }

        // O processo filho da coleta de sensores não passa por aqui: ele sobe
        // antes do WPF, no Programa (SensorWorker.TentarRodar).

        // Teste de linha de comando do visor Kalkan: não abre janela e não trava
        // a instância única (dá para rodar com o app já aberto).
        if (Array.Exists(e.Args, a => string.Equals(a, "--kalkan-teste", StringComparison.OrdinalIgnoreCase)))
        {
            KalkanTeste.Rodar();
            Shutdown();
            return;
        }

        // Teste de linha de comando da guarda dos sensores: mostra o que o app
        // decidiu fazer com os sensores depois dos crashes.
        if (Array.Exists(e.Args, a => string.Equals(a, "--sensores", StringComparison.OrdinalIgnoreCase)))
        {
            SensorTeste.Rodar();
            Shutdown();
            return;
        }

        // A trava de instância única mora em um lugar só (InstanciaUnica):
        // o app precisa dela aqui, e a linha de comando do banco precisa
        // saber se o app está aberto antes de trocar o arquivo do
        // histórico.
        _single = InstanciaUnica.Segurar();

        if (_single == null)
        {
            IntPtr h = FindWindow(null, "TRANAL SENTINEL");
            if (h != IntPtr.Zero)
            {
                if (IsIconic(h)) ShowWindow(h, 9); // SW_RESTORE
                SetForegroundWindow(h);
            }
            Shutdown();
            return;
        }

        IniciarComoSistema = Array.Exists(e.Args, a => string.Equals(a, "--iniciar-como-sistema", StringComparison.OrdinalIgnoreCase));

        // A interface é desenhada por software, a não ser que o dono peça o
        // contrário: a renderização por hardware carrega o driver de vídeo
        // no processo e custava ~80 MB (o motivo está em AppSettings.AceleracaoGrafica).
        // Precisa vir antes da primeira janela: depois dela, não vale mais.
        if (!AppSettings.Load().AceleracaoGrafica)
            System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;

        base.OnStartup(e);
        var janela = new MainWindow();
        janela.Show();

        // O app abre como administrador no logon: se um programa comum consegue
        // trocar os arquivos dele, o dono precisa saber.
        janela.ConferirPastaDaInstalacao();
    }

    /// <summary>Lê o valor de um argumento do tipo "--nome valor".</summary>
    private static int Argumento(string[] args, string nome, int padrao) => LinhaDeComando.Inteiro(args, nome, padrao);

    /// <summary>Lê o valor textual de um argumento do tipo "--nome valor".</summary>
    private static string ArgumentoTexto(string[] args, string nome) => LinhaDeComando.Texto(args, nome);
}
