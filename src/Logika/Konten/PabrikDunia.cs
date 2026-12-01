using Logika.Model;

namespace Logika.Konten;

/// <summary>
/// Menyediakan 4 dunia dan 32 tantangan aljabar kelas VII SMP berdasarkan Bab 4 Bentuk Aljabar.
/// </summary>
public static class PabrikDunia
{
    public static IReadOnlyList<Dunia> BuatSemuaDunia()
    {
        return new List<Dunia>
        {
            BuatDunia1(),
            BuatDunia2(),
            BuatDunia3(),
            BuatDunia4()
        }.AsReadOnly();
    }

    private static Dunia BuatDunia1()
    {
        var tantangan = new List<Tantangan>
        {
            new IsianAljabar(
                id: "D1-01",
                judul: "Mengenal Koefisien",
                instruksi: "Pada bentuk aljabar 7p - 4, berapakah koefisien dari variabel p?",
                ekspresiSebelumKotak: "Koefisien dari p adalah ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["7"],
                petunjukAwal: "Koefisien adalah angka pengali yang menempel di depan variabel p.",
                petunjukLanjutan: "Perhatikan suku 7p: angka yang mengalikan huruf p adalah 7, sedangkan -4 adalah konstanta.",
                contohKembar: "Contoh kembar: Pada 9k + 2, koefisien dari k adalah 9.",
                pembahasan: "Pada 7p - 4, angka 7 mengalikan variabel p sehingga koefisien p adalah 7."),

            new IsianAljabar(
                id: "D1-02",
                judul: "Mengenal Konstanta",
                instruksi: "Pada bentuk aljabar 5x + 9, bilangan manakah yang merupakan konstanta (suku tanpa variabel)?",
                ekspresiSebelumKotak: "Konstantanya adalah ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["9"],
                petunjukAwal: "Cari bilangan yang berdiri sendiri dan tidak diikuti huruf x.",
                petunjukLanjutan: "5 adalah koefisien x, sedangkan suku yang tidak memuat huruf x adalah bilangan tetap di belakang.",
                contohKembar: "Contoh kembar: Pada 4y + 11, konstantanya adalah 11.",
                pembahasan: "Konstanta adalah suku yang nilainya tetap tanpa variabel, yaitu 9."),

            new IsianAljabar(
                id: "D1-03",
                judul: "Menjumlahkan Suku Sejenis",
                instruksi: "Lengkapi bentuk berikut dengan menjumlahkan koefisien suku yang sejenis.",
                ekspresiSebelumKotak: "2r + 3r = ",
                ekspresiSesudahKotak: " r",
                kunciJawaban: ["5"],
                petunjukAwal: "Variabel kedua suku sama (r). Cukup jumlahkan angka koefisien di depan r.",
                petunjukLanjutan: "2 botol + 3 botol = (2 + 3) botol. Hitung 2 + 3 untuk mengisi kotak sebelum huruf r.",
                contohKembar: "Contoh kembar: 4m + 2m = 6m, jadi angkanya adalah 6.",
                pembahasan: "Karena 2r dan 3r sama-sama bervariabel r, koefisiennya dijumlahkan: (2 + 3)r = 5r."),

            new IsianAljabar(
                id: "D1-04",
                judul: "Mengurangkan Suku Sejenis",
                instruksi: "Sederhanakan pengurangan suku sejenis berikut menjadi satu suku.",
                ekspresiSebelumKotak: "8m - 3m = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["5m"],
                petunjukAwal: "Kedua suku memiliki variabel m yang sama. Kurangkan koefisiennya dan tetap tuliskan huruf m.",
                petunjukLanjutan: "Hitung (8 - 3) lalu sertakan variabel m di belakang angka hasilnya.",
                contohKembar: "Contoh kembar: 9t - 4t = (9 - 4)t = 5t.",
                pembahasan: "8m - 3m = (8 - 3)m = 5m."),

            new UrutanLangkah(
                id: "D1-05",
                judul: "Memilah Suku Berpangkat Berbeda",
                instruksi: "Susun langkah penyederhanaan 4x + 2x² + 3x - x² agar tidak tertukar suku sejenisnya!",
                langkahBenar:
                [
                    "Kelompokkan suku bervariabel x: 4x dan 3x (sejenis).",
                    "Kelompokkan suku bervariabel x²: 2x² dan -x² (berbeda pangkat dari x).",
                    "Hitung tiap kelompok: (4 + 3)x = 7x dan (2 - 1)x² = x².",
                    "Tuliskan hasil akhir: x² + 7x tanpa menggabungkan x² dengan x."
                ],
                urutanAcakAwal: [2, 0, 3, 1],
                petunjukPerLangkah:
                [
                    "Mulailah dengan memisahkan suku x dari suku x² terlebih dahulu.",
                    "Setelah suku x, identifikasi kelompok suku berikutnya yang berpangkat dua (x²).",
                    "Jumlahkan atau kurangkan koefisien pada masing-masing kelompok sebelum menulis hasil akhir.",
                    "Langkah terakhir adalah menggabungkan kedua hasil terpisah menjadi x² + 7x."
                ],
                contohKembar: "Contoh kembar: 5a + 3a² - 2a = (5a - 2a) + 3a² = 3a² + 3a (x dan x² tidak disatukan).",
                pembahasan: "Suku 4x dan 3x sejenis, sedangkan 2x² dan -x² sejenis sesamanya. Hasil akhirnya x² + 7x."),

            new IsianAljabar(
                id: "D1-06",
                judul: "Menghindari Penyatuan Suku Tak Sejenis",
                instruksi: "Sederhanakan 5a + 3 + 2a. Ingat, konstanta 3 tidak bervariabel a sehingga tidak boleh digabung dengan a!",
                ekspresiSebelumKotak: "5a + 3 + 2a = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["7a+3", "3+7a"],
                petunjukAwal: "Gabungkan hanya suku yang sama-sama memiliki huruf a, lalu biarkan + 3 tetap terpisah.",
                petunjukLanjutan: "5a + 2a = 7a. Konstanta 3 tetap ditulis + 3 karena 7a + 3 sudah merupakan bentuk akhir yang selesai.",
                contohKembar: "Contoh kembar: 3x + 2 + 4x = 7x + 2 (bukan 9x).",
                pembahasan: "5a + 2a = 7a, sedangkan 3 adalah konstanta. Jadi hasil paling sederhana adalah 7a + 3."),

            new UrutanLangkah(
                id: "D1-07",
                judul: "Makna Variabel pada Soal Cerita",
                instruksi: "Ibu membeli p kantong jeruk (tiap kantong berisi 6 jeruk) dan 4 buah apel. Susun langkah menentukan total buah!",
                langkahBenar:
                [
                    "Pahami bahwa p menyatakan banyak kantong jeruk (bilangan), bukan singkatan kata.",
                    "Hitung banyak jeruk dalam p kantong: 6 × p = 6p buah.",
                    "Tambahkan 4 buah apel sebagai bilangan tetap: 6p + 4.",
                    "Berhenti di bentuk 6p + 4 karena 6p dan 4 tidak sejenis."
                ],
                urutanAcakAwal: [1, 3, 0, 2],
                petunjukPerLangkah:
                [
                    "Awali dengan memahami arti huruf p agar tidak keliru menganggapnya singkatan nama buah.",
                    "Setelah tahu arti p, kalikan isi per kantong dengan banyak kantong (6 × p).",
                    "Setelah menghitung banyak jeruk (6p), barulah tambahkan 4 buah apel.",
                    "Langkah terakhir menegaskan bahwa bentuk akhir 6p + 4 sudah selesai."
                ],
                contohKembar: "Contoh kembar: k kotak berisi 5 pensil ditambah 2 penghapus -> 5k + 2 benda.",
                pembahasan: "Huruf p mewakili banyaknya kantong, sehingga total buah adalah 6p + 4."),

            new IsianAljabar(
                id: "D1-08",
                judul: "Bos Ronde 1: Golem Simbol",
                instruksi: "TANTANGAN BOS RONDE 1/3! Sederhanakan seluruh suku sejenis: 4k + 7 + 2k - 2 - 3k.",
                ekspresiSebelumKotak: "4k + 7 + 2k - 2 - 3k = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["3k+5", "5+3k"],
                petunjukAwal: "Pisahkan menjadi dua kelompok: suku bervariabel k (4k + 2k - 3k) dan konstanta (7 - 2).",
                petunjukLanjutan: "Hitung 4 + 2 - 3 untuk koefisien k, dan 7 - 2 untuk konstanta. Ingat, hasil 3k + 5 tidak digabung menjadi 8k.",
                contohKembar: "Contoh kembar: 5x + 8 + x - 3 - 2x = (5 + 1 - 2)x + (8 - 3) = 4x + 5.",
                pembahasan: "Kelompok k: (4 + 2 - 3)k = 3k. Kelompok konstanta: 7 - 2 = 5. Hasilnya adalah 3k + 5.",
                apakahBos: true),

            new IsianAljabar(
                id: "D1-09",
                judul: "Bos Ronde 2: Golem Simbol",
                instruksi: "TANTANGAN BOS RONDE 2/3! Golem Simbol mengacak tanda. Pada bentuk aljabar 5m² - 3m + 8, berapakah koefisien dari m? (Perhatikan tandanya!)",
                ekspresiSebelumKotak: "Koefisien dari m adalah ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["-3"],
                petunjukAwal: "Koefisien ikut membawa tanda di depannya. Suku yang memuat m (bukan m²) adalah -3m.",
                petunjukLanjutan: "Suku 5m² berpangkat dua sehingga bukan suku m. Lihat angka pengali pada suku -3m beserta tandanya.",
                contohKembar: "Contoh kembar: Pada 4a² - 7a + 1, koefisien a adalah -7 (koefisien a² adalah 4).",
                pembahasan: "Suku yang memuat m adalah -3m, sehingga koefisien m adalah -3 (tanda minus ikut). 5 adalah koefisien m² dan 8 adalah konstanta.",
                apakahBos: true),

            new IsianAljabar(
                id: "D1-10",
                judul: "Bos Ronde 3 (Final): Golem Simbol",
                instruksi: "TANTANGAN BOS RONDE 3/3 (FINAL)! Sederhanakan dengan teliti: 2x² + 5x - x² + 3 - 2x. Ketik x^2 untuk x kuadrat.",
                ekspresiSebelumKotak: "2x² + 5x - x² + 3 - 2x = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["x^2+3x+3", "x^2+3+3x", "3x+x^2+3", "3+3x+x^2", "1x^2+3x+3"],
                petunjukAwal: "Pisahkan tiga kelompok: suku x² (2x² dan -x²), suku x (5x dan -2x), dan konstanta (3).",
                petunjukLanjutan: "Hitung (2 - 1)x² dan (5 - 2)x. Ingat x² dan x tidak boleh digabung, lalu tambahkan konstantanya.",
                contohKembar: "Contoh kembar: 3a² + 4a - a² - a + 2 = 2a² + 3a + 2.",
                pembahasan: "(2x² - x²) + (5x - 2x) + 3 = x² + 3x + 3.",
                apakahBos: true)
        };

        return new Dunia(
            nomor: 1,
            kode: "D1",
            nama: "Gerbang Simbol",
            tema: "Variabel, Koefisien, Konstanta, & Suku Sejenis",
            namaBos: "Golem Simbol",
            ringkasanMateri: "Mengenali koefisien dan konstanta, memaknai variabel sebagai bilangan yang belum diketahui, serta menyederhanakan suku sejenis tanpa mencampur suku berbeda.",
            daftarTantangan: tantangan);
    }

