using Logika.Model;

namespace Logika.Penilaian;

/// <summary>
/// Kontrak strategi perhitungan poin per tantangan dan perolehan bintang per dunia.
/// </summary>
public interface IPenilaiSkor
{
    int HitungPoin(Tantangan tantangan, int jumlahSalahSebelumBenar);

    int HitungBintang(int totalTantangan, int totalKesalahanDunia);
}
