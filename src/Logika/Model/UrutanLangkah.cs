using Logika.Exceptions;

namespace Logika.Model;

/// <summary>
/// Tantangan menyusun kartu langkah penyelesaian soal cerita ke urutan yang runtut.
/// </summary>
public sealed class UrutanLangkah : Tantangan
{
    private readonly List<string> _langkahBenar;
    private readonly List<int> _urutanAcakAwal;
    private readonly List<string> _petunjukPerLangkah;

    public IReadOnlyList<string> LangkahBenar => _langkahBenar.AsReadOnly();
    public IReadOnlyList<int> UrutanAcakAwal => _urutanAcakAwal.AsReadOnly();
    public IReadOnlyList<string> PetunjukPerLangkah => _petunjukPerLangkah.AsReadOnly();

    public UrutanLangkah(
        string id,
        string judul,
        string instruksi,
        IEnumerable<string> langkahBenar,
        IEnumerable<int> urutanAcakAwal,
        IEnumerable<string> petunjukPerLangkah,
        string contohKembar,
        string pembahasan,
        bool apakahBos = false)
        : base(id, judul, instruksi, contohKembar, pembahasan, apakahBos)
    {
        ArgumentNullException.ThrowIfNull(langkahBenar);
        ArgumentNullException.ThrowIfNull(urutanAcakAwal);
        ArgumentNullException.ThrowIfNull(petunjukPerLangkah);

        _langkahBenar = langkahBenar.Select((l, idx) => WajibIsi(l, $"langkahBenar[{idx}]", id)).ToList();
        if (_langkahBenar.Count < 2)
            throw new KontenSoalException("UrutanLangkah harus memiliki minimal 2 kartu langkah.", id);

        _urutanAcakAwal = urutanAcakAwal.ToList();
        if (!ApakahPermutasiValid(_urutanAcakAwal, _langkahBenar.Count))
            throw new KontenSoalException("Urutan acak awal harus merupakan permutasi valid dari seluruh indeks langkah.", id);

        _petunjukPerLangkah = petunjukPerLangkah.Select((p, idx) => WajibIsi(p, $"petunjukPerLangkah[{idx}]", id)).ToList();
        if (_petunjukPerLangkah.Count != _langkahBenar.Count)
            throw new KontenSoalException("Jumlah petunjuk per langkah harus sama dengan jumlah kartu langkah.", id);
    }

    public override HasilPemeriksaan PeriksaJawaban(JawabanTantangan jawaban)
    {
        ArgumentNullException.ThrowIfNull(jawaban);

        if (jawaban.UrutanIndeksKartu.Count != _langkahBenar.Count ||
            !ApakahPermutasiValid(jawaban.UrutanIndeksKartu, _langkahBenar.Count))
        {
            return new HasilPemeriksaan(
                benar: false,
                poinDiperoleh: 0,
                pesanUmpanBalik: "Susunan kartu langkah belum lengkap atau tidak valid.",
                petunjuk: _petunjukPerLangkah[0],
                pembahasan: string.Empty,
                indeksLangkahPertamaKeliru: 0);
        }

        for (int i = 0; i < _langkahBenar.Count; i++)
        {
            if (jawaban.UrutanIndeksKartu[i] != i)
            {
                return new HasilPemeriksaan(
                    benar: false,
                    poinDiperoleh: 0,
                    pesanUmpanBalik: $"Urutan belum tepat. Periksa mulai posisi langkah ke-{i + 1}.",
                    petunjuk: _petunjukPerLangkah[i],
                    pembahasan: string.Empty,
                    indeksLangkahPertamaKeliru: i);
            }
        }

        return new HasilPemeriksaan(
            benar: true,
            poinDiperoleh: PoinMaksimal,
            pesanUmpanBalik: ApakahBos
                ? "Luar biasa! Seluruh alur penyelesaianmu runtut dan berhasil mengalahkan Bos!"
                : "Urutan langkahmu sudah runtut dari awal hingga menjawab pertanyaan akhir!",
            petunjuk: string.Empty,
            pembahasan: Pembahasan);
    }

    public override string BuatPetunjuk(int jumlahPercobaanSalah)
    {
        if (jumlahPercobaanSalah <= 1)
            return _petunjukPerLangkah[0];

        return "Ingat alur soal cerita: (1) tetapkan pemisalan variabel x/y, (2) ubah kalimat cerita menjadi bentuk aljabar, (3) hitung atau sederhanakan, lalu (4) pastikan pertanyaan akhir soal terjawab. Cek juga 'Contoh Soal Kembar'.";
    }

    public override string RingkasanKunci()
    {
        return string.Join(" -> ", _langkahBenar);
    }

    public override string ToString() => $"[Urutan] {base.ToString()}";

    private static bool ApakahPermutasiValid(IReadOnlyList<int> urutan, int panjang)
    {
        if (urutan.Count != panjang)
            return false;

        var terpakai = new bool[panjang];
        foreach (int indeks in urutan)
        {
            if (indeks < 0 || indeks >= panjang || terpakai[indeks])
                return false;
            terpakai[indeks] = true;
        }

        return true;
    }
}
