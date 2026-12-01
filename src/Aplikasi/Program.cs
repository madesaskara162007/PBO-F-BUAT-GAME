using Aplikasi.Services;
using Logika.Sesi;

namespace Aplikasi;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        UiSkala.Inisialisasi();
        var penyimpanan = new PenyimpananJson("MenaraAlkemis");
        var sesi = new SesiBelajar(penyimpanan);
        Application.Run(new FormUtama(sesi));
    }
}