    private static Dunia BuatDunia2()
    {
        var tantangan = new List<Tantangan>
        {
            new IsianAljabar(
                id: "D2-01",
                judul: "Perkalian Angka dengan Suku Aljabar",
                instruksi: "Sederhanakan perkalian berikut (ingat notasi berdempetan 3x berarti 3 × x).",
                ekspresiSebelumKotak: "4 × 3x = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["12x"],
                petunjukAwal: "Kalikan kedua bilangan koefisien (4 × 3), lalu pertahankan variabel x.",
                petunjukLanjutan: "4 × (3 × x) = (4 × 3) × x. Hitung 4 × 3 lalu tuliskan x di belakangnya.",
                contohKembar: "Contoh kembar: 5 × 2y = (5 × 2)y = 10y.",
                pembahasan: "4 × 3x = (4 × 3)x = 12x."),

            new IsianAljabar(
                id: "D2-02",
                judul: "Substitusi Nilai Variabel",
                instruksi: "Jika x = 3, hitung nilai bentuk aljabar 2x + 5. Ingat: 2x adalah perkalian 2 × x, bukan angka 23!",
                ekspresiSebelumKotak: "Untuk x = 3, nilai 2x + 5 = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["11"],
                petunjukAwal: "Ganti x dengan 3 menggunakan perkalian: 2 × 3 + 5.",
                petunjukLanjutan: "Kerjakan perkalian terlebih dahulu: 2 × 3 = 6, lalu tambahkan 5.",
                contohKembar: "Contoh kembar: Jika a = 4, nilai 3a + 2 = 3(4) + 2 = 12 + 2 = 14.",
                pembahasan: "2(3) + 5 = 6 + 5 = 11."),

            new IsianAljabar(
                id: "D2-03",
                judul: "Substitusi Dua Variabel",
                instruksi: "Jika a = 4 dan b = 2, berapakah nilai dari 3a - 2b + 1?",
                ekspresiSebelumKotak: "3a - 2b + 1 = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["9"],
                petunjukAwal: "Ganti a dengan 4 dan b dengan 2: 3(4) - 2(2) + 1.",
                petunjukLanjutan: "Hitung 3 × 4 = 12 dan 2 × 2 = 4 terlebih dahulu, baru hitung 12 - 4 + 1.",
                contohKembar: "Contoh kembar: Untuk p = 5, q = 3, nilai 2p - q + 4 = 2(5) - 3 + 4 = 11.",
                pembahasan: "3(4) - 2(2) + 1 = 12 - 4 + 1 = 9."),

            new IsianAljabar(
                id: "D2-04",
                judul: "Menjumlahkan Dua Bentuk Aljabar",
                instruksi: "Jumlahkan kedua bentuk aljabar berikut dan gabungkan suku sejenisnya.",
                ekspresiSebelumKotak: "(2x + 5) + (3x - 1) = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["5x+4", "4+5x"],
                petunjukAwal: "Jumlahkan suku x dengan suku x (2x + 3x), serta konstanta dengan konstanta (5 - 1).",
                petunjukLanjutan: "2x + 3x = 5x dan 5 + (-1) = 4. Gabungkan kedua hasil itu.",
                contohKembar: "Contoh kembar: (4y + 6) + (2y - 2) = 6y + 4.",
                pembahasan: "(2x + 3x) + (5 - 1) = 5x + 4."),

            new UrutanLangkah(
                id: "D2-05",
                judul: "Meracik Takaran Ramuan",
                instruksi: "Takaran ramuan adalah 3p + 2q ml. Jika p = 5 dan q = 4, susun langkah menghitung total takarannya!",
                langkahBenar:
                [
                    "Tuliskan rumus bentuk aljabar yang diketahui: 3p + 2q dengan p = 5 dan q = 4.",
                    "Ganti huruf menjadi perkalian (bukan ditempel): 3(5) + 2(4).",
                    "Hitung masing-masing perkalian terlebih dahulu: 15 + 8.",
                    "Jumlahkan hasilnya sehingga total takaran ramuan adalah 23 ml."
                ],
                urutanAcakAwal: [2, 1, 3, 0],
                petunjukPerLangkah:
                [
                    "Mulailah dengan menuliskan bentuk aljabar serta nilai p dan q yang diketahui.",
                    "Langkah kedua adalah mengganti (substitusi) p dan q menggunakan tanda kurung perkalian.",
                    "Sebelum menjumlahkan, selesaikan dulu perkalian 3 × 5 dan 2 × 4.",
                    "Terakhir, jumlahkan 15 + 8 untuk menjawab pertanyaan total takaran."
                ],
                contohKembar: "Contoh kembar: 2m + 4n dengan m = 3, n = 5 -> 2(3) + 4(5) = 6 + 20 = 26.",
                pembahasan: "3(5) + 2(4) = 15 + 8 = 23 ml."),

            new IsianAljabar(
                id: "D2-06",
                judul: "Perkalian Suku Berpangkat",
                instruksi: "Sederhanakan perkalian dua suku aljabar berikut (ketik x^2 untuk x kuadrat).",
                ekspresiSebelumKotak: "2x × 3x = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["6x^2", "6x²"],
                petunjukAwal: "Kalikan koefisiennya (2 × 3) dan ingat bahwa x × x = x^2.",
                petunjukLanjutan: "2 × 3 = 6 dan x × x = x^2, sehingga hasilnya bukan 6x melainkan 6x^2.",
                contohKembar: "Contoh kembar: 4a × 2a = (4 × 2)(a × a) = 8a^2.",
                pembahasan: "2x × 3x = (2 × 3) × (x × x) = 6x²."),

            new IsianAljabar(
                id: "D2-07",
                judul: "Menghitung Nilai Bentuk Kuadrat",
                instruksi: "Jika y = 4, berapakah nilai dari y² - 3y?",
                ekspresiSebelumKotak: "Untuk y = 4, nilai y² - 3y = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["4"],
                petunjukAwal: "Ingat y² artinya y × y, yaitu 4 × 4, bukan 4 × 2.",
                petunjukLanjutan: "Hitung y² = 4 × 4 = 16 dan 3y = 3 × 4 = 12, lalu kurangkan keduanya.",
                contohKembar: "Contoh kembar: Untuk k = 5, k² - 2k = 25 - 10 = 15.",
                pembahasan: "4² - 3(4) = 16 - 12 = 4."),

            new UrutanLangkah(
                id: "D2-08",
                judul: "Bos Ronde 1: Naga Ramuan",
                instruksi: "TANTANGAN BOS RONDE 1/3! Ramuan butuh 2 botol sari akar (a ml per botol) ditambah 5 ml madu, lalu dibuat 3 kali lipat. Jika a = 10, berapa ml total ramuan?",
                langkahBenar:
                [
                    "Tentukan pemisalan: a menyatakan isi 1 botol sari akar dalam ml.",
                    "Susun bentuk aljabar untuk 1 kali racikan: 2a + 5 ml.",
                    "Kalikan 3 untuk 3 kali lipat takaran: 3(2a + 5) = 6a + 15.",
                    "Substitusi a = 10 sehingga 6(10) + 15 = 75 ml untuk menjawab pertanyaan akhir."
                ],
                urutanAcakAwal: [3, 0, 2, 1],
                petunjukPerLangkah:
                [
                    "Awali dari pemisalan apa yang diwakili oleh variabel a.",
                    "Setelah pemisalan, tulis bentuk aljabar untuk 1 kali racikan terlebih dahulu.",
                    "Berikutnya, kalikan seluruh racikan dengan 3 karena dibuat 3 kali lipat.",
                    "Akhiri dengan memasukkan a = 10 agar pertanyaan total ml terjawab."
                ],
                contohKembar: "Contoh kembar: 2(3x + 1) untuk x = 4 -> 6x + 2 = 6(4) + 2 = 26.",
                pembahasan: "3(2a + 5) = 6a + 15. Saat a = 10, totalnya 6(10) + 15 = 75 ml.",
                apakahBos: true),

            new IsianAljabar(
                id: "D2-09",
                judul: "Bos Ronde 2: Naga Ramuan",
                instruksi: "TANTANGAN BOS RONDE 2/3! Naga Ramuan menyemburkan bilangan negatif. Jika x = -2, berapakah nilai 3x² + 4x - 1?",
                ekspresiSebelumKotak: "Untuk x = -2, nilai 3x² + 4x - 1 = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["3"],
                petunjukAwal: "Hitung x² dulu: (-2) × (-2) = 4 (positif!), lalu kalikan dengan 3.",
                petunjukLanjutan: "3x² = 3 × 4 = 12 dan 4x = 4 × (-2) = -8. Hitung 12 + (-8) - 1.",
                contohKembar: "Contoh kembar: Jika a = -3, nilai a² + 2a = 9 + (-6) = 3.",
                pembahasan: "3(-2)² + 4(-2) - 1 = 3(4) - 8 - 1 = 12 - 8 - 1 = 3.",
                apakahBos: true),

            new IsianAljabar(
                id: "D2-10",
                judul: "Bos Ronde 3 (Final): Naga Ramuan",
                instruksi: "TANTANGAN BOS RONDE 3/3 (FINAL)! Gabungkan ketiga takaran ramuan berikut menjadi bentuk paling sederhana.",
                ekspresiSebelumKotak: "(3a - 2b) + (a + 5b) - 2a = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["2a+3b", "3b+2a"],
                petunjukAwal: "Kedua kurung didahului tanda + sehingga bisa langsung dibuka. Lalu kelompokkan suku a dan suku b.",
                petunjukLanjutan: "Suku a: 3a + a - 2a. Suku b: -2b + 5b. Hitung koefisien masing-masing kelompok.",
                contohKembar: "Contoh kembar: (4p - q) + (p + 3q) - 3p = 2p + 2q.",
                pembahasan: "3a + a - 2a = 2a dan -2b + 5b = 3b, sehingga hasilnya 2a + 3b.",
                apakahBos: true)
        };

        return new Dunia(
            nomor: 2,
            kode: "D2",
            nama: "Bengkel Ramuan",
            tema: "Operasi Aljabar & Substitusi Nilai",
            namaBos: "Naga Ramuan",
            ringkasanMateri: "Melakukan perkalian dan penjumlahan suku aljabar serta mensubstitusikan nilai bilangan ke dalam variabel dengan tepat.",
            daftarTantangan: tantangan);
    }

