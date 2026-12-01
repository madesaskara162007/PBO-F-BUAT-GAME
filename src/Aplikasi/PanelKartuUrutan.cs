using Logika.Model;

namespace Aplikasi;

/// <summary>
/// Panel interaktif kartu langkah yang mendukung seret-lepas (drag-and-drop) dan tombol geser ▲/▼.
/// </summary>
public sealed class PanelKartuUrutan : Panel
{
    private sealed class KartuItem
    {
        public int IndeksAsli { get; init; }
        public string Teks { get; init; } = string.Empty;
    }

    private readonly List<KartuItem> _kartu = new();
    private int? _indeksDisorotKeliru;
    private int? _indeksTargetDrop;
    private Point _titikTekanMouse;
    private int? _indeksKandidatDrag;

    public PanelKartuUrutan()
    {
        AutoScroll = true;
        AllowDrop = true;
        BackColor = Color.FromArgb(248, 250, 252);
        Padding = UiSkala.Pad(8);
    }

    public void MuatTantangan(UrutanLangkah tantangan)
    {
        ArgumentNullException.ThrowIfNull(tantangan);
        _kartu.Clear();
        _indeksDisorotKeliru = null;
        _indeksTargetDrop = null;

        foreach (int idxAsli in tantangan.UrutanAcakAwal)
        {
            _kartu.Add(new KartuItem
            {
                IndeksAsli = idxAsli,
                Teks = tantangan.LangkahBenar[idxAsli]
            });
        }

        BangunUlangKartu();
    }

    public IReadOnlyList<int> AmbilUrutanIndeks()
    {
        return _kartu.Select(k => k.IndeksAsli).ToList().AsReadOnly();
    }

    public void SorotLangkahKeliru(int? indeksPosisi)
    {
        _indeksDisorotKeliru = indeksPosisi;
        BangunUlangKartu();
    }

