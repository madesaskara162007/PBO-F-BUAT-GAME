using Logika.Model;
using Logika.Sesi;

namespace Aplikasi;

/// <summary>
/// Form utama Windows Forms Menara Alkemis dengan dukungan skala DPI 100%-150% dan tata letak responsif.
/// </summary>
public sealed class FormUtama : Form
{
    private readonly SesiBelajar _sesi;
    private readonly PanelArenaSihir _arena;
    private readonly PengendaliAnimasi _pengendaliAnimasi;

    // Tiga layar utama
    private readonly PanelLatarMenara _layarPeta;
    private readonly Panel _layarBelajar;
    private readonly PanelLatarMenara _layarHasil;

    // Komponen Layar Peta
    private readonly BadgePil _pilSkorPeta;
    private readonly BadgePil _pilProgresPeta;
    private readonly Label _lblPeringatanProgres;
    private readonly TombolGame _btnSuaraPeta;
    private readonly TableLayoutPanel _gridDunia;

    // Komponen Layar Belajar
    private readonly Label _lblJudulDuniaBelajar;
    private readonly BadgePil _pilNomorTantangan;
    private readonly BadgePil _pilSkorBelajar;
    private readonly TombolGame _btnSuaraBelajar;
    private readonly PanelKartuRounded _kartuSoal;
    private readonly BadgePil _pilJenisTantangan;
    private readonly Label _lblJudulTantangan;
    private readonly Label _lblInstruksi;
    private readonly TombolGame _btnContohKembar;
    private readonly PanelKartuRounded _panelContohKembar;
    private readonly Label _lblContohKembar;

    private readonly PanelKartuRounded _panelIsian;
    private readonly Label _lblEkspresiSebelum;
    private readonly TextBox _txtJawabanIsian;
    private readonly Label _lblEkspresiSesudah;

    private readonly PanelKartuUrutan _panelUrutan;

    private readonly PanelKartuRounded _panelUmpanBalik;
    private readonly Label _lblJudulUmpanBalik;
    private readonly TextBox _txtIsiUmpanBalik;
    private readonly TombolGame _btnCekJawaban;
    private readonly TombolGame _btnLanjutTantangan;

    // Komponen Layar Hasil
    private readonly Panel _pitaHasil;
    private readonly Label _lblJudulHasil;
    private readonly Label _lblBintangHasil;
    private readonly BadgePil _pilSkorDuniaHasil;
    private readonly BadgePil _pilTotalSkorHasil;
    private readonly RichTextBox _txtRingkasanHasil;
    private readonly TombolGame _btnDuniaBerikutnya;

    private bool _suaraAktif = true;
    private bool _tantanganIniSudahBenar;

    public FormUtama(SesiBelajar sesi)
    {
        _sesi = sesi ?? throw new ArgumentNullException(nameof(sesi));

        AutoScaleMode = AutoScaleMode.None;
        KeyPreview = true;
        Text = "Menara Alkemis — Petualangan Aljabar Kelas VII";

        Size target = UiSkala.Ukuran(1280, 720);
        Rectangle area = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1280, 720);
        ClientSize = new Size(
            Math.Min(target.Width, Math.Max(640, area.Width - 20)),
            Math.Min(target.Height, Math.Max(480, area.Height - 40)));
        MinimumSize = UiSkala.Ukuran(1024, 640);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        BackColor = Color.FromArgb(15, 23, 42);
        Font = new Font("Segoe UI", 14F);

