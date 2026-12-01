# Menara Alkemis

Aplikasi pembelajaran desktop berbasis Windows Forms (.NET 8) untuk membantu siswa kelas VII SMP memahami **Bentuk Aljabar dan Penerapannya dalam Soal Cerita**.

## Tautan

- Paket rilis (GitHub Releases, zip yang dapat langsung dijalankan di Windows tanpa Visual Studio): https://github.com/madesaskara162007/PBO-F-BUAT-GAME/releases

## Kelompok 05

| Nama | NRP | Akun GitHub | Peran Teknis |
|---|---|---|---|
| Aston Justin Holiwono | 5025251035 | `Aston456` | Logika tantangan & penilaian aljabar (`Tantangan`, `IsianAljabar`, `UrutanLangkah`) |
| Grandira Haidee Alexandro Letik | 5025251226 | `jerrygrandyjorell-tech` | Antarmuka belajar, kartu seret-lepas, & animasi (`FormUtama`, `PanelKartuUrutan`, `PanelArenaSihir`, `PengendaliAnimasi`) |
| I Made Saskara Bawa | 5025251205 | `madesaskara162007` | Progres, alur dunia, & penyimpanan lokal (`SesiBelajar`, `Dunia`, `IPenyimpanan`, `PenyimpananJson`, `PenyimpananMemori`) |

## Ide dan pembeda

- **Ide dalam satu kalimat:** Pemain menjadi alkemis yang menjelajahi empat dunia dan mengalahkan satu bos di setiap dunia dengan menyelesaikan tantangan isian aljabar dan menyusun kartu langkah soal cerita.
- **Apa yang membuatnya berbeda dari aplikasi serupa lain:** Berbeda dari gim matematika umum seperti Prodigy Math, Menara Alkemis berfokus khusus pada miskonsepsi transisi SD ke SMP kelas VII (variabel bukan singkatan nama benda, penyatuan suku sejenis, tanda minus di depan kurung, pemodelan soal cerita, dan pengecekan pertanyaan akhir), berjalan sepenuhnya luring di Windows tanpa akun/jaringan/iklan, dan menyediakan *scaffolding* berupa petunjuk pancingan bertahap serta *Contoh Soal Kembar*.

## Untuk guru

- **Mata pelajaran dan jenjang:** Matematika — Kelas VII SMP/MTs.
- **Tujuan belajar:**
  1. Siswa dapat menunjukkan variabel, koefisien, dan konstanta pada satu bentuk aljabar.
  2. Siswa dapat menggabungkan suku sejenis, menguraikan tanda minus/kurung serta pemfaktoran sederhana, dan menghitung nilai bentuk aljabar untuk nilai variabel tertentu.
  3. Siswa dapat mengubah soal cerita menjadi bentuk/persamaan aljabar, mengurutkan langkah penyelesaian secara runtut, dan memeriksa pertanyaan akhir soal.
- **Cakupan materi dan sumber rujukan:** Total 40 tantangan (4 dunia × 10 butir = 7 latihan + 3 ronde Bos per dunia):
  - **Dunia 1 — Gerbang Simbol (Bos: Golem Simbol):** Variabel, koefisien, konstanta, dan suku sejenis (7 latihan + 3 ronde Bos).
  - **Dunia 2 — Bengkel Ramuan (Bos: Naga Ramuan):** Operasi aljabar dan substitusi nilai variabel (7 latihan + 3 ronde Bos).
  - **Dunia 3 — Labirin Tanda & Kurung (Bos: Penyihir Kurung):** Sifat distributif, tanda minus di depan tanda kurung seperti `-(3x - 5)`, pengurangan, dan pemfaktoran sederhana (7 latihan + 3 ronde Bos).
  - **Dunia 4 — Menara Soal Cerita (Bos: Raja Aljabar):** Pemodelan soal cerita ke persamaan aljabar dan pemeriksaan pertanyaan akhir (7 latihan + 3 ronde Bos).
  - **Sumber rujukan:** Dicky Susanto dkk. (2022), *Matematika untuk SMP/MTs Kelas VII*, Bab 4 "Bentuk Aljabar", Pusat Perbukuan Kemendikbudristek.
