namespace Logika.Model;

/// <summary>
/// Hasil evaluasi satu kali pengiriman jawaban oleh pemain.
/// </summary>
public sealed class HasilPemeriksaan
{
    public bool Benar { get; }
    public int PoinDiperoleh { get; }
    public string PesanUmpanBalik { get; }
    public string Petunjuk { get; }
    public string Pembahasan { get; }
    public int? IndeksLangkahPertamaKeliru { get; }
    public bool TantanganBosTerkalahkan { get; }

    public HasilPemeriksaan(
        bool benar,
        int poinDiperoleh,
        string pesanUmpanBalik,
        string petunjuk,
        string pembahasan,
        int? indeksLangkahPertamaKeliru = null,
        bool tantanganBosTerkalahkan = false)
    {
        if (poinDiperoleh < 0)
            throw new ArgumentOutOfRangeException(nameof(poinDiperoleh), "Poin tidak boleh negatif.");

        Benar = benar;
        PoinDiperoleh = poinDiperoleh;
        PesanUmpanBalik = pesanUmpanBalik ?? string.Empty;
        Petunjuk = petunjuk ?? string.Empty;
        Pembahasan = pembahasan ?? string.Empty;
        IndeksLangkahPertamaKeliru = indeksLangkahPertamaKeliru;
        TantanganBosTerkalahkan = tantanganBosTerkalahkan;
    }

    public HasilPemeriksaan DenganPoinDanStatusBos(int poin, bool bosTerkalahkan)
    {
        return new HasilPemeriksaan(
            Benar,
            poin,
            PesanUmpanBalik,
            Petunjuk,
            Pembahasan,
            IndeksLangkahPertamaKeliru,
            bosTerkalahkan);
    }

    public HasilPemeriksaan DenganPetunjuk(string petunjukBaru)
    {
        return new HasilPemeriksaan(
            Benar,
            PoinDiperoleh,
            PesanUmpanBalik,
            petunjukBaru,
            Pembahasan,
            IndeksLangkahPertamaKeliru,
            TantanganBosTerkalahkan);
    }
}