    private static Dunia BuatDunia3()
    {
        var tantangan = new List<Tantangan>
        {
            new IsianAljabar(
                id: "D3-01",
                judul: "Sifat Distributif Positif",
                instruksi: "Jabarkan bentuk perkalian kurung berikut dengan mengalikan 3 ke setiap suku di dalam kurung.",
                ekspresiSebelumKotak: "3(2x + 4) = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["6x+12", "12+6x"],
                petunjukAwal: "Kalikan 3 dengan 2x, dan kalikan juga 3 dengan +4.",
                petunjukLanjutan: "3 × 2x = 6x dan 3 × 4 = 12. Jangan lupa mengalikan suku kedua di dalam kurung!",
                contohKembar: "Contoh kembar: 2(5p + 3) = 10p + 6.",
                pembahasan: "3(2x + 4) = (3 × 2x) + (3 × 4) = 6x + 12."),

            new IsianAljabar(
                id: "D3-02",
                judul: "Tanda Minus di Depan Kurung",
                instruksi: "Hati-hati! Tanda minus berlaku untuk SEMUA suku di dalam kurung.",
                ekspresiSebelumKotak: "-(3x - 5) = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["-3x+5", "5-3x"],
                petunjukAwal: "Bayangkan ada angka -1 di depan kurung: -1 × (3x) dan -1 × (-5).",
                petunjukLanjutan: "Minus bertemu 3x menjadi -3x, sedangkan minus bertemu -5 berubah menjadi +5.",
                contohKembar: "Contoh kembar: -(4a - 7) = -4a + 7.",
                pembahasan: "-(3x - 5) = -1(3x) - 1(-5) = -3x + 5."),

            new IsianAljabar(
                id: "D3-03",
                judul: "Distributif Koefisien Negatif",
                instruksi: "Jabarkan perkalian bilangan negatif berikut secara teliti.",
                ekspresiSebelumKotak: "-2(4p - 3) = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["-8p+6", "6-8p"],
                petunjukAwal: "Kalikan -2 dengan 4p, lalu kalikan -2 dengan -3.",
                petunjukLanjutan: "-2 × 4p = -8p, dan negatif × negatif pada -2 × (-3) menghasilkan +6.",
                contohKembar: "Contoh kembar: -3(2m - 4) = -6m + 12.",
                pembahasan: "-2(4p - 3) = (-2 × 4p) + (-2 × -3) = -8p + 6."),

            new UrutanLangkah(
                id: "D3-04",
                judul: "Menjinakkan Kurung Bertanda Minus",
                instruksi: "Susun langkah penyederhanaan 7x - 2(3x - 4) dari awal sampai bentuk paling sederhana!",
                langkahBenar:
                [
                    "Kalikan -2 ke setiap suku dalam kurung: -2(3x) = -6x dan -2(-4) = +8.",
                    "Tulis ulang bentuk tanpa kurung: 7x - 6x + 8.",
                    "Kelompokkan koefisien suku sejenis: (7 - 6)x + 8.",
                    "Tuliskan hasil sederhana akhir: x + 8."
                ],
                urutanAcakAwal: [1, 3, 0, 2],
                petunjukPerLangkah:
                [
                    "Kerjakan bagian perkalian kurung -2(3x - 4) terlebih dahulu sebelum mengurangkan dari 7x.",
                    "Setelah menjabarkan -6x + 8, tuliskan kembali satu baris lengkap bersama 7x.",
                    "Gabungkan suku sejenis 7x dan -6x sebelum menulis hasil akhir.",
                    "Hasil akhirnya adalah 1x + 8 atau ditulis x + 8."
                ],
                contohKembar: "Contoh kembar: 5y - 2(y - 3) = 5y - 2y + 6 = 3y + 6.",
                pembahasan: "7x - 2(3x - 4) = 7x - 6x + 8 = x + 8."),

            new IsianAljabar(
                id: "D3-05",
                judul: "Pengurangan Dua Bentuk Aljabar",
                instruksi: "Sederhanakan pengurangan berikut (perhatikan tanda minus pada kurung kedua!).",
                ekspresiSebelumKotak: "(5a + 2) - (2a - 6) = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["3a+8", "8+3a"],
                petunjukAwal: "Buka kurung kedua terlebih dahulu: -(2a - 6) menjadi -2a + 6.",
                petunjukLanjutan: "Gabungkan 5a - 2a = 3a dan 2 + 6 = 8 (bukan 2 - 6!).",
                contohKembar: "Contoh kembar: (6k + 1) - (2k - 4) = 6k + 1 - 2k + 4 = 4k + 5.",
                pembahasan: "5a + 2 - 2a + 6 = 3a + 8."),

            new IsianAljabar(
                id: "D3-06",
                judul: "Pemfaktoran Konstanta Persekutuan",
                instruksi: "Faktorkan bentuk 6x + 9 dengan mengeluarkan faktor 3 ke luar kurung.",
                ekspresiSebelumKotak: "6x + 9 = 3(",
                ekspresiSesudahKotak: ")",
                kunciJawaban: ["2x+3", "3+2x"],
                petunjukAwal: "Bagi setiap suku pada 6x + 9 dengan 3 untuk mengisi bagian di dalam kurung.",
                petunjukLanjutan: "6x ÷ 3 = 2x dan 9 ÷ 3 = 3. Cek balik: apakah 3(2x + 3) = 6x + 9?",
                contohKembar: "Contoh kembar: 4y + 10 = 2(2y + 5), jadi isi kurungnya 2y + 5.",
                pembahasan: "Karena 6x = 3 × 2x dan 9 = 3 × 3, maka 6x + 9 = 3(2x + 3)."),

            new IsianAljabar(
                id: "D3-07",
                judul: "Pemfaktoran dengan Variabel Persekutuan",
                instruksi: "Faktorkan bentuk 4x² + 8x dengan mengeluarkan 4x ke luar kurung.",
                ekspresiSebelumKotak: "4x² + 8x = 4x(",
                ekspresiSesudahKotak: ")",
                kunciJawaban: ["x+2", "2+x"],
                petunjukAwal: "Bagi masing-masing suku 4x² dan 8x dengan 4x.",
                petunjukLanjutan: "4x² ÷ 4x = x dan 8x ÷ 4x = 2. Cek balik: 4x(x + 2) = 4x² + 8x.",
                contohKembar: "Contoh kembar: 3a² + 6a = 3a(a + 2).",
                pembahasan: "4x² + 8x = 4x(x + 2)."),

            new UrutanLangkah(
                id: "D3-08",
                judul: "Bos Ronde 1: Penyihir Kurung",
                instruksi: "TANTANGAN BOS RONDE 1/3! Susun langkah penyederhanaan 5(2m - 1) - 3(m - 4) sampai tuntas!",
                langkahBenar:
                [
                    "Jabarkan kurung pertama dengan sifat distributif: 5(2m - 1) = 10m - 5.",
                    "Jabarkan kurung kedua beserta tanda minusnya: -3(m - 4) = -3m + 12.",
                    "Gabungkan kedua hasil penjabaran: 10m - 5 - 3m + 12.",
                    "Hitung suku sejenis dan konstanta sehingga menjadi 7m + 7."
                ],
                urutanAcakAwal: [2, 0, 3, 1],
                petunjukPerLangkah:
                [
                    "Mulailah dengan menjabarkan kurung pertama 5(2m - 1).",
                    "Selanjutnya jabarkan kurung kedua -3(m - 4) dengan teliti pada tanda minus.",
                    "Tulis gabungan kedua hasil penjabaran sebelum menyederhanakan suku sejenis.",
                    "Langkah akhir menggabungkan 10m - 3m = 7m dan -5 + 12 = 7."
                ],
                contohKembar: "Contoh kembar: 4(2x - 1) - 2(x - 3) = 8x - 4 - 2x + 6 = 6x + 2.",
                pembahasan: "5(2m - 1) - 3(m - 4) = 10m - 5 - 3m + 12 = 7m + 7.",
                apakahBos: true),

            new IsianAljabar(
                id: "D3-09",
                judul: "Bos Ronde 2: Penyihir Kurung",
                instruksi: "TANTANGAN BOS RONDE 2/3! Penyihir Kurung memasang jebakan tanda minus. Jabarkan lalu sederhanakan bentuk berikut.",
                ekspresiSebelumKotak: "4 - 2(3 - x) = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["2x-2", "-2+2x"],
                petunjukAwal: "Kerjakan perkalian -2(3 - x) dulu sebelum menghitung 4 dikurangi apa pun.",
                petunjukLanjutan: "-2 × 3 = -6 dan -2 × (-x) = +2x. Jadi 4 - 6 + 2x, lalu gabungkan konstantanya.",
                contohKembar: "Contoh kembar: 5 - 3(2 - y) = 5 - 6 + 3y = 3y - 1.",
                pembahasan: "4 - 2(3 - x) = 4 - 6 + 2x = 2x - 2. Ingat: jangan menghitung 4 - 2 = 2 lebih dulu!",
                apakahBos: true),

            new IsianAljabar(
                id: "D3-10",
                judul: "Bos Ronde 3 (Final): Penyihir Kurung",
                instruksi: "TANTANGAN BOS RONDE 3/3 (FINAL)! Faktorkan 12y - 18 dengan mengeluarkan faktor persekutuan terbesar (FPB), yaitu 6.",
                ekspresiSebelumKotak: "12y - 18 = 6(",
                ekspresiSesudahKotak: ")",
                kunciJawaban: ["2y-3", "-3+2y"],
                petunjukAwal: "Bagi setiap suku dengan 6: 12y ÷ 6 dan -18 ÷ 6.",
                petunjukLanjutan: "Hasil bagi suku pertama memuat y, hasil bagi suku kedua bertanda negatif. Cek balik dengan mengalikan 6 ke isi kurungmu.",
                contohKembar: "Contoh kembar: 10m - 15 = 5(2m - 3).",
                pembahasan: "12y = 6 × 2y dan -18 = 6 × (-3), sehingga 12y - 18 = 6(2y - 3).",
                apakahBos: true)
        };

        return new Dunia(
            nomor: 3,
            kode: "D3",
            nama: "Labirin Tanda & Kurung",
            tema: "Sifat Distributif, Tanda Minus, & Pemfaktoran",
            namaBos: "Penyihir Kurung",
            ringkasanMateri: "Menguasai sifat distributif, ketelitian tanda minus di depan tanda kurung seperti -(3x - 5), serta pemfaktoran bentuk aljabar sederhana.",
            daftarTantangan: tantangan);
    }