- **Cara menjalankan dan memakai (dari paket rilis):**
  1. Unduh berkas zip paket rilis dari halaman Releases pada tautan di atas dan ekstrak seluruh isinya ke satu folder di komputer Windows (Windows 10/11).
  2. Klik dua kali `MenaraAlkemis.exe` (tidak perlu memasang Visual Studio maupun .NET SDK).
  3. Pada layar **Peta Dunia**, klik **Petunjuk** untuk membaca panduan singkat, lalu pilih **Dunia 1: Gerbang Simbol** untuk mulai bermain.
  4. Pada soal isian, ketik jawaban di kotak lalu klik **Cek Jawaban** (atau tekan `Enter`). Pada soal urutan, seret kartu langkah ke posisi yang tepat (atau gunakan tombol `▲` / `▼`).
  5. Progres skor, bintang, dan dunia yang terbuka tersimpan otomatis di `%AppData%\MenaraAlkemis\progres.json`.

## Rancangan

Proyek memisahkan sepenuhnya logika domain (`src/Logika`, target `net8.0` tanpa ketergantungan UI) dari antarmuka Windows Forms (`src/Aplikasi`, target `net8.0-windows`):

- **Enkapsulasi (K1):** Seluruh data domain tidak memiliki field `public`, memakai `private set`/properti read-only, mengembalikan koleksi `IReadOnlyList<T>`, dan memvalidasi input melalui konstruktor maupun metode seperti `SesiBelajar.PilihDunia` dan `SesiBelajar.KirimJawaban`.
- **Komposisi, Pewarisan, & Polimorfisme (K2, K3):** `SesiBelajar` memiliki empat `Dunia`, dan tiap `Dunia` memiliki sepuluh `Tantangan` (7 latihan + 3 ronde Bos). `IsianAljabar` dan `UrutanLangkah` mewarisi kelas abstrak `Tantangan` (`: base(...)`) serta meng-override `PeriksaJawaban`, `BuatPetunjuk`, `RingkasanKunci`, dan `ToString`. `Tantangan.Evaluasi` menerapkan pola **Template Method** tanpa percabangan `if (x is ...)`.
- **Abstract Class, Interface, & Dependency Injection (K4):** Strategi penilaian memakai pola **Strategy** melalui `IPenilaiSkor` (`PenilaiSkorStandar` dan `PenilaiSkorKetat`) serta penyimpanan memakai `IPenyimpanan` (`PenyimpananJson` untuk aplikasi dan `PenyimpananMemori` untuk pengujian), disuntikkan melalui konstruktor `SesiBelajar`.
- **Exception & Life Cycle (K5):** Dua exception kustom (`KontenSoalException` dan `ProgresRusakException`), blok `try/catch/finally` bermakna pada `SesiBelajar.MuatProgres()` dan `PenyimpananJson`, konstruktor berantai `: this(...)` pada `Tantangan` dan `SesiBelajar`, serta `IDisposable` pada `PenjagaTransaksiProgres` (dipakai dengan `using` di `Logika`) dan `PengendaliAnimasi` (melepas `Timer` di `Aplikasi`).
- **Event (K6):** `SesiBelajar` menerbitkan event `ProgresBerubah` yang dilanggani oleh `FormUtama` saat dibuka dan dilepaskan saat form ditutup.