    private void BangunUlangKartu()
    {
        SuspendLayout();
        Controls.Clear();

        int lebarKartu = Math.Max(UiSkala.Px(540), ClientSize.Width - UiSkala.Px(36));
        int y = UiSkala.Px(6);
        int jarak = UiSkala.Px(8);

        using var fontTeks = new Font("Segoe UI", 14F, FontStyle.Regular);
        int lebarTeks = Math.Max(UiSkala.Px(280), lebarKartu - UiSkala.Px(224));

        for (int i = 0; i < _kartu.Count; i++)
        {
            int posisi = i;
            var item = _kartu[i];
            bool keliru = _indeksDisorotKeliru == posisi;
            bool targetDrop = _indeksTargetDrop == posisi;

            var ukur = TextRenderer.MeasureText(
                item.Teks,
                fontTeks,
                new Size(lebarTeks, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            int tinggiKartu = Math.Max(UiSkala.Px(58), ukur.Height + UiSkala.Px(18));

            var panelKartu = new PanelKartuRounded
            {
                Size = new Size(lebarKartu, tinggiKartu),
                Location = new Point(UiSkala.Px(8), y),
                Radius = 12,
                TampilkanBayangan = false,
                WarnaLatar = targetDrop
                    ? Color.FromArgb(219, 234, 254)
                    : keliru
                        ? Color.FromArgb(254, 242, 242)
                        : Color.White,
                WarnaBorder = targetDrop
                    ? Color.FromArgb(37, 99, 235)
                    : keliru
                        ? Color.FromArgb(220, 38, 38)
                        : Color.FromArgb(203, 213, 225),
                KetebalanBorder = (keliru || targetDrop) ? 2.5f : 1.5f,
                Cursor = Cursors.SizeAll,
                Tag = posisi,
                AllowDrop = true
            };

            var lblPegangan = new Label
            {
                Text = "⋮⋮",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                UseMnemonic = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(UiSkala.Px(28), tinggiKartu - UiSkala.Px(4)),
                Location = UiSkala.Titik(6, 2),
                Cursor = Cursors.SizeAll
            };

            int ukuranNomor = UiSkala.Px(34);
            var lblNomor = new Label
            {
                Text = $"{posisi + 1}",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                BackColor = keliru ? Color.FromArgb(220, 38, 38) : Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                UseMnemonic = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(ukuranNomor, ukuranNomor),
                Location = new Point(UiSkala.Px(36), (tinggiKartu - ukuranNomor) / 2),
                Cursor = Cursors.SizeAll
            };

            var lblTeks = new Label
            {
                Text = item.Teks,
                Font = fontTeks,
                ForeColor = Color.FromArgb(15, 23, 42),
                UseMnemonic = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Size = new Size(lebarTeks, tinggiKartu - UiSkala.Px(6)),
                Location = UiSkala.Titik(82, 3),
                Cursor = Cursors.SizeAll
            };

            int tinggiTombol = UiSkala.Px(40);
            int lebarTombol = UiSkala.Px(46);
            int tombolY = (tinggiKartu - tinggiTombol) / 2;

            var btnNaik = new TombolGame
            {
                Text = "▲",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Size = new Size(lebarTombol, tinggiTombol),
                Location = new Point(lebarKartu - UiSkala.Px(108), tombolY),
                Enabled = posisi > 0,
                Radius = 8,
                WarnaDasar = Color.FromArgb(71, 85, 105),
                WarnaHover = Color.FromArgb(51, 65, 85)
            };
            btnNaik.Click += (_, _) => TukarKartu(posisi, posisi - 1);

            var btnTurun = new TombolGame
            {
                Text = "▼",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Size = new Size(lebarTombol, tinggiTombol),
                Location = new Point(lebarKartu - UiSkala.Px(56), tombolY),
                Enabled = posisi < _kartu.Count - 1,
                Radius = 8,
                WarnaDasar = Color.FromArgb(71, 85, 105),
                WarnaHover = Color.FromArgb(51, 65, 85)
            };
            btnTurun.Click += (_, _) => TukarKartu(posisi, posisi + 1);

            PasangEventSeret(panelKartu, posisi);
            PasangEventSeret(lblPegangan, posisi);
            PasangEventSeret(lblNomor, posisi);
            PasangEventSeret(lblTeks, posisi);

            panelKartu.DragEnter += (_, e) =>
            {
                if (e.Data?.GetDataPresent(typeof(int)) == true)
                {
                    e.Effect = DragDropEffects.Move;
                    _indeksTargetDrop = posisi;
                    panelKartu.WarnaLatar = Color.FromArgb(219, 234, 254);
                    panelKartu.WarnaBorder = Color.FromArgb(37, 99, 235);
                    panelKartu.Invalidate();
                }
            };
            panelKartu.DragLeave += (_, _) =>
            {
                _indeksTargetDrop = null;
                panelKartu.WarnaLatar = keliru ? Color.FromArgb(254, 242, 242) : Color.White;
                panelKartu.WarnaBorder = keliru ? Color.FromArgb(220, 38, 38) : Color.FromArgb(203, 213, 225);
                panelKartu.Invalidate();
            };
            panelKartu.DragDrop += (_, e) =>
            {
                _indeksTargetDrop = null;
                if (e.Data?.GetData(typeof(int)) is int asal && asal != posisi)
                    PindahkanKartu(asal, posisi);
            };

            panelKartu.Controls.AddRange([lblPegangan, lblNomor, lblTeks, btnNaik, btnTurun]);
            Controls.Add(panelKartu);

            y += tinggiKartu + jarak;
        }

        ResumeLayout();
    }

    private void PasangEventSeret(Control kontrol, int posisi)
    {
        kontrol.MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                _titikTekanMouse = e.Location;
                _indeksKandidatDrag = posisi;
            }
        };

        kontrol.MouseMove += (_, e) =>
        {
            int ambang = UiSkala.Px(6);
            if (e.Button == MouseButtons.Left && _indeksKandidatDrag == posisi)
            {
                if (Math.Abs(e.X - _titikTekanMouse.X) > ambang || Math.Abs(e.Y - _titikTekanMouse.Y) > ambang)
                {
                    _indeksKandidatDrag = null;
                    kontrol.DoDragDrop(posisi, DragDropEffects.Move);
                }
            }
        };

        kontrol.MouseUp += (_, _) => _indeksKandidatDrag = null;
    }

    private void TukarKartu(int dari, int ke)
    {
        if (dari < 0 || ke < 0 || dari >= _kartu.Count || ke >= _kartu.Count)
            return;

        (_kartu[dari], _kartu[ke]) = (_kartu[ke], _kartu[dari]);
        _indeksDisorotKeliru = null;
        BangunUlangKartu();
    }

    private void PindahkanKartu(int asal, int tujuan)
    {
        if (asal < 0 || tujuan < 0 || asal >= _kartu.Count || tujuan >= _kartu.Count)
            return;

        var item = _kartu[asal];
        _kartu.RemoveAt(asal);
        _kartu.Insert(tujuan, item);
        _indeksDisorotKeliru = null;
        BangunUlangKartu();
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        if (_kartu.Count > 0)
            BangunUlangKartu();
    }
}
