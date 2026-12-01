using Logika.Exceptions;
using Logika.Model;
using Xunit;

namespace Logika.Tests;

public class TantanganTests
{
    [Fact]
    public void IsianAljabar_NormalisasiSpasiKapitalDanMinus_DianggapBenar()
    {
        Tantangan soal = new IsianAljabar(
            id: "T-01",
            judul: "Uji Normalisasi",
            instruksi: "Sederhanakan -(3x - 5)",
            ekspresiSebelumKotak: "-(3x - 5) = ",
            ekspresiSesudahKotak: "",
            kunciJawaban: ["-3x+5", "5-3x"],
            petunjukAwal: "Kalikan minus ke semua suku.",
            petunjukLanjutan: "Minus kali minus jadi plus.",
            contohKembar: "Contoh: -(2a - 3) = -2a + 3",
            pembahasan: "-(3x - 5) = -3x + 5");

        var hasil = soal.PeriksaJawaban(JawabanTantangan.DariIsian(" −3X + 5 "));

        Assert.True(hasil.Benar);
        Assert.Equal(100, hasil.PoinDiperoleh);
        Assert.Contains("Isian", soal.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void IsianAljabar_InputKosongDanSalahBerulang_MemberiPetunjukBertahap()
    {
        var soal = new IsianAljabar(
            id: "T-02",
            judul: "Uji Petunjuk",
            instruksi: "2r + 3r = ... r",
            ekspresiSebelumKotak: "2r + 3r = ",
            ekspresiSesudahKotak: " r",
            kunciJawaban: ["5"],
            petunjukAwal: "Jumlahkan koefisien di depan r.",
            petunjukLanjutan: "Hitung 2 + 3.",
            contohKembar: "Contoh: 4m + 2m = 6m",
            pembahasan: "2r + 3r = 5r");

        var hasilKosong = soal.Evaluasi(JawabanTantangan.DariIsian("   "), 0);
        Assert.False(hasilKosong.Benar);
        Assert.Contains("kosong", hasilKosong.PesanUmpanBalik, StringComparison.OrdinalIgnoreCase);

        var salah1 = soal.Evaluasi(JawabanTantangan.DariIsian("6"), 0);
        Assert.False(salah1.Benar);
        Assert.Equal("Jumlahkan koefisien di depan r.", salah1.Petunjuk);

        var salah2 = soal.Evaluasi(JawabanTantangan.DariIsian("7"), 1);
        Assert.False(salah2.Benar);
        Assert.Contains("Hitung 2 + 3.", salah2.Petunjuk);
        Assert.Contains("Contoh Soal Kembar", salah2.Petunjuk);

        var salah3 = soal.Evaluasi(JawabanTantangan.DariIsian("7"), 2);
        Assert.False(salah3.Benar);
        Assert.Contains("Kunci utama: 5", salah3.Petunjuk);
    }

    [Fact]
    public void UrutanLangkah_MenunjukLangkahPertamaKeliruDanValidSaatRuntut()
    {
        Tantangan soal = new UrutanLangkah(
            id: "T-03",
            judul: "Uji Urutan",
            instruksi: "Susun langkah 3x - 4 = 20",
            langkahBenar:
            [
                "Misalkan x sebagai bilangan.",
                "Tulis persamaan 3x - 4 = 20.",
                "Diperoleh 3x = 24 sehingga x = 8."
            ],
            urutanAcakAwal: [1, 2, 0],
            petunjukPerLangkah:
            [
                "Mulai dengan pemisalan x.",
                "Ubah ke bentuk persamaan.",
                "Selesaikan nilai x."
            ],
            contohKembar: "Contoh: 2x + 1 = 9 -> x = 4",
            pembahasan: "Urutan: pemisalan -> persamaan -> hitung x.");

        // Posisi 0 benar (0), posisi 1 salah (2 != 1)
        var hasilSalah = soal.PeriksaJawaban(JawabanTantangan.DariUrutan([0, 2, 1]));
        Assert.False(hasilSalah.Benar);
        Assert.Equal(1, hasilSalah.IndeksLangkahPertamaKeliru);
        Assert.Equal("Ubah ke bentuk persamaan.", hasilSalah.Petunjuk);

        var hasilBenar = soal.PeriksaJawaban(JawabanTantangan.DariUrutan([0, 1, 2]));
        Assert.True(hasilBenar.Benar);
        Assert.Null(hasilBenar.IndeksLangkahPertamaKeliru);
        Assert.Contains("Urutan", soal.ToString());
    }

    [Fact]
    public void KonstruktorTantangan_KontenTidakValid_MelemparKontenSoalException()
    {
        Assert.Throws<KontenSoalException>(() => new IsianAljabar(
            id: "T-BAD-1",
            judul: "",
            instruksi: "Isi",
            ekspresiSebelumKotak: "",
            ekspresiSesudahKotak: "",
            kunciJawaban: ["5"],
            petunjukAwal: "Awal",
            petunjukLanjutan: "Lanjut",
            contohKembar: "Kembar",
            pembahasan: "Bahas"));

        Assert.Throws<KontenSoalException>(() => new UrutanLangkah(
            id: "T-BAD-2",
            judul: "Urutan Cacat",
            instruksi: "Susun",
            langkahBenar: ["Langkah 1", "Langkah 2"],
            urutanAcakAwal: [0, 0], // duplikat, bukan permutasi valid
            petunjukPerLangkah: ["P1", "P2"],
            contohKembar: "Kembar",
            pembahasan: "Bahas"));
    }
}