```mermaid
classDiagram
    class SesiBelajar {
        +IReadOnlyList~Dunia~ DaftarDunia
        +Dunia DuniaAktif
        +Tantangan TantanganAktif
        +int TotalSkor
        +event ProgresBerubah
        +PilihDunia(int)
        +KirimJawaban(JawabanTantangan) HasilPemeriksaan
        +LanjutTantangan() bool
    }
    class Dunia {
        +int Nomor
        +string Nama
        +string NamaBos
        +IReadOnlyList~Tantangan~ DaftarTantangan
        +IReadOnlyList~Tantangan~ DaftarTantanganBos
        +int JumlahLatihan
        +int JumlahSoalBos
    }
    class Tantangan {
        <<abstract>>
        +string Id
        +string Judul
        +bool ApakahBos
        +Evaluasi(JawabanTantangan, int) HasilPemeriksaan
        +PeriksaJawaban(JawabanTantangan)* HasilPemeriksaan
        +BuatPetunjuk(int)* string
        +RingkasanKunci() string
    }
    class IsianAljabar {
        +IReadOnlyList~string~ KunciJawaban
        +PeriksaJawaban(JawabanTantangan) HasilPemeriksaan
        +BuatPetunjuk(int) string
    }
    class UrutanLangkah {
        +IReadOnlyList~string~ LangkahBenar
        +PeriksaJawaban(JawabanTantangan) HasilPemeriksaan
        +BuatPetunjuk(int) string
    }
    class IPenyimpanan {
        <<interface>>
        +Muat(string) string?
        +Simpan(string, string)
    }
    class PenyimpananJson
    class PenyimpananMemori
    class IPenilaiSkor {
        <<interface>>
        +HitungPoin(Tantangan, int) int
        +HitungBintang(int, int) int
    }
    class PenilaiSkorStandar
    class PenilaiSkorKetat

    SesiBelajar *-- "4" Dunia : memiliki
    SesiBelajar --> IPenyimpanan : memakai (DI)
    SesiBelajar --> IPenilaiSkor : memakai (DI)
    Dunia *-- "10" Tantangan : memiliki
    Tantangan <|-- IsianAljabar
    Tantangan <|-- UrutanLangkah
    IPenyimpanan <|.. PenyimpananJson
    IPenyimpanan <|.. PenyimpananMemori
    IPenilaiSkor <|.. PenilaiSkorStandar
    IPenilaiSkor <|.. PenilaiSkorKetat
```

## Cara menjalankan (untuk pengembang)

```bash
dotnet run --project src/Aplikasi     # menjalankan aplikasi Windows Forms
dotnet test ProyekAkhir.sln           # menjalankan unit test proyek Logika
```

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi -c Release -r win-x64 --self-contained true -o terbit
```

Kompres folder `terbit` menjadi zip, lalu unggah ke GitHub Releases di repo ini (tab Releases > Draft a new release). Uji paket tersebut di komputer Windows lain sebelum pengumpulan akhir.

## Status persyaratan

| ID | Persyaratan | Status | Catatan |
|---|---|---|---|
| P1-P7 | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | sebagian | P1–P5 dan P7 sudah terimplementasi (4 dunia, 40 soal — 7 latihan + 3 ronde Bos per dunia, rilis self-contained, penyimpanan lokal, panduan). P6 (uji coba pada 3 pengguna sasaran) dilaksanakan sesuai jadwal kelompok. |
| K1-K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | selesai | Seluruhnya diterapkan dan diverifikasi pada proyek `Logika` (`src/Logika`) serta `PengendaliAnimasi`. |
| K6 | Event | selesai | `SesiBelajar.ProgresBerubah` diterbitkan dari `Logika` dan dilanggani oleh `FormUtama`. |
| K7 | Logika murni | selesai | `src/Logika/Logika.csproj` menargetkan `net8.0` murni tanpa referensi `System.Windows.Forms`, `System.Drawing`, maupun `Aplikasi`. |

## Yang belum selesai

- Pengujian lapangan pada minimal 3 pengguna sasaran dan pencatatan minimal 3 perbaikan hasil uji coba (P6) serta unggah berkas zip paket rilis ke tab GitHub Releases.
