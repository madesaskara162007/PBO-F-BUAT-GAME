using Logika.Exceptions;
using Logika.Model;
using Logika.Penilaian;
using Logika.Sesi;
using Xunit;

namespace Logika.Tests;

public class SesiBelajarTests
{
    [Fact]
    public void SesiBelajar_MenyelesaikanDunia1MembukaDunia2DanMemicuEvent()
    {
        var memori = new PenyimpananMemori();
        var sesi = new SesiBelajar(memori);

        int jumlahEvent = 0;
        sesi.ProgresBerubah += (_, _) => jumlahEvent++;

        Assert.True(sesi.ApakahDuniaTerbuka(0));
        Assert.False(sesi.ApakahDuniaTerbuka(1));

        Assert.Throws<InvalidOperationException>(() => sesi.PilihDunia(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => sesi.PilihDunia(99));

        sesi.PilihDunia(0);
        int jumlahTantangan = sesi.DuniaAktif.DaftarTantangan.Count;
        Assert.Equal(10, jumlahTantangan);

        // Selesaikan seluruh 10 tantangan Dunia 1 (7 latihan + 3 ronde bos)
        for (int i = 0; i < jumlahTantangan; i++)
        {
            var tantangan = sesi.TantanganAktif;
            var jawaban = BuatJawabanBenar(tantangan);
            var hasil = sesi.KirimJawaban(jawaban);

            Assert.True(hasil.Benar);
            if (i == 7)
            {
                // Ronde bos 1: bos belum kalah dan dunia 2 belum terbuka
                Assert.False(hasil.TantanganBosTerkalahkan);
                Assert.False(sesi.ApakahBosTerkalahkan(0));
                Assert.False(sesi.ApakahDuniaTerbuka(1));
            }

            if (i < jumlahTantangan - 1)
            {
                Assert.True(sesi.LanjutTantangan());
            }
            else
            {
                Assert.True(hasil.TantanganBosTerkalahkan);
                Assert.False(sesi.LanjutTantangan());
            }
        }

        Assert.True(sesi.ApakahBosTerkalahkan(0));
        Assert.True(sesi.ApakahDuniaTerbuka(1));
        Assert.Equal(3, sesi.BintangDunia(0));
        Assert.Equal(1150, sesi.TotalSkor); // 7 * 100 + 3 * 150
        Assert.True(jumlahEvent >= 10);

        // Muat ulang sesi baru dengan IPenyimpanan yang sama -> progres tetap ada
        var sesiBaru = new SesiBelajar(memori);
        Assert.True(sesiBaru.ApakahBosTerkalahkan(0));
        Assert.True(sesiBaru.ApakahDuniaTerbuka(1));
        Assert.Equal(1150, sesiBaru.TotalSkor);
    }

    [Fact]
    public void SesiBelajar_StrategiPenilaiKetat_MengurangiPoinLebihBesar()
    {
        var sesiStandar = new SesiBelajar(new PenyimpananMemori(), Logika.Konten.PabrikDunia.BuatSemuaDunia(), new PenilaiSkorStandar());
        var sesiKetat = new SesiBelajar(new PenyimpananMemori(), Logika.Konten.PabrikDunia.BuatSemuaDunia(), new PenilaiSkorKetat());

        // Salah 1 kali lalu benar pada tantangan pertama (poin maks 100)
        sesiStandar.KirimJawaban(JawabanTantangan.DariIsian("999"));
        var hasilStandar = sesiStandar.KirimJawaban(BuatJawabanBenar(sesiStandar.TantanganAktif));

        sesiKetat.KirimJawaban(JawabanTantangan.DariIsian("999"));
        var hasilKetat = sesiKetat.KirimJawaban(BuatJawabanBenar(sesiKetat.TantanganAktif));

        Assert.Equal(80, hasilStandar.PoinDiperoleh);
        Assert.Equal(65, hasilKetat.PoinDiperoleh);
    }

    [Fact]
    public void ParseProgresStrict_JsonRusak_MelemparProgresRusakExceptionDanDipulihkanSesi()
    {
        Assert.Throws<ProgresRusakException>(() => SesiBelajar.ParseProgresStrict("{bukan json", 4));

        var memoriKorup = new PenyimpananMemori();
        memoriKorup.Simpan(SesiBelajar.KunciProgres, "{rusak_total");

        var sesi = new SesiBelajar(memoriKorup);
        Assert.NotNull(sesi.PeringatanPemulihanProgres);
        Assert.True(sesi.ApakahDuniaTerbuka(0));
        Assert.False(sesi.ApakahDuniaTerbuka(1));
        Assert.Equal(0, sesi.TotalSkor);
    }

    internal static JawabanTantangan BuatJawabanBenar(Tantangan tantangan)
    {
        if (tantangan is IsianAljabar isian)
            return JawabanTantangan.DariIsian(isian.KunciJawaban[0]);

        if (tantangan is UrutanLangkah urutan)
            return JawabanTantangan.DariUrutan(Enumerable.Range(0, urutan.LangkahBenar.Count));

        throw new InvalidOperationException("Jenis tantangan tidak dikenali pada helper pengujian.");
    }
}
