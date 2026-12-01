# AI-LOG

Satu bagian per anggota. Catat setiap penggunaan AI, termasuk untuk memikirkan ide: prompt (ringkas), bagian yang dipakai, dan apa yang
diubah dari hasil AI. Tulis "tidak memakai AI" bila memang tidak. Log yang jujur tidak mengurangi nilai.

## Anggota 1 — Aston Justin Holiwono (akun GitHub: Aston456)

- **Konteks penggunaan:** Merancang struktur hierarki kelas tantangan (`Tantangan`, `IsianAljabar`, `UrutanLangkah`), strategi penilaian `IPenilaiSkor`, dan menyusun variasi 32 butir soal aljabar berdasarkan temuan wawancara dan Buku Siswa Matematika Kelas VII Bab 4.
- **Prompt ringkas:** "Buatkan rancangan kelas abstrak Tantangan dengan turunan IsianAljabar dan UrutanLangkah untuk materi aljabar kelas VII serta petunjuk scaffolding bertahap."
- **Bagian yang dipakai:** Kerangka kelas abstrak dengan pola Template Method (`Evaluasi`), normalisasi jawaban aljabar pada `IsianAljabar`, serta draf awal butir soal per dunia.
- **Apa yang diubah:** Menyesuaikan seluruh soal dengan miskonsepsi spesifik hasil wawancara kelompok (seperti tanda minus `-(3x - 5)`, pemisalan variabel pada soal cerita, dan pemeriksaan pertanyaan akhir), memverifikasi ulang seluruh perhitungan kunci jawaban, dan menambahkan validasi permutasi serta `KontenSoalException`.

## Anggota 2 — Grandira Haidee Alexandro Letik (akun GitHub: jerrygrandyjorell-tech)

- **Konteks penggunaan:** Merancang antarmuka Windows Forms (`FormUtama`, `PanelArenaSihir`, `PanelKartuUrutan`, `FormPetunjuk`, `PengendaliAnimasi`) yang responsif pada layar 1366x768 dengan ukuran huruf minimal 14 pt.
- **Prompt ringkas:** "Buatkan kontrol WinForms panel kartu drag-and-drop dan panel animasi serangan GDI+ dengan Timer yang menerapkan IDisposable."
- **Bagian yang dipakai:** Konsep dasar `DoubleBuffered` GDI+ untuk animasi proyektil sihir dan kerangka drag-and-drop panel kartu langkah.
- **Apa yang diubah:** Menambahkan tombol bantu geser ▲/▼ pada `PanelKartuUrutan` agar mudah dipakai di touchpad laptop, menyesuaikan warna tema tiap dunia melalui `TemaDunia`, menambahkan penyorotan kartu langkah pertama yang keliru, dan memastikan seluruh `Timer` dilepas pada `Dispose()`.

## Anggota 3 — I Made Saskara Bawa (akun GitHub: madesaskara162007)

- **Konteks penggunaan:** Merancang orkestrasi sesi (`SesiBelajar`, `Dunia`, `DataProgres`), mekanisme penyimpanan JSON lokal (`PenyimpananJson`), event `ProgresBerubah`, serta skenario unit test `Logika.Tests`.
- **Prompt ringkas:** "Buatkan kelas SesiBelajar C# dengan Dependency Injection IPenyimpanan, event ProgresBerubah, transaksi IDisposable, dan pemulihan ProgresRusakException."
- **Bagian yang dipakai:** Struktur serialisasi JSON ke `%AppData%`, pola transaksi event berbasis `IDisposable`, dan kerangka unit test xUnit.
- **Apa yang diubah:** Menyatukan kontrak penyimpanan ke `IPenyimpanan` dari kerangka resmi dosen, menambahkan validasi ketat `ParseProgresStrict` dengan `try/catch/finally` tanpa catch kosong, serta melengkapi unit test untuk seluruh 32 soal di `PabrikDunia`.
