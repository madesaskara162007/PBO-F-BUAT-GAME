namespace Aplikasi;

/// <summary>
/// Jendela petunjuk cara bermain Menara Alkemis dengan huruf minimal 14 pt yang ramah siswa.
/// </summary>
public sealed class FormPetunjuk : Form
{
    public FormPetunjuk()
    {
        AutoScaleMode = AutoScaleMode.None;
        Text = "Petunjuk Bermain — Menara Alkemis";
        ClientSize = UiSkala.Ukuran(820, 640);
        MinimumSize = UiSkala.Ukuran(740, 560);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(241, 245, 249);
        Font = new Font("Segoe UI", 14F);

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = UiSkala.Px(84),
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = UiSkala.Pad(26, 14, 26, 12)
        };

        var lblJudul = new Label
        {
            Text = "Panduan Petualangan Alkemis",
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = Color.White,
            UseMnemonic = false,
            Dock = DockStyle.Top,
            Height = UiSkala.Px(38)
        };

        var lblSub = new Label
        {
            Text = "Baca langkah singkat ini sebelum menaklukkan 4 dunia dan 3 ronde Bos",
            Font = new Font("Segoe UI", 14F),
            ForeColor = Color.FromArgb(148, 163, 184),
            UseMnemonic = false,
            Dock = DockStyle.Top,
            Height = UiSkala.Px(28)
        };
        header.Controls.Add(lblSub);
        header.Controls.Add(lblJudul);

        var daftarKartu = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = UiSkala.Pad(22, 16, 22, 12)
        };

        var panduan = new (string Judul, string Isi, Color Warna)[]
        {
            ("1. Pilih Dunia di Peta", "Ada 4 dunia materi Aljabar Kelas VII (masing-masing 7 latihan + 3 ronde Bos). Kalahkan ketiga ronde Bos untuk membuka dunia berikutnya.", Color.FromArgb(13, 148, 136)),
            ("2. Soal Isian Aljabar", "Ketik angka atau bentuk aljabar pada kotak kosong (misal: 5m, 3k+5, atau 6x^2). Kamu juga bisa klik tombol bantu simbol x, y, +, -, ^2.", Color.FromArgb(37, 99, 235)),
            ("3. Kartu Urutan Soal Cerita", "Seret kartu langkah ke urutan yang runtut dari atas ke bawah, atau gunakan tombol ▲ / ▼ di sebelah kanan kartu.", Color.FromArgb(124, 58, 237)),
            ("4. Petunjuk Bertahap & Contoh Kembar", "Jika keliru, baca petunjuk pancingan atau buka Contoh Soal Kembar. Setelah 3 kali salah pada soal yang sama, muncul petunjuk terakhir agar kamu tidak buntu.", Color.FromArgb(217, 119, 6)),
            ("5. Progres Tersimpan Otomatis", "Skor, bintang, dan dunia yang sudah terbuka otomatis tersimpan di komputer ini tanpa akun dan tanpa internet.", Color.FromArgb(21, 128, 61))
        };

        foreach (var item in panduan)
        {
            var kartu = new PanelKartuRounded
            {
                Width = UiSkala.Px(744),
                Height = UiSkala.Px(110),
                Radius = 12,
                WarnaLatar = Color.White,
                WarnaBorder = Color.FromArgb(203, 213, 225),
                TampilkanBayangan = false,
                Margin = UiSkala.Pad(0, 0, 0, 10),
                Padding = UiSkala.Pad(16, 10, 16, 10)
            };

            var lblJ = new Label
            {
                Text = item.Judul,
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                ForeColor = item.Warna,
                UseMnemonic = false,
                Dock = DockStyle.Top,
                Height = UiSkala.Px(28)
            };
            var lblI = new Label
            {
                Text = item.Isi,
                Font = new Font("Segoe UI", 14F),
                ForeColor = Color.FromArgb(30, 41, 59),
                UseMnemonic = false,
                Dock = DockStyle.Fill
            };

            kartu.Controls.Add(lblI);
            kartu.Controls.Add(lblJ);
            daftarKartu.Controls.Add(kartu);
        }

        var footer = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = UiSkala.Px(72),
            BackColor = Color.FromArgb(241, 245, 249),
            Padding = UiSkala.Pad(22, 10, 26, 12)
        };

        var btnTutup = new TombolGame
        {
            Text = "Siap Berpetualang!",
            Size = UiSkala.Ukuran(230, 48),
            Dock = DockStyle.Right,
            WarnaDasar = Color.FromArgb(13, 148, 136),
            WarnaHover = Color.FromArgb(20, 184, 166)
        };
        btnTutup.Click += (_, _) => Close();
        footer.Controls.Add(btnTutup);

        Controls.Add(daftarKartu);
        Controls.Add(footer);
        Controls.Add(header);
    }
}
