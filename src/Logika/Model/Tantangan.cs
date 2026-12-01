using Logika.Exceptions;

namespace Logika.Model;

/// <summary>
/// Kelas abstrak induk bagi seluruh jenis tantangan aljabar pada Menara Alkemis.
/// </summary>
public abstract class Tantangan
{
    public string Id { get; private set; }
    public string Judul { get; private set; }
    public string Instruksi { get; private set; }
    public string ContohKembar { get; private set; }
    public string Pembahasan { get; private set; }
    public bool ApakahBos { get; private set; }
    public int PoinMaksimal { get; private set; }

    protected Tantangan(
        string id,
        string judul,
        string instruksi,
        string contohKembar,
        string pembahasan,
        bool apakahBos = false)
        : this(id, judul, instruksi, contohKembar, pembahasan, apakahBos, apakahBos ? 150 : 100)
    {
    }

    protected Tantangan(
        string id,
        string judul,
        string instruksi,
        string contohKembar,
        string pembahasan,
        bool apakahBos,
        int poinMaksimal)
    {
        Id = WajibIsi(id, nameof(id), id);
        Judul = WajibIsi(judul, nameof(judul), id);
        Instruksi = WajibIsi(instruksi, nameof(instruksi), id);
        ContohKembar = WajibIsi(contohKembar, nameof(contohKembar), id);
        Pembahasan = WajibIsi(pembahasan, nameof(pembahasan), id);
        if (poinMaksimal <= 0)
            throw new KontenSoalException("Poin maksimal tantangan harus lebih dari nol.", Id);

        ApakahBos = apakahBos;
        PoinMaksimal = poinMaksimal;
    }

    /// <summary>
    /// Template Method: mengevaluasi jawaban pemain dan menambahkan petunjuk bertahap bila keliru.
    /// </summary>
    public HasilPemeriksaan Evaluasi(JawabanTantangan jawaban, int jumlahSalahSebelumnya)
    {
        ArgumentNullException.ThrowIfNull(jawaban);
        if (jumlahSalahSebelumnya < 0)
            throw new ArgumentOutOfRangeException(nameof(jumlahSalahSebelumnya), "Jumlah kesalahan sebelumnya tidak boleh negatif.");

        var hasil = PeriksaJawaban(jawaban);
        if (!hasil.Benar)
        {
            if (jumlahSalahSebelumnya + 1 >= 3)
            {
                return hasil.DenganPetunjuk($"Petunjuk terakhir — {RingkasanKunci()}");
            }

            string petunjukTambahan = BuatPetunjuk(jumlahSalahSebelumnya + 1);
            if (string.IsNullOrWhiteSpace(hasil.Petunjuk))
            {
                return hasil.DenganPetunjuk(petunjukTambahan);
            }

            if (jumlahSalahSebelumnya >= 1 && !string.Equals(hasil.Petunjuk, petunjukTambahan, StringComparison.Ordinal))
            {
                return hasil.DenganPetunjuk($"{hasil.Petunjuk} {petunjukTambahan}");
            }
        }

        return hasil;
    }

    public abstract HasilPemeriksaan PeriksaJawaban(JawabanTantangan jawaban);

    public abstract string BuatPetunjuk(int jumlahPercobaanSalah);

    public virtual string RingkasanKunci() => Pembahasan;

    public override string ToString() => $"[{(ApakahBos ? "BOS" : "Latihan")}] {Judul}";

    protected static string WajibIsi(string? nilai, string namaParam, string? kode)
    {
        if (string.IsNullOrWhiteSpace(nilai))
            throw new KontenSoalException($"Kolom '{namaParam}' pada tantangan tidak boleh kosong.", kode);

        return nilai.Trim();
    }
}
