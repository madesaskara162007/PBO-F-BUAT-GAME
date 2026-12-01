using Logika.Model;

namespace Logika.Penilaian;

/// <summary>
/// Strategi penilaian ketat dengan pengurangan poin lebih besar untuk mode latihan lanjutan.
/// </summary>
public sealed class PenilaiSkorKetat : IPenilaiSkor
{
    public int HitungPoin(Tantangan tantangan, int jumlahSalahSebelumBenar)
    {
        ArgumentNullException.ThrowIfNull(tantangan);
        if (jumlahSalahSebelumBenar < 0)
            throw new ArgumentOutOfRangeException(nameof(jumlahSalahSebelumBenar), "Jumlah kesalahan tidak boleh negatif.");

        int potongan = jumlahSalahSebelumBenar * 35;
        return Math.Max(20, tantangan.PoinMaksimal - potongan);
    }

    public int HitungBintang(int totalTantangan, int totalKesalahanDunia)
    {
        if (totalTantangan <= 0)
            throw new ArgumentOutOfRangeException(nameof(totalTantangan), "Total tantangan harus lebih dari nol.");
        if (totalKesalahanDunia < 0)
            throw new ArgumentOutOfRangeException(nameof(totalKesalahanDunia), "Total kesalahan tidak boleh negatif.");

        if (totalKesalahanDunia == 0) return 3;
        if (totalKesalahanDunia <= 3) return 2;
        return 1;
    }
}
