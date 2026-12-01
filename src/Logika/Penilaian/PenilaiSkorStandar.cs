using Logika.Model;

namespace Logika.Penilaian;

/// <summary>
/// Strategi penilaian standar yang ramah untuk siswa kelas VII SMP.
/// </summary>
public sealed class PenilaiSkorStandar : IPenilaiSkor
{
    public int HitungPoin(Tantangan tantangan, int jumlahSalahSebelumBenar)
    {
        ArgumentNullException.ThrowIfNull(tantangan);
        if (jumlahSalahSebelumBenar < 0)
            throw new ArgumentOutOfRangeException(nameof(jumlahSalahSebelumBenar), "Jumlah kesalahan tidak boleh negatif.");

        int poinMinimum = tantangan.ApakahBos ? 60 : 40;
        int potongan = jumlahSalahSebelumBenar * 20;
        return Math.Max(poinMinimum, tantangan.PoinMaksimal - potongan);
    }

    public int HitungBintang(int totalTantangan, int totalKesalahanDunia)
    {
        if (totalTantangan <= 0)
            throw new ArgumentOutOfRangeException(nameof(totalTantangan), "Total tantangan harus lebih dari nol.");
        if (totalKesalahanDunia < 0)
            throw new ArgumentOutOfRangeException(nameof(totalKesalahanDunia), "Total kesalahan tidak boleh negatif.");

        if (totalKesalahanDunia <= 2) return 3;
        if (totalKesalahanDunia <= 6) return 2;
        return 1;
    }
}
