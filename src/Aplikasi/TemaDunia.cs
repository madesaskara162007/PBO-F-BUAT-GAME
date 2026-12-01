namespace Aplikasi;

/// <summary>
/// Pengaturan palet warna dan gaya visual untuk masing-masing dari 4 dunia di Menara Alkemis.
/// </summary>
public sealed class TemaDunia
{
    public Color WarnaUtama { get; }
    public Color WarnaGelap { get; }
    public Color WarnaAksen { get; }
    public Color WarnaAksenTerang { get; }
    public Color WarnaLatarArenaAtas { get; }
    public Color WarnaLatarArenaBawah { get; }
    public Color WarnaKartuLembut { get; }
    public Color WarnaBos { get; }
    public Color WarnaTombolHover { get; }
    public string NamaLingkungan { get; }
    public string SimbolIkon { get; }

    private TemaDunia(
        Color warnaUtama,
        Color warnaGelap,
        Color warnaAksen,
        Color warnaAksenTerang,
        Color warnaLatarArenaAtas,
        Color warnaLatarArenaBawah,
        Color warnaKartuLembut,
        Color warnaBos,
        Color warnaTombolHover,
        string namaLingkungan,
        string simbolIkon)
    {
        WarnaUtama = warnaUtama;
        WarnaGelap = warnaGelap;
        WarnaAksen = warnaAksen;
        WarnaAksenTerang = warnaAksenTerang;
        WarnaLatarArenaAtas = warnaLatarArenaAtas;
        WarnaLatarArenaBawah = warnaLatarArenaBawah;
        WarnaKartuLembut = warnaKartuLembut;
        WarnaBos = warnaBos;
        WarnaTombolHover = warnaTombolHover;
        NamaLingkungan = namaLingkungan;
        SimbolIkon = simbolIkon;
    }

    public static TemaDunia UntukDunia(int nomorDunia) => nomorDunia switch
    {
        1 => new TemaDunia(
            warnaUtama: Color.FromArgb(13, 148, 136),
            warnaGelap: Color.FromArgb(15, 118, 110),
            warnaAksen: Color.FromArgb(52, 211, 153),
            warnaAksenTerang: Color.FromArgb(204, 251, 241),
            warnaLatarArenaAtas: Color.FromArgb(11, 41, 51),
            warnaLatarArenaBawah: Color.FromArgb(19, 78, 74),
            warnaKartuLembut: Color.FromArgb(240, 253, 250),
            warnaBos: Color.FromArgb(52, 211, 153),
            warnaTombolHover: Color.FromArgb(20, 184, 166),
            namaLingkungan: "Gerbang Kristal Zamrud",
            simbolIkon: "⚗"),
        2 => new TemaDunia(
            warnaUtama: Color.FromArgb(217, 119, 6),
            warnaGelap: Color.FromArgb(180, 83, 9),
            warnaAksen: Color.FromArgb(251, 191, 36),
            warnaAksenTerang: Color.FromArgb(254, 243, 199),
            warnaLatarArenaAtas: Color.FromArgb(46, 26, 15),
            warnaLatarArenaBawah: Color.FromArgb(92, 45, 18),
            warnaKartuLembut: Color.FromArgb(255, 251, 235),
            warnaBos: Color.FromArgb(251, 146, 60),
            warnaTombolHover: Color.FromArgb(245, 158, 11),
            namaLingkungan: "Bengkel Kuali Emas",
            simbolIkon: "🧪"),
        3 => new TemaDunia(
            warnaUtama: Color.FromArgb(124, 58, 237),
            warnaGelap: Color.FromArgb(91, 33, 182),
            warnaAksen: Color.FromArgb(192, 132, 252),
            warnaAksenTerang: Color.FromArgb(237, 233, 254),
            warnaLatarArenaAtas: Color.FromArgb(30, 16, 56),
            warnaLatarArenaBawah: Color.FromArgb(59, 28, 110),
            warnaKartuLembut: Color.FromArgb(245, 243, 255),
            warnaBos: Color.FromArgb(192, 132, 252),
            warnaTombolHover: Color.FromArgb(139, 92, 246),
            namaLingkungan: "Labirin Rune Ungu",
            simbolIkon: "✦"),
        _ => new TemaDunia(
            warnaUtama: Color.FromArgb(37, 99, 235),
            warnaGelap: Color.FromArgb(29, 78, 216),
            warnaAksen: Color.FromArgb(250, 204, 21),
            warnaAksenTerang: Color.FromArgb(219, 234, 254),
            warnaLatarArenaAtas: Color.FromArgb(15, 29, 74),
            warnaLatarArenaBawah: Color.FromArgb(30, 58, 138),
            warnaKartuLembut: Color.FromArgb(239, 246, 255),
            warnaBos: Color.FromArgb(250, 204, 21),
            warnaTombolHover: Color.FromArgb(59, 130, 246),
            namaLingkungan: "Puncak Menara Safir",
            simbolIkon: "👑")
    };
}