        _arena = new PanelArenaSihir
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty
        };
        _pengendaliAnimasi = new PengendaliAnimasi(_arena);

        _layarPeta = new PanelLatarMenara { Dock = DockStyle.Fill };
        (_pilSkorPeta, _pilProgresPeta, _lblPeringatanProgres, _btnSuaraPeta, _gridDunia) = BangunLayarPeta(_layarPeta);

        _layarBelajar = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(15, 23, 42), Visible = false };
        (
            _lblJudulDuniaBelajar,
            _pilNomorTantangan,
            _pilSkorBelajar,
            _btnSuaraBelajar,
            _kartuSoal,
            _pilJenisTantangan,
            _lblJudulTantangan,
            _lblInstruksi,
            _btnContohKembar,
            _panelContohKembar,
            _lblContohKembar,
            _panelIsian,
            _lblEkspresiSebelum,
            _txtJawabanIsian,
            _lblEkspresiSesudah,
            _panelUrutan,
            _panelUmpanBalik,
            _lblJudulUmpanBalik,
            _txtIsiUmpanBalik,
            _btnCekJawaban,
            _btnLanjutTantangan
        ) = BangunLayarBelajar(_layarBelajar);

        _layarHasil = new PanelLatarMenara { Dock = DockStyle.Fill, Visible = false };
        (_pitaHasil, _lblJudulHasil, _lblBintangHasil, _pilSkorDuniaHasil, _pilTotalSkorHasil, _txtRingkasanHasil, _btnDuniaBerikutnya) =
            BangunLayarHasil(_layarHasil);

        Controls.Add(_layarPeta);
        Controls.Add(_layarBelajar);
        Controls.Add(_layarHasil);

        _sesi.ProgresBerubah += PadaProgresBerubah;
        TampilkanLayarPeta();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (_layarBelajar.Visible && e.KeyCode == Keys.Enter)
        {
            if (_tantanganIniSudahBenar)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                LanjutSetelahBenar();
                return;
            }

            if (_sesi.TantanganAktif is UrutanLangkah)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                KirimJawabanSaatIni();
                return;
            }
        }

        base.OnKeyDown(e);
    }

    private (BadgePil pilSkor, BadgePil pilProgres, Label lblPeringatan, TombolGame btnSuara, TableLayoutPanel gridDunia)
        BangunLayarPeta(PanelLatarMenara induk)
    {
        var tataUtama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 5
        };
        tataUtama.RowStyles.Add(new RowStyle(SizeType.Absolute, UiSkala.Px(90)));
        tataUtama.RowStyles.Add(new RowStyle(SizeType.Absolute, UiSkala.Px(4)));
        tataUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tataUtama.RowStyles.Add(new RowStyle(SizeType.Absolute, UiSkala.Px(44)));
        tataUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Header HUD 2 kolom
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(11, 17, 32),
            ColumnCount = 2,
            RowCount = 1,
            Padding = UiSkala.Pad(24, 10, 24, 10),
            Margin = Padding.Empty
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var flowJudul = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent,
            Margin = Padding.Empty
        };

        var lblJudul = BuatLabel("⚗  MENARA ALKEMIS", 21F, FontStyle.Bold, Color.White);
        lblJudul.Margin = Padding.Empty;

        var lblSub = BuatLabel("Matematika Kelas VII — Bentuk Aljabar & Soal Cerita", 14F, FontStyle.Regular, Color.FromArgb(148, 163, 184));
        lblSub.Margin = Padding.Empty;

        flowJudul.Controls.AddRange([lblJudul, lblSub]);

        var flowKanan = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            Anchor = AnchorStyles.Right,
            BackColor = Color.Transparent,
            Margin = UiSkala.Pad(0, 12, 0, 0)
        };

        var pilSkor = new BadgePil
        {
            Teks = "★ Skor: 0",
            WarnaLatar = Color.FromArgb(120, 53, 15),
            WarnaTeks = Color.FromArgb(253, 224, 71),
            Margin = UiSkala.Pad(0, 2, 10, 0)
        };

        var pilProgres = new BadgePil
        {
            Teks = "0 / 40 Soal",
            WarnaLatar = Color.FromArgb(6, 78, 59),
            WarnaTeks = Color.FromArgb(167, 243, 208),
            Margin = UiSkala.Pad(0, 2, 14, 0)
        };

        var btnPetunjuk = new TombolGame
        {
            Text = "Petunjuk",
            Size = UiSkala.Ukuran(126, 42),
            WarnaDasar = Color.FromArgb(37, 99, 235),
            WarnaHover = Color.FromArgb(59, 130, 246),
            Margin = UiSkala.Pad(0, 0, 10, 0)
        };
        btnPetunjuk.Click += (_, _) =>
        {
            using var dialog = new FormPetunjuk();
            dialog.ShowDialog(this);
        };

        var btnSuara = new TombolGame
        {
            Text = "Suara: ON",
            Size = UiSkala.Ukuran(134, 42),
            WarnaDasar = Color.FromArgb(51, 65, 85),
            WarnaHover = Color.FromArgb(71, 85, 105),
            Margin = UiSkala.Pad(0, 0, 10, 0)
        };
        btnSuara.Click += (_, _) => ToggleSuara();

        var btnReset = new TombolGame
        {
            Text = "Reset",
            Size = UiSkala.Ukuran(104, 42),
            WarnaDasar = Color.FromArgb(185, 28, 28),
            WarnaHover = Color.FromArgb(220, 38, 38),
            Margin = Padding.Empty
        };
        btnReset.Click += (_, _) =>
        {
            var konfirmasi = MessageBox.Show(
                this,
                "Semua skor, bintang, dan dunia yang sudah terbuka akan dikembalikan ke awal. Lanjutkan?",
                "Konfirmasi Reset Progres",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (konfirmasi == DialogResult.Yes)
                _sesi.ResetSemuaProgres();
        };

        flowKanan.Controls.AddRange([pilSkor, pilProgres, btnPetunjuk, btnSuara, btnReset]);
        header.Controls.Add(flowJudul, 0, 0);
        header.Controls.Add(flowKanan, 1, 0);

        var garisAksen = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(13, 148, 136),
            Margin = Padding.Empty
        };

        var lblPeringatan = new Label
        {
            Visible = false,
            Dock = DockStyle.Top,
            Height = UiSkala.Px(42),
            BackColor = Color.FromArgb(254, 243, 199),
            ForeColor = Color.FromArgb(146, 64, 14),
            Font = new Font("Segoe UI", 14F),
            UseMnemonic = false,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = UiSkala.Pad(26, 0, 26, 0),
            Margin = Padding.Empty
        };

        var lblSambutan = new Label
        {
            Text = "Pilih dunia yang terbuka, jawab tantangan aljabar dengan tepat, dan kalahkan 3 ronde Bos Penjaga di setiap dunia!",
            Font = new Font("Segoe UI", 14F),
            ForeColor = Color.FromArgb(226, 232, 240),
            BackColor = Color.Transparent,
            UseMnemonic = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            Padding = UiSkala.Pad(28, 0, 28, 2)
        };

        var gridDunia = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 2,
            RowCount = 2,
            Padding = UiSkala.Pad(20, 8, 20, 20),
            Margin = Padding.Empty
        };
        gridDunia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        gridDunia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        gridDunia.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        gridDunia.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        tataUtama.Controls.Add(header, 0, 0);
        tataUtama.Controls.Add(garisAksen, 0, 1);
        tataUtama.Controls.Add(lblPeringatan, 0, 2);
        tataUtama.Controls.Add(lblSambutan, 0, 3);
        tataUtama.Controls.Add(gridDunia, 0, 4);

        induk.Controls.Add(tataUtama);
        return (pilSkor, pilProgres, lblPeringatan, btnSuara, gridDunia);
    }

    private (
        Label lblJudulDunia,
        BadgePil pilNomorTantangan,
        BadgePil pilSkor,
        TombolGame btnSuara,
        PanelKartuRounded kartuSoal,
        BadgePil pilJenis,
        Label lblJudulTantangan,
        Label lblInstruksi,
        TombolGame btnContoh,
        PanelKartuRounded panelContoh,
        Label lblContoh,
        PanelKartuRounded panelIsian,
        Label lblSebelum,
        TextBox txtIsian,
        Label lblSesudah,
        PanelKartuUrutan panelUrutan,
        PanelKartuRounded panelUmpan,
        Label lblJudulUmpan,
        TextBox txtIsiUmpan,
        TombolGame btnCek,
        TombolGame btnLanjut
    ) BangunLayarBelajar(Panel induk)
    {
        var tataUtama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(15, 23, 42),
            ColumnCount = 1,
            RowCount = 2
        };
        tataUtama.RowStyles.Add(new RowStyle(SizeType.Absolute, UiSkala.Px(66)));
        tataUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var topBar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(11, 17, 32),
            ColumnCount = 2,
            RowCount = 1,
            Padding = UiSkala.Pad(20, 10, 20, 10),
            Margin = Padding.Empty
        };
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var flowKiri = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = Color.Transparent
        };

        var btnKembali = new TombolGame
        {
            Text = "← Peta Dunia",
            Size = UiSkala.Ukuran(160, 42),
            WarnaDasar = Color.FromArgb(51, 65, 85),
            WarnaHover = Color.FromArgb(71, 85, 105),
            Margin = UiSkala.Pad(0, 1, 16, 0)
        };
        btnKembali.Click += (_, _) =>
        {
            _pengendaliAnimasi.Hentikan();
            TampilkanLayarPeta();
        };

        var lblJudulDunia = BuatLabel("Dunia", 16F, FontStyle.Bold, Color.White);
        lblJudulDunia.Margin = UiSkala.Pad(0, 7, 0, 0);

        flowKiri.Controls.AddRange([btnKembali, lblJudulDunia]);

        var flowKanan = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            Anchor = AnchorStyles.Right,
            BackColor = Color.Transparent
        };

        var pilNomor = new BadgePil
        {
            Teks = "Tantangan 1 / 7",
            WarnaLatar = Color.FromArgb(6, 78, 59),
            WarnaTeks = Color.FromArgb(167, 243, 208),
            Margin = UiSkala.Pad(0, 2, 10, 0)
        };

        var pilSkor = new BadgePil
        {
            Teks = "★ Skor: 0",
            WarnaLatar = Color.FromArgb(120, 53, 15),
            WarnaTeks = Color.FromArgb(253, 224, 71),
            Margin = UiSkala.Pad(0, 2, 10, 0)
        };

        var btnSuara = new TombolGame
        {
            Text = "Suara: ON",
            Size = UiSkala.Ukuran(134, 42),
            WarnaDasar = Color.FromArgb(51, 65, 85),
            WarnaHover = Color.FromArgb(71, 85, 105),
            Margin = Padding.Empty
        };
        btnSuara.Click += (_, _) => ToggleSuara();

        flowKanan.Controls.AddRange([pilNomor, pilSkor, btnSuara]);
        topBar.Controls.Add(flowKiri, 0, 0);
        topBar.Controls.Add(flowKanan, 1, 0);

        var isiUtama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(15, 23, 42),
            ColumnCount = 1,
            RowCount = 3,
            Padding = UiSkala.Pad(22, 10, 22, 16)
        };
        isiUtama.RowStyles.Add(new RowStyle(SizeType.Absolute, UiSkala.Px(150)));
        isiUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        isiUtama.RowStyles.Add(new RowStyle(SizeType.Absolute, UiSkala.Px(112)));

        var kartuSoal = new PanelKartuRounded
        {
            Dock = DockStyle.Fill,
            Radius = 18,
            WarnaLatar = Color.White,
            WarnaBorder = Color.FromArgb(203, 213, 225),
            Padding = UiSkala.Pad(22, 14, 22, 14),
            Margin = UiSkala.Pad(0, 10, 0, 10)
        };

        var tataSoal = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 4
        };
        tataSoal.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tataSoal.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tataSoal.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tataSoal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var barisJudul = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            BackColor = Color.Transparent,
            ColumnCount = 2,
            RowCount = 1,
            Margin = UiSkala.Pad(0, 0, 0, 6)
        };
        barisJudul.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        barisJudul.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var flowJudulSoal = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = Color.Transparent
        };

        var pilJenis = new BadgePil
        {
            Teks = "ISIAN ALJABAR",
            WarnaLatar = Color.FromArgb(224, 242, 254),
            WarnaTeks = Color.FromArgb(3, 105, 161),
            Margin = UiSkala.Pad(0, 0, 12, 0)
        };

        var lblJudulTantangan = BuatLabel("Judul Tantangan", 16.5F, FontStyle.Bold, Color.FromArgb(15, 23, 42));
        lblJudulTantangan.Margin = UiSkala.Pad(0, 4, 0, 0);
        flowJudulSoal.Controls.AddRange([pilJenis, lblJudulTantangan]);

        var btnContoh = new TombolGame
        {
            Text = "💡 Contoh Soal Kembar",
            Size = UiSkala.Ukuran(240, 42),
            WarnaDasar = Color.FromArgb(3, 105, 161),
            WarnaHover = Color.FromArgb(2, 132, 199),
            Margin = Padding.Empty
        };

        barisJudul.Controls.Add(flowJudulSoal, 0, 0);
        barisJudul.Controls.Add(btnContoh, 1, 0);

        var lblInstruksi = new Label
        {
            Font = new Font("Segoe UI", 14.5F),
            ForeColor = Color.FromArgb(30, 41, 59),
            UseMnemonic = false,
            AutoSize = true,
            Dock = DockStyle.Top,
            Margin = UiSkala.Pad(0, 2, 0, 8)
        };

        var panelContoh = new PanelKartuRounded
        {
            Visible = false,
            Dock = DockStyle.Top,
            AutoSize = true,
            Radius = 12,
            TampilkanBayangan = false,
            WarnaLatar = Color.FromArgb(239, 246, 255),
            WarnaBorder = Color.FromArgb(147, 197, 253),
            Padding = UiSkala.Pad(14, 10, 14, 10),
            Margin = UiSkala.Pad(0, 0, 0, 8)
        };

        var lblContoh = new Label
        {
            AutoSize = true,
            Dock = DockStyle.Top,
            Font = new Font("Segoe UI", 14F, FontStyle.Italic),
            ForeColor = Color.FromArgb(30, 64, 175),
            UseMnemonic = false
        };
        panelContoh.Controls.Add(lblContoh);

        btnContoh.Click += (_, _) => panelContoh.Visible = !panelContoh.Visible;

        var wadahInteraksi = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Margin = UiSkala.Pad(0, 2, 0, 0)
        };

        var panelIsian = new PanelKartuRounded
        {
            Dock = DockStyle.Fill,
            Radius = 14,
            TampilkanBayangan = false,
            WarnaLatar = Color.FromArgb(248, 250, 252),
            WarnaBorder = Color.FromArgb(203, 213, 225),
            Padding = UiSkala.Pad(22, 16, 22, 14)
        };

        var tataIsian = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 2
        };
        tataIsian.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
        tataIsian.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));

        var flowEkspresi = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = Color.Transparent,
            Padding = UiSkala.Pad(0, 12, 0, 0)
        };

        var lblSebelum = BuatLabel("", 19F, FontStyle.Bold, Color.FromArgb(15, 23, 42));
        lblSebelum.Margin = UiSkala.Pad(0, 6, 10, 0);

        var txtIsian = new TextBox
        {
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            Width = UiSkala.Px(240),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(15, 23, 42),
            BorderStyle = BorderStyle.FixedSingle
        };
        txtIsian.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter && !_tantanganIniSudahBenar)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                KirimJawabanSaatIni();
            }
        };

        var lblSesudah = BuatLabel("", 19F, FontStyle.Bold, Color.FromArgb(15, 23, 42));
        lblSesudah.Margin = UiSkala.Pad(10, 6, 0, 0);

        flowEkspresi.Controls.AddRange([lblSebelum, txtIsian, lblSesudah]);

        var flowBantuSimbol = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = Color.Transparent,
            Padding = UiSkala.Pad(0, 4, 0, 0)
        };

        var lblTipKetik = BuatLabel("Simbol cepat:", 14F, FontStyle.Bold, Color.FromArgb(71, 85, 105));
        lblTipKetik.Margin = UiSkala.Pad(0, 7, 10, 0);
        flowBantuSimbol.Controls.Add(lblTipKetik);

        string[] simbolCepat = ["x", "y", "a", "k", "p", "m", "+", "-", "^2"];
        foreach (string sim in simbolCepat)
        {
            string s = sim;
            var btnSim = new TombolGame
            {
                Text = s,
                Size = UiSkala.Ukuran(s.Length > 1 ? 58 : 44, 38),
                Radius = 8,
                WarnaDasar = Color.FromArgb(226, 232, 240),
                WarnaHover = Color.FromArgb(203, 213, 225),
                WarnaTeks = Color.FromArgb(15, 23, 42),
                Margin = UiSkala.Pad(0, 0, 6, 4)
            };
            btnSim.Click += (_, _) => SisipkanTeksKeKotak(s);
            flowBantuSimbol.Controls.Add(btnSim);
        }

        var btnHapusInput = new TombolGame
        {
            Text = "Hapus",
            Size = UiSkala.Ukuran(88, 38),
            Radius = 8,
            WarnaDasar = Color.FromArgb(254, 226, 226),
            WarnaHover = Color.FromArgb(254, 202, 202),
            WarnaTeks = Color.FromArgb(185, 28, 28),
            Margin = UiSkala.Pad(6, 0, 0, 4)
        };
        btnHapusInput.Click += (_, _) =>
        {
            txtIsian.Clear();
            txtIsian.Focus();
        };
        flowBantuSimbol.Controls.Add(btnHapusInput);

        tataIsian.Controls.Add(flowEkspresi, 0, 0);
        tataIsian.Controls.Add(flowBantuSimbol, 0, 1);
        panelIsian.Controls.Add(tataIsian);

        var panelUrutan = new PanelKartuUrutan
        {
            Dock = DockStyle.Fill,
            Visible = false
        };

        wadahInteraksi.Controls.Add(panelIsian);
        wadahInteraksi.Controls.Add(panelUrutan);

        tataSoal.Controls.Add(barisJudul, 0, 0);
        tataSoal.Controls.Add(lblInstruksi, 0, 1);
        tataSoal.Controls.Add(panelContoh, 0, 2);
        tataSoal.Controls.Add(wadahInteraksi, 0, 3);
        kartuSoal.Controls.Add(tataSoal);

        kartuSoal.SizeChanged += (_, _) =>
        {
            int lebarMaks = Math.Max(UiSkala.Px(400), kartuSoal.ClientSize.Width - UiSkala.Px(52));
            lblInstruksi.MaximumSize = new Size(lebarMaks, 0);
            lblContoh.MaximumSize = new Size(Math.Max(UiSkala.Px(360), lebarMaks - UiSkala.Px(28)), 0);
        };

        var barisBawah = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty
        };
        barisBawah.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        barisBawah.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, UiSkala.Px(290)));

        var panelUmpan = new PanelKartuRounded
        {
            Dock = DockStyle.Fill,
            Radius = 14,
            WarnaLatar = Color.FromArgb(248, 250, 252),
            WarnaBorder = Color.FromArgb(203, 213, 225),
            Padding = UiSkala.Pad(16, 10, 16, 10),
            Margin = UiSkala.Pad(0, 0, 12, 0)
        };

        var lblJudulUmpan = new Label
        {
            AutoSize = true,
            Dock = DockStyle.Top,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            UseMnemonic = false
        };

        var txtIsiUmpan = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            ScrollBars = ScrollBars.Vertical,
            TabStop = false,
            Font = new Font("Segoe UI", 14F),
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(51, 65, 85),
            Dock = DockStyle.Fill
        };
        panelUmpan.Controls.Add(txtIsiUmpan);
        panelUmpan.Controls.Add(lblJudulUmpan);

        var wadahTombolAksi = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Margin = Padding.Empty
        };

        var btnCek = new TombolGame
        {
            Text = "⚡ Kirim Mantra",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            Radius = 14,
            WarnaDasar = Color.FromArgb(13, 148, 136),
            WarnaHover = Color.FromArgb(20, 184, 166)
        };
        btnCek.Click += (_, _) => KirimJawabanSaatIni();

        var btnLanjut = new TombolGame
        {
            Text = "Tantangan Berikutnya →",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            Radius = 14,
            WarnaDasar = Color.FromArgb(37, 99, 235),
            WarnaHover = Color.FromArgb(59, 130, 246),
            Visible = false
        };
        btnLanjut.Click += (_, _) => LanjutSetelahBenar();

        wadahTombolAksi.Controls.Add(btnCek);
        wadahTombolAksi.Controls.Add(btnLanjut);

        barisBawah.Controls.Add(panelUmpan, 0, 0);
        barisBawah.Controls.Add(wadahTombolAksi, 1, 0);

        isiUtama.Controls.Add(_arena, 0, 0);
        isiUtama.Controls.Add(kartuSoal, 0, 1);
        isiUtama.Controls.Add(barisBawah, 0, 2);

        tataUtama.Controls.Add(topBar, 0, 0);
        tataUtama.Controls.Add(isiUtama, 0, 1);
        induk.Controls.Add(tataUtama);

        return (
            lblJudulDunia,
            pilNomor,
            pilSkor,
            btnSuara,
            kartuSoal,
            pilJenis,
            lblJudulTantangan,
            lblInstruksi,
            btnContoh,
            panelContoh,
            lblContoh,
            panelIsian,
            lblSebelum,
            txtIsian,
            lblSesudah,
            panelUrutan,
            panelUmpan,
            lblJudulUmpan,
            txtIsiUmpan,
            btnCek,
            btnLanjut
        );
    }

    private (
        Panel pitaHasil,
        Label lblJudul,
        Label lblBintang,
        BadgePil pilSkorDunia,
        BadgePil pilTotalSkor,
        RichTextBox txtRingkasan,
        TombolGame btnLanjutDunia
    ) BangunLayarHasil(PanelLatarMenara induk)
    {
        var pembungkus = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 3,
            RowCount = 3
        };
        pembungkus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 7F));
        pembungkus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 86F));
        pembungkus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 7F));
        pembungkus.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
        pembungkus.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));
        pembungkus.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));

        var kartu = new PanelKartuRounded
        {
            Dock = DockStyle.Fill,
            Radius = 20,
            WarnaLatar = Color.White,
            WarnaBorder = Color.FromArgb(203, 213, 225),
            Padding = Padding.Empty
        };

        var tataKartu = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 4
        };
        tataKartu.RowStyles.Add(new RowStyle(SizeType.Absolute, UiSkala.Px(84)));
        tataKartu.RowStyles.Add(new RowStyle(SizeType.Absolute, UiSkala.Px(74)));
        tataKartu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tataKartu.RowStyles.Add(new RowStyle(SizeType.Absolute, UiSkala.Px(78)));

        var pitaHasil = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(13, 148, 136),
            Padding = UiSkala.Pad(28, 16, 28, 14),
            Margin = UiSkala.Pad(2, 2, 2, 0)
        };

        var lblJudul = BuatLabel("Bos Berhasil Dikalahkan!", 22F, FontStyle.Bold, Color.White);
        lblJudul.Dock = DockStyle.Fill;
        lblJudul.TextAlign = ContentAlignment.MiddleLeft;
        pitaHasil.Controls.Add(lblJudul);

        var barisStat = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = UiSkala.Pad(28, 14, 28, 8),
            BackColor = Color.Transparent
        };

        var lblBintang = BuatLabel("★★★", 24F, FontStyle.Bold, Color.FromArgb(234, 179, 8));
        lblBintang.Margin = UiSkala.Pad(0, 0, 20, 0);

        var pilSkorDunia = new BadgePil
        {
            Teks = "Skor Dunia: 0",
            WarnaLatar = Color.FromArgb(224, 242, 254),
            WarnaTeks = Color.FromArgb(3, 105, 161),
            Margin = UiSkala.Pad(0, 4, 12, 0)
        };

        var pilTotalSkor = new BadgePil
        {
            Teks = "Total Skor: 0",
            WarnaLatar = Color.FromArgb(220, 252, 231),
            WarnaTeks = Color.FromArgb(21, 128, 61),
            Margin = UiSkala.Pad(0, 4, 0, 0)
        };
        barisStat.Controls.AddRange([lblBintang, pilSkorDunia, pilTotalSkor]);

        var wadahRingkasan = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = UiSkala.Pad(28, 4, 28, 8),
            BackColor = Color.Transparent
        };

        var txtRingkasan = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            Font = new Font("Segoe UI", 14F),
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(15, 23, 42),
            BorderStyle = BorderStyle.FixedSingle
        };
        wadahRingkasan.Controls.Add(txtRingkasan);

        var barisTombol = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = UiSkala.Pad(28, 8, 28, 16),
            BackColor = Color.Transparent
        };
        barisTombol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        barisTombol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));

        var flowTombolKiri = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        var btnPeta = new TombolGame
        {
            Text = "← Kembali ke Peta",
            Size = UiSkala.Ukuran(216, 48),
            WarnaDasar = Color.FromArgb(51, 65, 85),
            WarnaHover = Color.FromArgb(71, 85, 105),
            Margin = UiSkala.Pad(0, 0, 12, 0)
        };
        btnPeta.Click += (_, _) => TampilkanLayarPeta();

        var btnUlangi = new TombolGame
        {
            Text = "Ulangi Dunia Ini",
            Size = UiSkala.Ukuran(204, 48),
            WarnaDasar = Color.FromArgb(217, 119, 6),
            WarnaHover = Color.FromArgb(245, 158, 11),
            Margin = Padding.Empty
        };
        btnUlangi.Click += (_, _) =>
        {
            _sesi.UlangiDuniaAktif();
            TampilkanLayarBelajar();
        };
        flowTombolKiri.Controls.AddRange([btnPeta, btnUlangi]);

        var btnLanjutDunia = new TombolGame
        {
            Text = "Lanjut ke Dunia Berikutnya →",
            Size = UiSkala.Ukuran(320, 48),
            Anchor = AnchorStyles.Right,
            WarnaDasar = Color.FromArgb(13, 148, 136),
            WarnaHover = Color.FromArgb(20, 184, 166)
        };
        btnLanjutDunia.Click += (_, _) =>
        {
            int berikut = _sesi.IndeksDuniaAktif + 1;
            if (berikut < _sesi.DaftarDunia.Count && _sesi.ApakahDuniaTerbuka(berikut))
            {
                _sesi.PilihDunia(berikut);
                TampilkanLayarBelajar();
            }
        };

        barisTombol.Controls.Add(flowTombolKiri, 0, 0);
        barisTombol.Controls.Add(btnLanjutDunia, 1, 0);

        tataKartu.Controls.Add(pitaHasil, 0, 0);
        tataKartu.Controls.Add(barisStat, 0, 1);
        tataKartu.Controls.Add(wadahRingkasan, 0, 2);
        tataKartu.Controls.Add(barisTombol, 0, 3);
        kartu.Controls.Add(tataKartu);

        pembungkus.Controls.Add(kartu, 1, 1);
        induk.Controls.Add(pembungkus);

        return (pitaHasil, lblJudul, lblBintang, pilSkorDunia, pilTotalSkor, txtRingkasan, btnLanjutDunia);
    }

    private static Label BuatLabel(string teks, float ukuranPt, FontStyle gaya, Color warna)
    {
        return new Label
        {
            Text = teks,
            Font = new Font("Segoe UI", ukuranPt, gaya),
            ForeColor = warna,
            UseMnemonic = false,
            AutoSize = true,
            BackColor = Color.Transparent
        };
    }

    private void SisipkanTeksKeKotak(string teks)
    {
        if (!_txtJawabanIsian.Enabled)
            return;

        int pos = _txtJawabanIsian.SelectionStart;
        string lama = _txtJawabanIsian.Text;
        _txtJawabanIsian.Text = lama.Insert(pos, teks);
        _txtJawabanIsian.SelectionStart = pos + teks.Length;
        _txtJawabanIsian.Focus();
    }

    private void TampilkanLayarPeta()
    {
        _layarBelajar.Visible = false;
        _layarHasil.Visible = false;
        _layarPeta.Visible = true;
        PerbaruiLayarPeta();
    }

    private void PerbaruiLayarPeta()
    {
        _pilSkorPeta.Teks = $"★ Skor: {_sesi.TotalSkor}";
        _pilProgresPeta.Teks = $"{_sesi.TotalTantanganSelesai} / {_sesi.TotalSemuaTantangan} Soal";

        if (!string.IsNullOrWhiteSpace(_sesi.PeringatanPemulihanProgres))
        {
            _lblPeringatanProgres.Text = _sesi.PeringatanPemulihanProgres;
            _lblPeringatanProgres.Visible = true;
        }
        else
        {
            _lblPeringatanProgres.Visible = false;
        }

        _gridDunia.SuspendLayout();
        _gridDunia.Controls.Clear();

        for (int i = 0; i < _sesi.DaftarDunia.Count; i++)
        {
            int indeks = i;
            Dunia dunia = _sesi.DaftarDunia[i];
            TemaDunia tema = TemaDunia.UntukDunia(dunia.Nomor);

            var kartu = new KartuDuniaControl(
                dunia,
                tema,
                terbuka: _sesi.ApakahDuniaTerbuka(i),
                bosKalah: _sesi.ApakahBosTerkalahkan(i),
                selesai: _sesi.JumlahTantanganSelesai(i),
                bintang: _sesi.BintangDunia(i),
                skorDunia: _sesi.SkorDunia(i))
            {
                Dock = DockStyle.Fill,
                Margin = UiSkala.Pad(10)
            };

            kartu.DuniaDipilih += (_, _) =>
            {
                _sesi.PilihDunia(indeks);
                TampilkanLayarBelajar();
            };

            _gridDunia.Controls.Add(kartu, i % 2, i / 2);
        }

        _gridDunia.ResumeLayout();
    }

    private void TampilkanLayarBelajar()
    {
        _layarPeta.Visible = false;
        _layarHasil.Visible = false;
        _layarBelajar.Visible = true;
        MuatTantanganAktifKeLayar();
    }

    private void MuatTantanganAktifKeLayar()
    {
        _tantanganIniSudahBenar = false;
        _pengendaliAnimasi.Hentikan();

        Dunia dunia = _sesi.DuniaAktif;
        Tantangan tantangan = _sesi.TantanganAktif;
        TemaDunia tema = TemaDunia.UntukDunia(dunia.Nomor);
        bool apakahBos = tantangan.ApakahBos;

        _lblJudulDuniaBelajar.Text = $"{tema.SimbolIkon}  Dunia {dunia.Nomor}: {dunia.Nama}";

        if (apakahBos)
        {
            int ronde = _sesi.IndeksTantanganAktif - dunia.JumlahLatihan + 1;
            _pilNomorTantangan.Teks = $"BOS Ronde {ronde} / {dunia.JumlahSoalBos}";
            _pilNomorTantangan.WarnaLatar = Color.FromArgb(153, 27, 27);
            _pilNomorTantangan.WarnaTeks = Color.FromArgb(253, 224, 71);
            _arena.AturStatus(
                dunia.Nomor,
                tema,
                dunia.NamaBos,
                apakahBos: true,
                tantanganSelesai: _sesi.IndeksTantanganAktif - dunia.JumlahLatihan,
                totalTantangan: dunia.JumlahSoalBos);
        }
        else
        {
            _pilNomorTantangan.Teks = $"Tantangan {_sesi.IndeksTantanganAktif + 1} / {dunia.JumlahLatihan}";
            _pilNomorTantangan.WarnaLatar = tema.WarnaGelap;
            _pilNomorTantangan.WarnaTeks = Color.White;
            _arena.AturStatus(
                dunia.Nomor,
                tema,
                $"Penjaga {dunia.Nama}",
                apakahBos: false,
                tantanganSelesai: _sesi.IndeksTantanganAktif,
                totalTantangan: dunia.JumlahLatihan);
        }

        _pilSkorBelajar.Teks = $"★ Skor: {_sesi.TotalSkor}";

        bool isIsian = tantangan is IsianAljabar;
        _pilJenisTantangan.Teks = isIsian ? "✨ ISIAN ALJABAR" : "🧩 SUSUN LANGKAH";
        _pilJenisTantangan.WarnaLatar = isIsian ? Color.FromArgb(224, 242, 254) : Color.FromArgb(237, 233, 254);
        _pilJenisTantangan.WarnaTeks = isIsian ? Color.FromArgb(3, 105, 161) : Color.FromArgb(109, 40, 217);

        _lblJudulTantangan.Text = tantangan.Judul;
        _lblInstruksi.Text = tantangan.Instruksi;
        _lblContohKembar.Text = tantangan.ContohKembar;
        _panelContohKembar.Visible = false;

        int lebarMaks = Math.Max(UiSkala.Px(400), _kartuSoal.ClientSize.Width - UiSkala.Px(52));
        _lblInstruksi.MaximumSize = new Size(lebarMaks, 0);
        _lblContohKembar.MaximumSize = new Size(Math.Max(UiSkala.Px(360), lebarMaks - UiSkala.Px(28)), 0);

        Color warnaNetral = Color.FromArgb(248, 250, 252);
        _panelUmpanBalik.WarnaLatar = warnaNetral;
        _panelUmpanBalik.WarnaBorder = Color.FromArgb(203, 213, 225);
        _panelUmpanBalik.Invalidate();
        _txtIsiUmpanBalik.BackColor = warnaNetral;
        _lblJudulUmpanBalik.ForeColor = Color.FromArgb(30, 41, 59);
        _lblJudulUmpanBalik.Text = _sesi.IndeksTantanganAktif == dunia.JumlahLatihan
            ? $"Bos {dunia.NamaBos} muncul! Kalahkan dengan {dunia.JumlahSoalBos} mantra benar."
            : "Siap Menguji Mantramu";
        _txtIsiUmpanBalik.Text = isIsian
            ? "Isi kotak kosong dengan angka atau bentuk aljabar yang tepat, lalu klik 'Kirim Mantra' atau tekan Enter."
            : "Seret kartu langkah ke urutan yang runtut dari atas ke bawah (atau tekan ▲ / ▼), lalu klik 'Kirim Mantra'.";

        _btnCekJawaban.WarnaDasar = tema.WarnaUtama;
        _btnCekJawaban.WarnaHover = tema.WarnaTombolHover;
        _btnCekJawaban.Visible = true;
        _btnCekJawaban.Enabled = true;
        _btnLanjutTantangan.Visible = false;

        if (tantangan is IsianAljabar isian)
        {
            _panelIsian.Visible = true;
            _panelUrutan.Visible = false;
            _lblEkspresiSebelum.Text = isian.EkspresiSebelumKotak;
            _lblEkspresiSesudah.Text = isian.EkspresiSesudahKotak;
            _txtJawabanIsian.Text = string.Empty;
            _txtJawabanIsian.Enabled = true;
            _txtJawabanIsian.Focus();
        }
        else if (tantangan is UrutanLangkah urutan)
        {
            _panelIsian.Visible = false;
            _panelUrutan.Visible = true;
            _panelUrutan.Enabled = true;
            _panelUrutan.MuatTantangan(urutan);
        }
    }

    private void KirimJawabanSaatIni()
    {
        if (_tantanganIniSudahBenar)
            return;

        JawabanTantangan jawaban = _sesi.TantanganAktif is IsianAljabar
            ? JawabanTantangan.DariIsian(_txtJawabanIsian.Text)
            : JawabanTantangan.DariUrutan(_panelUrutan.AmbilUrutanIndeks());

        HasilPemeriksaan hasil = _sesi.KirimJawaban(jawaban);
        Dunia dunia = _sesi.DuniaAktif;
        Tantangan tantangan = _sesi.TantanganAktif;
        TemaDunia tema = TemaDunia.UntukDunia(dunia.Nomor);

        if (hasil.Benar)
        {
            _tantanganIniSudahBenar = true;
            _pengendaliAnimasi.MainkanSerangan(true, $"+{hasil.PoinDiperoleh} Poin!");

            if (tantangan.ApakahBos)
            {
                _arena.AturStatus(
                    dunia.Nomor,
                    tema,
                    dunia.NamaBos,
                    apakahBos: true,
                    tantanganSelesai: (_sesi.IndeksTantanganAktif - dunia.JumlahLatihan) + 1,
                    totalTantangan: dunia.JumlahSoalBos);
            }
            else
            {
                _arena.AturStatus(
                    dunia.Nomor,
                    tema,
                    $"Penjaga {dunia.Nama}",
                    apakahBos: false,
                    tantanganSelesai: _sesi.IndeksTantanganAktif + 1,
                    totalTantangan: dunia.JumlahLatihan);
            }

            Color warnaHijau = Color.FromArgb(220, 252, 231);
            _panelUmpanBalik.WarnaLatar = warnaHijau;
            _panelUmpanBalik.WarnaBorder = Color.FromArgb(34, 197, 94);
            _panelUmpanBalik.Invalidate();
            _txtIsiUmpanBalik.BackColor = warnaHijau;
            _lblJudulUmpanBalik.ForeColor = Color.FromArgb(21, 128, 61);
            _lblJudulUmpanBalik.Text = $"✔ {hasil.PesanUmpanBalik} (+{hasil.PoinDiperoleh} poin)";
            _txtIsiUmpanBalik.Text = $"Pembahasan: {hasil.Pembahasan}";

            _txtJawabanIsian.Enabled = false;
            _panelUrutan.SorotLangkahKeliru(null);
            _panelUrutan.Enabled = false;
            _btnCekJawaban.Visible = false;

            int idxBerikut = _sesi.IndeksTantanganAktif + 1;
            _btnLanjutTantangan.Text = idxBerikut >= dunia.DaftarTantangan.Count
                ? "Lihat Hasil Dunia →"
                : idxBerikut == dunia.JumlahLatihan
                    ? "⚔ Hadapi Bos! →"
                    : tantangan.ApakahBos
                        ? "Serang Ronde Berikutnya →"
                        : "Tantangan Berikutnya →";
            _btnLanjutTantangan.Visible = true;
            _btnLanjutTantangan.Focus();
        }
        else
        {
            _pengendaliAnimasi.MainkanSerangan(false, "Cek lagi!");
            Color warnaKuning = Color.FromArgb(254, 243, 199);
            _panelUmpanBalik.WarnaLatar = warnaKuning;
            _panelUmpanBalik.WarnaBorder = Color.FromArgb(245, 158, 11);
            _panelUmpanBalik.Invalidate();
            _txtIsiUmpanBalik.BackColor = warnaKuning;
            _lblJudulUmpanBalik.ForeColor = Color.FromArgb(180, 83, 9);
            _lblJudulUmpanBalik.Text = hasil.PesanUmpanBalik;
            _txtIsiUmpanBalik.Text = $"Petunjuk: {hasil.Petunjuk}";

            if (_sesi.TantanganAktif is UrutanLangkah)
            {
                _panelUrutan.SorotLangkahKeliru(hasil.IndeksLangkahPertamaKeliru);
            }
            else
            {
                _txtJawabanIsian.Focus();
                _txtJawabanIsian.SelectAll();
            }
        }
    }

    private void LanjutSetelahBenar()
    {
        if (_sesi.LanjutTantangan())
            MuatTantanganAktifKeLayar();
        else
            TampilkanLayarHasil();
    }

    private void TampilkanLayarHasil()
    {
        _pengendaliAnimasi.Hentikan();
        _layarPeta.Visible = false;
        _layarBelajar.Visible = false;
        _layarHasil.Visible = true;

        Dunia dunia = _sesi.DuniaAktif;
        TemaDunia tema = TemaDunia.UntukDunia(dunia.Nomor);
        int bintang = _sesi.BintangDunia(_sesi.IndeksDuniaAktif);

        _pitaHasil.BackColor = tema.WarnaUtama;
        _lblJudulHasil.Text = $"👑 Bos {dunia.NamaBos} Berhasil Dikalahkan! (Dunia {dunia.Nomor}: {dunia.Nama})";
        _lblBintangHasil.Text = $"{new string('★', bintang)}{new string('☆', 3 - bintang)}";
        _pilSkorDuniaHasil.Teks = $"Skor Dunia: {_sesi.SkorDunia(_sesi.IndeksDuniaAktif)}";
        _pilTotalSkorHasil.Teks = $"Total Skor: {_sesi.TotalSkor}";

        var ringkasan = new System.Text.StringBuilder();
        ringkasan.AppendLine($"Ringkasan Materi: {dunia.RingkasanMateri}");
        ringkasan.AppendLine();
        ringkasan.AppendLine($"Pembahasan {dunia.DaftarTantangan.Count} Tantangan:");
        for (int i = 0; i < dunia.DaftarTantangan.Count; i++)
        {
            var t = dunia.DaftarTantangan[i];
            ringkasan.AppendLine($"{i + 1}. {t.Judul}: {t.Pembahasan}");
        }
        ringkasan.AppendLine();
        ringkasan.AppendLine("Progres dan skor telah tersimpan otomatis di komputer ini.");

        _txtRingkasanHasil.Text = ringkasan.ToString();

        int duniaBerikut = _sesi.IndeksDuniaAktif + 1;
        _btnDuniaBerikutnya.Visible = duniaBerikut < _sesi.DaftarDunia.Count && _sesi.ApakahDuniaTerbuka(duniaBerikut);
    }

    private void ToggleSuara()
    {
        _suaraAktif = !_suaraAktif;
        _pengendaliAnimasi.SuaraAktif = _suaraAktif;
        string teks = _suaraAktif ? "Suara: ON" : "Suara: OFF";
        _btnSuaraPeta.Text = teks;
        _btnSuaraBelajar.Text = teks;
    }

    private void PadaProgresBerubah(object? sender, ProgresBerubahEventArgs e)
    {
        _pilSkorPeta.Teks = $"★ Skor: {e.TotalSkor}";
        _pilProgresPeta.Teks = $"{_sesi.TotalTantanganSelesai} / {_sesi.TotalSemuaTantangan} Soal";
        _pilSkorBelajar.Teks = $"★ Skor: {e.TotalSkor}";

        if (_layarPeta.Visible)
            PerbaruiLayarPeta();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _sesi.ProgresBerubah -= PadaProgresBerubah;
        _pengendaliAnimasi.Dispose();
        base.OnFormClosed(e);
    }
}
