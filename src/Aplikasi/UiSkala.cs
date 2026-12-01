namespace Aplikasi;

/// <summary>
/// Pembantu skala DPI agar ukuran piksel kontrol dan gambar kustom tetap proporsional pada DPI 100%-150%.
/// </summary>
internal static class UiSkala
{
    public static float Faktor { get; private set; } = 1f;

    public static void Inisialisasi()
    {
        using var g = Graphics.FromHwnd(IntPtr.Zero);
        Faktor = Math.Max(1f, g.DpiX / 96f);
    }

    public static int Px(int nilaiLogis) => (int)Math.Round(nilaiLogis * Faktor);

    public static Size Ukuran(int lebarLogis, int tinggiLogis) => new(Px(lebarLogis), Px(tinggiLogis));

    public static Point Titik(int xLogis, int yLogis) => new(Px(xLogis), Px(yLogis));

    public static Padding Pad(int kiri, int atas, int kanan, int bawah) =>
        new(Px(kiri), Px(atas), Px(kanan), Px(bawah));

    public static Padding Pad(int semua) => new(Px(semua));

    public static Font FontLogis(float pt, FontStyle gaya = FontStyle.Regular) =>
        new("Segoe UI", pt * 96f / 72f, gaya, GraphicsUnit.Pixel);
}
