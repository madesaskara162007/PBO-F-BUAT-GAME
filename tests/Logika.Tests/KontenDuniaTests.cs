using Logika.Exceptions;
using Logika.Konten;
using Logika.Model;
using Xunit;

namespace Logika.Tests;

public class KontenDuniaTests
{
    [Fact]
    public void PabrikDunia_Memiliki4DuniaDan40TantanganYangSeluruhnyaValid()
    {
        IReadOnlyList<Dunia> semuaDunia = PabrikDunia.BuatSemuaDunia();

        Assert.Equal(4, semuaDunia.Count);
        Assert.Equal(40, semuaDunia.Sum(d => d.DaftarTantangan.Count));

        var semuaId = new HashSet<string>();

        foreach (var dunia in semuaDunia)
        {
            Assert.Equal(10, dunia.DaftarTantangan.Count);
            Assert.Equal(7, dunia.JumlahLatihan);
            Assert.Equal(3, dunia.JumlahSoalBos);
            Assert.Equal(3, dunia.DaftarTantanganBos.Count);
            Assert.True(dunia.DaftarTantanganBos.All(t => t.ApakahBos));
            Assert.True(dunia.DaftarTantangan.Take(7).All(t => !t.ApakahBos));

            foreach (var tantangan in dunia.DaftarTantangan)
            {
                Assert.True(semuaId.Add(tantangan.Id), $"ID duplikat ditemukan: {tantangan.Id}");

                if (tantangan is UrutanLangkah urutan)
                {
                    bool sudahTerurut = urutan.UrutanAcakAwal.SequenceEqual(Enumerable.Range(0, urutan.LangkahBenar.Count));
                    Assert.False(sudahTerurut, $"UrutanAcakAwal pada {tantangan.Id} belum teracak.");
                }

                var jawabanBenar = SesiBelajarTests.BuatJawabanBenar(tantangan);
                var hasil = tantangan.Evaluasi(jawabanBenar, 0);
                Assert.True(hasil.Benar, $"Kunci pada {tantangan.Id} gagal tervalidasi.");
            }
        }
    }

    [Fact]
    public void KonstruktorDunia_BosTidakDiAkhir_MelemparKontenSoalException()
    {
        var bos = new IsianAljabar("X-1", "Bos", "Isi", "", "", ["1"], "A", "B", "C", "D", apakahBos: true);
        var latihan = new IsianAljabar("X-2", "Latihan", "Isi", "", "", ["2"], "A", "B", "C", "D", apakahBos: false);

        Assert.Throws<KontenSoalException>(() =>
            new Dunia(1, "DX", "Dunia Tes", "Tema Tes", "Bos Tes", "Ringkasan Tes", [bos, latihan]));
    }
}
