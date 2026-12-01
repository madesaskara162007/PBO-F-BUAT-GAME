using Logika.Exceptions;

namespace Logika.Model;

/// <summary>
/// Tantangan mengisi angka atau bentuk aljabar singkat pada kotak yang kosong.
/// </summary>
public sealed class IsianAljabar : Tantangan
{
    private readonly List<string> _kunciJawaban;

    public string EkspresiSebelumKotak { get; }
    public string EkspresiSesudahKotak { get; }
    public IReadOnlyList<string> KunciJawaban => _kunciJawaban.AsReadOnly();
    public string PetunjukAwal { get; }
    public string PetunjukLanjutan { get; }

    public IsianAljabar(
        string id,
        string judul,
        string instruksi,
        string ekspresiSebelumKotak,
        string ekspresiSesudahKotak,
        IEnumerable<string> kunciJawaban,
        string petunjukAwal,
        string petunjukLanjutan,
        string contohKembar,
        string pembahasan,
        bool apakahBos = false)
        : base(id, judul, instruksi, contohKembar, pembahasan, apakahBos)
    {
        ArgumentNullException.ThrowIfNull(kunciJawaban);
        _kunciJawaban = kunciJawaban
            .Where(k => !string.IsNullOrWhiteSpace(k))
            .Select(k => k.Trim())
            .ToList();

        if (_kunciJawaban.Count == 0)
            throw new KontenSoalException("IsianAljabar harus memiliki minimal satu kunci jawaban.", id);

        EkspresiSebelumKotak = ekspresiSebelumKotak ?? string.Empty;
        EkspresiSesudahKotak = ekspresiSesudahKotak ?? string.Empty;
        PetunjukAwal = WajibIsi(petunjukAwal, nameof(petunjukAwal), id);
        PetunjukLanjutan = WajibIsi(petunjukLanjutan, nameof(petunjukLanjutan), id);
    }

    public override HasilPemeriksaan PeriksaJawaban(JawabanTantangan jawaban)
    {
        ArgumentNullException.ThrowIfNull(jawaban);

        if (string.IsNullOrWhiteSpace(jawaban.TeksIsian))
        {
            return new HasilPemeriksaan(
                benar: false,
                poinDiperoleh: 0,
                pesanUmpanBalik: "Kotak jawaban masih kosong. Ketikkan angka atau bentuk aljabar dulu, lalu periksa kembali.",
                petunjuk: PetunjukAwal,
                pembahasan: string.Empty);
        }

        string jawabanNormal = NormalisasiEkspresi(jawaban.TeksIsian);
        bool cocok = _kunciJawaban.Any(k => NormalisasiEkspresi(k) == jawabanNormal);

        if (cocok)
        {
            return new HasilPemeriksaan(
                benar: true,
                poinDiperoleh: PoinMaksimal,
                pesanUmpanBalik: ApakahBos
                    ? "Mantap! Serangan sihir pamungkasmu berhasil menembus pertahanan Bos!"
                    : "Tepat sekali! Serangan sihirmu mengenai sasaran dengan akurat!",
                petunjuk: string.Empty,
                pembahasan: Pembahasan);
        }

        return new HasilPemeriksaan(
            benar: false,
            poinDiperoleh: 0,
            pesanUmpanBalik: "Belum tepat. Sihirmu memantul — cek lagi konsepnya dengan petunjuk di bawah ini.",
            petunjuk: PetunjukAwal,
            pembahasan: string.Empty);
    }

    public override string BuatPetunjuk(int jumlahPercobaanSalah)
    {
        if (jumlahPercobaanSalah <= 1)
            return PetunjukAwal;

        return $"{PetunjukLanjutan} (Tip: buka tombol 'Contoh Soal Kembar' untuk melihat pola yang mirip.)";
    }

    public override string RingkasanKunci()
    {
        return $"Kunci utama: {_kunciJawaban[0]}. {Pembahasan}";
    }

    public override string ToString() => $"[Isian] {base.ToString()}";

    public static string NormalisasiEkspresi(string? teks)
    {
        if (string.IsNullOrWhiteSpace(teks))
            return string.Empty;

        var s = teks.Trim().ToLowerInvariant();
        s = s.Replace(" ", string.Empty)
             .Replace("\t", string.Empty)
             .Replace("−", "-")
             .Replace("–", "-")
             .Replace("²", "^2")
             .Replace("×", "*");

        if (s.StartsWith('+'))
            s = s[1..];

        return s;
    }
}
