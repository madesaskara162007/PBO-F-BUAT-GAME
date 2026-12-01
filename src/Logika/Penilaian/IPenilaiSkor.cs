using Logika.Model;

namespace Logika.Penilaian;

public interface IPenilaiSkor
{
    int HitungPoin(Tantangan tantangan, int jumlahSalahSebelumBenar);

    int HitungBintang(int totalTantangan, int totalKesalahanDunia);
}