    private static Dunia BuatDunia4()
    {
        var tantangan = new List<Tantangan>
        {
            new IsianAljabar(
                id: "D4-01",
                judul: "Memodelkan Uang Kembalian",
                instruksi: "Harga 1 buku adalah x rupiah. Rina membeli 4 buku dan membayar dengan uang 20000 rupiah. Tuliskan bentuk aljabar uang kembaliannya (tanpa titik/Rp).",
                ekspresiSebelumKotak: "Uang kembalian = ",
                ekspresiSesudahKotak: " rupiah",
                kunciJawaban: ["20000-4x", "20.000-4x"],
                petunjukAwal: "Harga 4 buku adalah 4x. Kembalian = uang yang dibayar dikurangi total belanja.",
                petunjukLanjutan: "Kurangkan total harga 4 buku (4x) dari 20000, jangan terbalik menjadi 4x - 20000.",
                contohKembar: "Contoh kembar: Beli 3 pena seharga y per pena dengan uang 10000 -> kembaliannya 10000 - 3y.",
                pembahasan: "Total belanja 4 buku adalah 4x, sehingga kembaliannya adalah 20000 - 4x."),

            new UrutanLangkah(
                id: "D4-02",
                judul: "Teka-Teki Umur Saudara",
                instruksi: "Umur Budi 3 tahun lebih tua dari adiknya. Jika jumlah umur mereka 19 tahun, susun langkah untuk menemukan umur Budi!",
                langkahBenar:
                [
                    "Misalkan a = umur adik sekarang, sehingga umur Budi = a + 3.",
                    "Susun persamaan jumlah umur: a + (a + 3) = 19 menjadi 2a + 3 = 19.",
                    "Hitung nilai a: 2a = 16, diperoleh a = 8 (umur adik 8 tahun).",
                    "Periksa pertanyaan akhir (umur Budi): 8 + 3 = 11 tahun."
                ],
                urutanAcakAwal: [2, 0, 3, 1],
                petunjukPerLangkah:
                [
                    "Mulailah dengan mendefinisikan variabel a untuk umur adik sebelum menyusun persamaan.",
                    "Setelah pemisalan jelas, ubah kalimat jumlah umur menjadi persamaan 2a + 3 = 19.",
                    "Cari nilai variabel a terlebih dahulu sebelum menghitung umur Budi.",
                    "Jangan lupa! Yang ditanya adalah umur Budi (a + 3 = 11), bukan hanya nilai a."
                ],
                contohKembar: "Contoh kembar: Umur Ani 2 tahun lebih tua dari adiknya, jumlah 14 -> a + (a+2) = 14 -> a = 6 -> Ani = 8.",
                pembahasan: "Setelah mendapat a = 8 (adik), periksa kembali pertanyaan akhir: umur Budi = 8 + 3 = 11 tahun."),

            new IsianAljabar(
                id: "D4-03",
                judul: "Keliling Persegi Panjang Aljabar",
                instruksi: "Panjang persegi panjang adalah (2x + 3) cm dan lebarnya x cm. Jika kelilingnya 30 cm, berapakah nilai x?",
                ekspresiSebelumKotak: "x = ",
                ekspresiSesudahKotak: " cm",
                kunciJawaban: ["4"],
                petunjukAwal: "Ingat rumus keliling: K = 2 × (panjang + lebar), jadi 2((2x + 3) + x) = 30.",
                petunjukLanjutan: "Sederhanakan menjadi 2(3x + 3) = 30, artinya 3x + 3 = 15, lalu cari nilai x.",
                contohKembar: "Contoh kembar: p = x + 2, l = x, keliling 20 -> 2(2x + 2) = 20 -> 2x + 2 = 10 -> x = 4.",
                pembahasan: "2(2x + 3 + x) = 30 -> 2(3x + 3) = 30 -> 3x + 3 = 15 -> 3x = 12 -> x = 4."),

            new UrutanLangkah(
                id: "D4-04",
                judul: "Misteri Kotak Kelereng",
                instruksi: "Dika punya 3 kotak berisi masing-masing n kelereng dan 5 kelereng lepas. Ia memberi 1 kotak dan 2 kelereng ke temannya. Sisa kelereng Dika 19 butir. Berapa isi 1 kotak?",
                langkahBenar:
                [
                    "Misalkan n = banyak kelereng dalam 1 kotak, sehingga mula-mula ada 3n + 5.",
                    "Kurangi dengan jumlah yang diberikan (n + 2): (3n + 5) - (n + 2) = 2n + 3.",
                    "Samakan dengan sisa kelereng: 2n + 3 = 19, sehingga 2n = 16.",
                    "Diperoleh n = 8, jadi isi 1 kotak adalah 8 kelereng."
                ],
                urutanAcakAwal: [1, 3, 0, 2],
                petunjukPerLangkah:
                [
                    "Definisikan dulu apa yang diwakili huruf n dan jumlah kelereng awal Dika.",
                    "Berikutnya kurangkan jumlah awal dengan kelereng yang diberikan.",
                    "Setelah bentuk sisa 2n + 3 ditemukan, samakan dengan 19 untuk mencari 2n.",
                    "Langkah penutup menyatakan nilai n = 8 kelereng per kotak."
                ],
                contohKembar: "Contoh kembar: (4n + 6) - (n + 1) = 20 -> 3n + 5 = 20 -> 3n = 15 -> n = 5.",
                pembahasan: "(3n + 5) - (n + 2) = 2n + 3 = 19 -> 2n = 16 -> n = 8 kelereng."),

            new IsianAljabar(
                id: "D4-05",
                judul: "Menghitung Harga Satu Pulpen",
                instruksi: "Harga 1 pulpen p rupiah dan 1 penghapus 2000 rupiah. Jika 3 pulpen dan 2 penghapus harganya 19000 rupiah, berapakah harga 1 pulpen?",
                ekspresiSebelumKotak: "Harga 1 pulpen = ",
                ekspresiSesudahKotak: " rupiah",
                kunciJawaban: ["5000", "5.000"],
                petunjukAwal: "Susun persamaannya dulu: 3p + 2(2000) = 19000.",
                petunjukLanjutan: "3p + 4000 = 19000, maka 3p = 15000. Bagi 15000 dengan 3.",
                contohKembar: "Contoh kembar: 2p + 3000 = 11000 -> 2p = 8000 -> p = 4000.",
                pembahasan: "3p + 4000 = 19000 -> 3p = 15000 -> p = 5000 rupiah."),

            new UrutanLangkah(
                id: "D4-06",
                judul: "Jangan Berhenti di Nilai x!",
                instruksi: "Tiga kali suatu bilangan dikurangi 4 hasilnya sama dengan 20. Susun langkah mencari DUA KALI bilangan tersebut!",
                langkahBenar:
                [
                    "Misalkan bilangan yang belum diketahui itu adalah x.",
                    "Ubah kalimat soal menjadi persamaan: 3x - 4 = 20.",
                    "Selesaikan persamaan: 3x = 24, diperoleh x = 8.",
                    "Jawab pertanyaan akhir (dua kali bilangan tersebut): 2 × 8 = 16."
                ],
                urutanAcakAwal: [2, 3, 0, 1],
                petunjukPerLangkah:
                [
                    "Tetapkan pemisalan variabel x terlebih dahulu sebelum menulis persamaan.",
                    "Ubah kata 'tiga kali bilangan dikurangi 4 sama dengan 20' menjadi 3x - 4 = 20.",
                    "Selesaikan persamaan hingga menemukan x = 8 sebelum menghitung dua kalinya.",
                    "Ingat pertanyaan akhirnya adalah DUA KALI bilangan tersebut, yaitu 16!"
                ],
                contohKembar: "Contoh kembar: 2x + 3 = 15 -> x = 6, lalu pertanyaan akhir tiga kali bilangan -> 3 × 6 = 18.",
                pembahasan: "3x - 4 = 20 -> x = 8. Karena yang ditanya dua kali bilangan itu, jawabannya 2 × 8 = 16."),

            new IsianAljabar(
                id: "D4-07",
                judul: "Dua Bilangan Berurutan",
                instruksi: "Jumlah dua bilangan bulat berurutan adalah 25. Berapakah bilangan yang LEBIH BESAR?",
                ekspresiSebelumKotak: "Bilangan yang lebih besar = ",
                ekspresiSesudahKotak: "",
                kunciJawaban: ["13"],
                petunjukAwal: "Misalkan bilangan kecil = x dan bilangan berikutnya = x + 1, sehingga x + (x + 1) = 25.",
                petunjukLanjutan: "Dari 2x + 1 = 25 didapat x = 12 (bilangan kecil). Jangan lupa soal menanyakan bilangan yang LEBIH BESAR!",
                contohKembar: "Contoh kembar: Jumlah dua bilangan berurutan 19 -> x + (x+1) = 19 -> x = 9 -> bilangan lebih besar = 10.",
                pembahasan: "x + (x + 1) = 25 -> 2x = 24 -> x = 12. Bilangan yang lebih besar adalah 12 + 1 = 13."),

            new UrutanLangkah(
                id: "D4-08",
                judul: "Bos Ronde 1: Raja Aljabar",
                instruksi: "TANTANGAN BOS RONDE 1/3! Kebun persegi panjang lebarnya l meter dan panjangnya (l + 4) meter. Jika kelilingnya 40 meter, susun langkah untuk menghitung LUAS kebun!",
                langkahBenar:
                [
                    "Misalkan lebar = l meter dan panjang = (l + 4) meter.",
                    "Masukkan ke rumus keliling 2(p + l) = 40: 2(l + 4 + l) = 40 menjadi 4l + 8 = 40.",
                    "Hitung ukuran sisi: 4l = 32 -> lebar l = 8 m, dan panjang = 8 + 4 = 12 m.",
                    "Jawab pertanyaan akhir (luas = panjang × lebar): 12 × 8 = 96 m²."
                ],
                urutanAcakAwal: [3, 1, 0, 2],
                petunjukPerLangkah:
                [
                    "Mulai dari pemisalan lebar dan panjang kebun dalam variabel l.",
                    "Gunakan rumus keliling persegi panjang untuk membentuk persamaan 4l + 8 = 40.",
                    "Cari nilai l terlebih dahulu dan tentukan panjang kebunnya.",
                    "Akhiri dengan menjawab pertanyaan akhir: luas kebun = 12 × 8 = 96 m²."
                ],
                contohKembar: "Contoh kembar: Lebar l, panjang l + 2, keliling 28 -> 4l + 4 = 28 -> l = 6, p = 8 -> luas = 48.",
                pembahasan: "4l + 8 = 40 -> l = 8 m dan p = 12 m. Luas kebun = 12 × 8 = 96 m².",
                apakahBos: true),

            new IsianAljabar(
                id: "D4-09",
                judul: "Bos Ronde 2: Raja Aljabar",
                instruksi: "TANTANGAN BOS RONDE 2/3! Harga 2 buku dan 3 pensil adalah 23000 rupiah. Jika harga 1 buku 7000 rupiah, berapakah harga 1 pensil? (tulis tanpa titik/Rp)",
                ekspresiSebelumKotak: "Harga 1 pensil = ",
                ekspresiSesudahKotak: " rupiah",
                kunciJawaban: ["3000", "3.000"],
                petunjukAwal: "Misalkan harga 1 pensil = p. Susun persamaannya: 2(7000) + 3p = 23000.",
                petunjukLanjutan: "14000 + 3p = 23000, sehingga 3p = 9000. Bagi kedua ruas dengan 3.",
                contohKembar: "Contoh kembar: 3 kue dan 2 roti seharga 16000, harga 1 kue 4000 -> 12000 + 2r = 16000 -> r = 2000.",
                pembahasan: "2(7000) + 3p = 23000 -> 14000 + 3p = 23000 -> 3p = 9000 -> p = 3000 rupiah.",
                apakahBos: true),

            new UrutanLangkah(
                id: "D4-10",
                judul: "Bos Ronde 3 (Final): Raja Aljabar",
                instruksi: "TANTANGAN BOS RONDE 3/3 (FINAL)! Jumlah tiga bilangan genap berurutan adalah 54. Susun langkah untuk menemukan bilangan yang TERBESAR!",
                langkahBenar:
                [
                    "Misalkan bilangan genap terkecil = n, sehingga ketiganya n, n + 2, dan n + 4.",
                    "Susun persamaan jumlah: n + (n + 2) + (n + 4) = 54 menjadi 3n + 6 = 54.",
                    "Selesaikan: 3n = 48, sehingga n = 16.",
                    "Jawab pertanyaan akhir (bilangan terbesar): n + 4 = 20."
                ],
                urutanAcakAwal: [2, 0, 3, 1],
                petunjukPerLangkah:
                [
                    "Mulailah dengan pemisalan bilangan genap terkecil sebelum menulis persamaan.",
                    "Setelah pemisalan, ubah kalimat 'jumlahnya 54' menjadi persamaan 3n + 6 = 54.",
                    "Selesaikan persamaan untuk mendapatkan nilai n terlebih dahulu.",
                    "Ingat, yang ditanya bilangan TERBESAR (n + 4), bukan n!"
                ],
                contohKembar: "Contoh kembar: Jumlah tiga bilangan ganjil berurutan 27 -> n + (n+2) + (n+4) = 27 -> n = 7 -> terbesar 11.",
                pembahasan: "n + (n + 2) + (n + 4) = 54 -> 3n + 6 = 54 -> n = 16. Bilangan terbesar = 16 + 4 = 20 (cek: 16 + 18 + 20 = 54).",
                apakahBos: true)
        };

        return new Dunia(
            nomor: 4,
            kode: "D4",
            nama: "Menara Soal Cerita",
            tema: "Pemodelan Aljabar & Pemeriksaan Pertanyaan Akhir",
            namaBos: "Raja Aljabar",
            ringkasanMateri: "Menerjemahkan soal cerita menjadi pemisalan dan persamaan aljabar, menyusun langkah penyelesaian runtut, dan memeriksa pertanyaan akhir.",
            daftarTantangan: tantangan);
    }
}
