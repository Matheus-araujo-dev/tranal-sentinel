using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

// Sem isto, uma DLL que falta no PC (a nvml.dll sem placa NVIDIA, por exemplo) seria procurada nas pastas do PATH,
// e algumas delas são abertas a qualquer programa. Tudo que o app importa pelo nome é do Windows ou do driver.
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

namespace TranalSentinel;

/// <summary>
/// Carga de DLL num app que roda como administrador: o que qualquer programa consegue plantar não pode entrar.
/// </summary>
internal static class CargaDeDll
{
    private const uint SoSystem32 = 0x800; // LOAD_LIBRARY_SEARCH_SYSTEM32

    /// <summary>Carrega uma DLL do próprio Windows, sem olhar a pasta atual nem o PATH.</summary>
    internal static bool TentarDoWindows(string nome, out IntPtr lib) =>
        NativeLibrary.TryLoad(Path.Combine(Environment.SystemDirectory, nome), out lib);

    /// <summary>
    /// Confere e carrega uma DLL de fora do Windows. <paramref name="conferir"/> lança quando ela não serve.
    /// </summary>
    /// <remarks>
    /// O arquivo fica preso entre a conferência e a carga, e as duas usam o caminho de verdade: num atalho de pasta,
    /// o destino poderia mudar no meio. As dependências dela só vêm do System32: na pasta da DLL, que é aberta, uma
    /// MSVCP140.dll plantada entraria junto com a DLL legítima.
    /// </remarks>
    internal static IntPtr Conferida(string caminho, Action<string> conferir, out string real)
    {
        using var preso = new FileStream(caminho, FileMode.Open, FileAccess.Read, FileShare.Read);
        real = CaminhoReal(preso);
        // Num servidor, quem prende o arquivo é o servidor: não há garantia.
        if (EmRede(real)) throw new InvalidOperationException("A DLL está numa pasta de rede.");
        conferir(real);
        IntPtr lib = LoadLibraryEx(real, IntPtr.Zero, SoSystem32);
        if (lib == IntPtr.Zero)
            throw new InvalidOperationException("O Windows não carregou a DLL: "
                + new Win32Exception(Marshal.GetLastWin32Error()).Message
                + " Se faltar um módulo, instale o Microsoft Visual C++ Redistributable (x64).");
        return lib;
    }

    /// <summary>O caminho do arquivo aberto, sem atalhos de pasta no meio.</summary>
    internal static string CaminhoReal(FileStream aberto)
    {
        var texto = new StringBuilder(1024);
        uint n = GetFinalPathNameByHandle(aberto.SafeFileHandle, texto, (uint)texto.Capacity, 0);
        if (n == 0 || n >= texto.Capacity) throw new IOException("Não consegui ler o caminho real de " + aberto.Name);
        string s = texto.ToString();
        return s.StartsWith(@"\\?\", StringComparison.Ordinal) && !EmRede(s) ? s[4..] : s;
    }

    internal static bool EmRede(string caminho) =>
        caminho.StartsWith(@"\\?\UNC\", StringComparison.OrdinalIgnoreCase)
        || (caminho.StartsWith(@"\\", StringComparison.Ordinal) && !caminho.StartsWith(@"\\?\", StringComparison.Ordinal));

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr LoadLibraryEx(string arquivo, IntPtr reservado, uint opcoes);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern uint GetFinalPathNameByHandle(SafeFileHandle arquivo, StringBuilder caminho, uint tamanho, uint opcoes);
}
