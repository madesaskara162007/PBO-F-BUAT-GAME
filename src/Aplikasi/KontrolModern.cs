using System.Drawing.Drawing2D;
using System.Drawing.Text;
using Logika.Model;

namespace Aplikasi;

internal static class GraphicsExtensions
{
    public static void FillRoundedRectangle(this Graphics g, Brush brush, Rectangle bounds, int radius)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0)
            return;

        using var path = BuatRoundedPath(bounds, radius);
        g.FillPath(brush, path);
    }

    public static void DrawRoundedRectangle(this Graphics g, Pen pen, Rectangle bounds, int radius)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0)
            return;

        using var path = BuatRoundedPath(bounds, radius);
        g.DrawPath(pen, path);
    }

    public static GraphicsPath BuatRoundedPath(Rectangle bounds, int radius)
    {
        int d = Math.Max(2, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static Color Gelapkan(Color warna, int jumlah = 28) =>
        Color.FromArgb(
            warna.A,
            Math.Max(0, warna.R - jumlah),
            Math.Max(0, warna.G - jumlah),
            Math.Max(0, warna.B - jumlah));

    public static Color Terangkan(Color warna, int jumlah = 22) =>
        Color.FromArgb(
            warna.A,
            Math.Min(255, warna.R + jumlah),
            Math.Min(255, warna.G + jumlah),
            Math.Min(255, warna.B + jumlah));
}

/// <summary>
/// Tombol bergaya game edukasi modern dengan sudut membulat, bevel bawah 3D-lite, dan efek hover.
/// </summary>
public sealed class TombolGame : Button
{
    private bool _hover;
    private bool _ditekan;

    public int Radius { get; set; } = 12;
    public Color WarnaDasar { get; set; } = Color.FromArgb(13, 148, 136);
    public Color? WarnaHover { get; set; }
    public Color WarnaTeks { get; set; } = Color.White;

    public TombolGame()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        UseMnemonic = false;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        Cursor = Cursors.Hand;
        ForeColor = Color.White;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        _ditekan = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        if (mevent.Button == MouseButtons.Left)
        {
            _ditekan = true;
            Invalidate();
        }
        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        _ditekan = false;
        Invalidate();
        base.OnMouseUp(mevent);
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        Graphics g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Color latarInduk = Parent?.BackColor ?? Color.FromArgb(15, 23, 42);
        if (latarInduk == Color.Transparent)
            latarInduk = Color.FromArgb(15, 23, 42);
        g.Clear(latarInduk);

        var bounds = new Rectangle(0, 0, Width - 1, Height - 1);
        if (bounds.Width <= 4 || bounds.Height <= 4)
            return;

        Color warnaMuka = !Enabled
            ? Color.FromArgb(148, 163, 184)
            : _ditekan
                ? GraphicsExtensions.Gelapkan(WarnaDasar, 20)
                : _hover
                    ? (WarnaHover ?? GraphicsExtensions.Terangkan(WarnaDasar, 18))
                    : WarnaDasar;

        Color warnaBayangan = GraphicsExtensions.Gelapkan(warnaMuka, 42);
        Color warnaTeksAktif = Enabled ? WarnaTeks : Color.FromArgb(241, 245, 249);

        int radiusPx = UiSkala.Px(Radius);
        int bevel3 = UiSkala.Px(3);
        int bevel4 = UiSkala.Px(4);
        int offsetY = _ditekan && Enabled ? UiSkala.Px(2) : 0;

        var rectBayangan = new Rectangle(bounds.X, bounds.Y + bevel3, bounds.Width, Math.Max(4, bounds.Height - bevel3));
        using (var shadowBrush = new SolidBrush(warnaBayangan))
        {
            g.FillRoundedRectangle(shadowBrush, rectBayangan, radiusPx);
        }

        var rectMuka = new Rectangle(bounds.X, bounds.Y + offsetY, bounds.Width, Math.Max(4, bounds.Height - bevel4));
        using (var faceBrush = new SolidBrush(warnaMuka))
        {
            g.FillRoundedRectangle(faceBrush, rectMuka, radiusPx);
        }

        var rectKilau = new Rectangle(
            rectMuka.X + UiSkala.Px(2),
            rectMuka.Y + 1,
            Math.Max(1, rectMuka.Width - UiSkala.Px(4)),
            Math.Max(1, rectMuka.Height / 3));
        using (var highlightBrush = new SolidBrush(Color.FromArgb(Enabled ? 28 : 10, Color.White)))
        {
            g.FillRoundedRectangle(highlightBrush, rectKilau, Math.Max(4, radiusPx - UiSkala.Px(2)));
        }

        TextRenderer.DrawText(
            g,
            Text,
            Font,
            rectMuka,
            warnaTeksAktif,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
    }
}

/// <summary>
/// Latar belakang bertema malam Menara Alkemis dengan gradien, taburan bintang, dan siluet kastil.
/// </summary>
public sealed class PanelLatarMenara : Panel
{
    public PanelLatarMenara()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.FromArgb(15, 23, 42);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = ClientRectangle;
        if (rect.Width <= 0 || rect.Height <= 0)
            return;

        using (var bgBrush = new LinearGradientBrush(
            rect,
            Color.FromArgb(15, 23, 42),
            Color.FromArgb(30, 41, 59),
            LinearGradientMode.Vertical))
        {
            g.FillRectangle(bgBrush, rect);
        }

        using (var aura1 = new SolidBrush(Color.FromArgb(20, 45, 212, 191)))
        {
            g.FillEllipse(aura1, -UiSkala.Px(120), -UiSkala.Px(40), UiSkala.Px(460), UiSkala.Px(420));
        }
        using (var aura2 = new SolidBrush(Color.FromArgb(18, 167, 139, 250)))
        {
            g.FillEllipse(aura2, rect.Width - UiSkala.Px(360), rect.Height - UiSkala.Px(320), UiSkala.Px(500), UiSkala.Px(420));
        }

        using (var starBrush = new SolidBrush(Color.FromArgb(75, 248, 250, 252)))
        {
            for (int i = 0; i < 36; i++)
            {
                int sx = UiSkala.Px(i * 137 + 42) % Math.Max(100, rect.Width - UiSkala.Px(20));
                int sy = UiSkala.Px(i * 73 + 95) % Math.Max(100, rect.Height - UiSkala.Px(40));
                int r = UiSkala.Px(i % 3 == 0 ? 4 : 2);
                g.FillEllipse(starBrush, sx, sy, r, r);
            }
        }

        int baseH = rect.Height;
        using var siluetBrush = new SolidBrush(Color.FromArgb(60, 2, 6, 23));
        Point[] bukit =
        [
            new(0, baseH),
            new(0, baseH - UiSkala.Px(70)),
            new(rect.Width / 5, baseH - UiSkala.Px(95)),
            new(rect.Width * 2 / 5, baseH - UiSkala.Px(55)),
            new(rect.Width * 3 / 5, baseH - UiSkala.Px(110)),
            new(rect.Width * 4 / 5, baseH - UiSkala.Px(65)),
            new(rect.Width, baseH - UiSkala.Px(85)),
            new(rect.Width, baseH)
        ];
        g.FillPolygon(siluetBrush, bukit);
    }
}

/// <summary>
/// Panel kartu dengan sudut membulat dan border rapi.
/// </summary>
public class PanelKartuRounded : Panel
{
    public int Radius { get; set; } = 16;
    public Color WarnaLatar { get; set; } = Color.White;
    public Color WarnaBorder { get; set; } = Color.FromArgb(226, 232, 240);
    public float KetebalanBorder { get; set; } = 1.5f;
    public bool TampilkanBayangan { get; set; } = true;

    public PanelKartuRounded()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int inset = UiSkala.Px(1);
        int wMargin = UiSkala.Px(3);
        int hMargin = UiSkala.Px(4);
        var bounds = new Rectangle(inset, inset, Width - wMargin, Height - hMargin);
        if (bounds.Width <= 4 || bounds.Height <= 4)
            return;

        int radiusPx = UiSkala.Px(Radius);

        if (TampilkanBayangan)
        {
            var shadowBounds = new Rectangle(bounds.X + inset, bounds.Y + wMargin, bounds.Width, bounds.Height);
            using var shadowBrush = new SolidBrush(Color.FromArgb(35, 2, 6, 23));
            g.FillRoundedRectangle(shadowBrush, shadowBounds, radiusPx);
        }

        using (var bgBrush = new SolidBrush(WarnaLatar))
        {
            g.FillRoundedRectangle(bgBrush, bounds, radiusPx);
        }

        if (KetebalanBorder > 0)
        {
            using var pen = new Pen(WarnaBorder, KetebalanBorder * UiSkala.Faktor);
            g.DrawRoundedRectangle(pen, bounds, radiusPx);
        }

        base.OnPaint(e);
    }
}

/// <summary>
/// Lencana pil berwarna membulat untuk skor, progres, dan tag jenis tantangan.
/// </summary>
public sealed class BadgePil : Control
{
    private string _teks = string.Empty;
    private Color _warnaLatar = Color.FromArgb(30, 41, 59);
    private Color _warnaTeks = Color.White;

    public string Teks
    {
        get => _teks;
        set
        {
            _teks = value ?? string.Empty;
            SesuaikanUkuran();
            Invalidate();
        }
    }

    public Color WarnaLatar
    {
        get => _warnaLatar;
        set
        {
            _warnaLatar = value;
            Invalidate();
        }
    }

    public Color WarnaTeks
    {
        get => _warnaTeks;
        set
        {
            _warnaTeks = value;
            Invalidate();
        }
    }

    public BadgePil()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        Size = UiSkala.Ukuran(120, 40);
    }

    private void SesuaikanUkuran()
    {
        var ukuranTeks = TextRenderer.MeasureText(
            string.IsNullOrEmpty(_teks) ? " " : _teks,
            Font,
            new Size(int.MaxValue, int.MaxValue),
            TextFormatFlags.NoPrefix);
        Size = new Size(
            Math.Max(UiSkala.Px(64), ukuranTeks.Width + UiSkala.Px(28)),
            Math.Max(UiSkala.Px(38), ukuranTeks.Height + UiSkala.Px(12)));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        if (rect.Width <= 4 || rect.Height <= 4)
            return;

        using (var bgBrush = new SolidBrush(_warnaLatar))
        {
            g.FillRoundedRectangle(bgBrush, rect, rect.Height / 2);
        }

        TextRenderer.DrawText(
            g,
            _teks,
            Font,
            rect,
            _warnaTeks,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }
}

/// <summary>
/// Jalur simpul progres tantangan: titik latihan, jeda, permata ronde bos, dan status Bos Penjaga.
/// </summary>
public sealed class JalurTantanganControl : Control
{
    public int JumlahLatihan { get; set; } = 7;
    public int JumlahBos { get; set; } = 3;
    public int JumlahSelesai { get; set; }
    public Color WarnaAksen { get; set; } = Color.FromArgb(16, 185, 129);
    public string NamaBos { get; set; } = string.Empty;
    public int Bintang { get; set; }
    public bool Terbuka { get; set; }
    public bool BosKalah { get; set; }

    public JalurTantanganControl()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        float f = UiSkala.Faktor;
        int lebar = Math.Max(1, (int)(Width / f));
        int tinggi = Math.Max(1, (int)(Height / f));
        g.ScaleTransform(f, f);

        int cy = tinggi / 2;
        int x = 10;
        const int jarak = 24;

        int xAwalGaris = x;
        int xAkhirLatihan = x + Math.Max(0, JumlahLatihan - 1) * jarak;
        int xAwalBos = xAkhirLatihan + 24 + 10;
        int xAkhirBos = xAwalBos + Math.Max(0, JumlahBos - 1) * jarak;

        using (var linePen = new Pen(Color.FromArgb(203, 213, 225), 2f))
        {
            if (JumlahLatihan > 0 && JumlahBos > 0)
                g.DrawLine(linePen, xAwalGaris, cy, xAkhirBos, cy);
        }

        // Lingkaran latihan
        for (int i = 0; i < JumlahLatihan; i++)
        {
            int cx = x + i * jarak;
            bool selesai = i < JumlahSelesai;
            var r = new Rectangle(cx - 8, cy - 8, 16, 16);

            if (selesai)
            {
                using var fill = new SolidBrush(WarnaAksen);
                g.FillEllipse(fill, r);
            }
            else
            {
                using var fill = new SolidBrush(Color.White);
                using var pen = new Pen(Terbuka ? Color.FromArgb(148, 163, 184) : Color.FromArgb(203, 213, 225), 2f);
                g.FillEllipse(fill, r);
                g.DrawEllipse(pen, r);
            }
        }

        // Permata ronde bos
        for (int b = 0; b < JumlahBos; b++)
        {
            int cx = xAwalBos + b * jarak;
            bool selesai = (JumlahLatihan + b) < JumlahSelesai;
            Point[] diamond = [new(cx, cy - 10), new(cx + 9, cy), new(cx, cy + 10), new(cx - 9, cy)];

            if (selesai)
            {
                using var goldFill = new SolidBrush(Color.FromArgb(250, 204, 21));
                using var goldPen = new Pen(Color.FromArgb(180, 83, 9), 1.5f);
                g.FillPolygon(goldFill, diamond);
                g.DrawPolygon(goldPen, diamond);
            }
            else
            {
                using var fill = new SolidBrush(Color.White);
                using var pen = new Pen(Terbuka ? Color.FromArgb(220, 38, 38) : Color.FromArgb(148, 163, 184), 2f);
                g.FillPolygon(fill, diamond);
                g.DrawPolygon(pen, diamond);
            }
        }

        // Label Bos di kanan jalur
        int teksX = xAkhirBos + 20;
        if (teksX < lebar - 30)
        {
            string teksBos = BosKalah
                ? $"Bos: {NamaBos}  {new string('★', Bintang)}{new string('☆', 3 - Bintang)}"
                : $"Bos: {NamaBos}";
            Color warnaTeks = !Terbuka
                ? Color.FromArgb(100, 116, 139)
                : BosKalah
                    ? Color.FromArgb(21, 128, 61)
                    : Color.FromArgb(180, 83, 9);

            using var font = UiSkala.FontLogis(14F, FontStyle.Bold);
            using var brush = new SolidBrush(warnaTeks);
            using var sf = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };
            g.DrawString(teksBos, font, brush, new RectangleF(teksX, 0, lebar - teksX, tinggi), sf);
        }
    }
}

/// <summary>
/// Kartu dunia interaktif pada Peta 4 Dunia Menara Alkemis dengan ilustrasi mini dan layout responsif.
/// </summary>
public sealed class KartuDuniaControl : Panel
{
    private readonly Dunia _dunia;
    private readonly TemaDunia _tema;
    private readonly bool _terbuka;
    private readonly bool _bosKalah;
    private readonly Label _lblTema;
    private bool _hover;

    public event EventHandler? DuniaDipilih;

    public KartuDuniaControl(
        Dunia dunia,
        TemaDunia tema,
        bool terbuka,
        bool bosKalah,
        int selesai,
        int bintang,
        int skorDunia)
    {
        _dunia = dunia ?? throw new ArgumentNullException(nameof(dunia));
        _tema = tema ?? throw new ArgumentNullException(nameof(tema));
        _terbuka = terbuka;
        _bosKalah = bosKalah;

        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.Transparent;
        Padding = UiSkala.Pad(18, 90, 18, 14);

        var tataLetak = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 4
        };
        tataLetak.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tataLetak.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tataLetak.RowStyles.Add(new RowStyle(SizeType.Absolute, UiSkala.Px(40)));
        tataLetak.RowStyles.Add(new RowStyle(SizeType.Absolute, UiSkala.Px(60)));

        _lblTema = new Label
        {
            Text = $"Materi: {dunia.Tema}",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = terbuka ? Color.FromArgb(15, 23, 42) : Color.FromArgb(71, 85, 105),
            UseMnemonic = false,
            AutoSize = true,
            Dock = DockStyle.Top,
            Margin = UiSkala.Pad(0, 2, 0, 4)
        };

        var lblRingkasan = new Label
        {
            Text = dunia.RingkasanMateri,
            Font = new Font("Segoe UI", 14F, FontStyle.Regular),
            ForeColor = terbuka ? Color.FromArgb(51, 65, 85) : Color.FromArgb(100, 116, 139),
            UseMnemonic = false,
            Dock = DockStyle.Fill,
            AutoEllipsis = true,
            TextAlign = ContentAlignment.TopLeft,
            Margin = UiSkala.Pad(0, 0, 0, 4)
        };

        var jalur = new JalurTantanganControl
        {
            Dock = DockStyle.Fill,
            JumlahLatihan = dunia.JumlahLatihan,
            JumlahBos = dunia.JumlahSoalBos,
            JumlahSelesai = selesai,
            WarnaAksen = tema.WarnaAksen,
            NamaBos = dunia.NamaBos,
            Bintang = bintang,
            Terbuka = terbuka,
            BosKalah = bosKalah,
            Margin = Padding.Empty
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
        barisBawah.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, UiSkala.Px(190)));

        var panelProgres = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = UiSkala.Pad(0, 2, 14, 0)
        };

        var lblProgres = new Label
        {
            Text = $"Progres: {selesai}/{dunia.DaftarTantangan.Count} • Skor: {skorDunia}",
            Font = new Font("Segoe UI", 14F, FontStyle.Regular),
            ForeColor = Color.FromArgb(71, 85, 105),
            UseMnemonic = false,
            Dock = DockStyle.Top,
            Height = UiSkala.Px(28)
        };

        var barProgres = new PanelProgresKapsul
        {
            Dock = DockStyle.Top,
            Height = UiSkala.Px(16),
            Nilai = selesai,
            Maksimum = dunia.DaftarTantangan.Count,
            WarnaIsi = terbuka ? tema.WarnaAksen : Color.FromArgb(148, 163, 184),
            Margin = UiSkala.Pad(0, 4, 0, 0)
        };

        panelProgres.Controls.Add(barProgres);
        panelProgres.Controls.Add(lblProgres);

        var btnAksi = new TombolGame
        {
            Text = !terbuka
                ? "Terkunci"
                : bosKalah
                    ? "Main Lagi"
                    : selesai > 0
                        ? "Lanjutkan →"
                        : "Mulai Dunia →",
            Dock = DockStyle.Fill,
            Enabled = terbuka,
            Radius = 12,
            WarnaDasar = terbuka ? tema.WarnaUtama : Color.FromArgb(148, 163, 184),
            WarnaHover = tema.WarnaTombolHover,
            Margin = UiSkala.Pad(0, 4, 0, 4)
        };
        btnAksi.Click += (_, _) => DuniaDipilih?.Invoke(this, EventArgs.Empty);

        barisBawah.Controls.Add(panelProgres, 0, 0);
        barisBawah.Controls.Add(btnAksi, 1, 0);

        tataLetak.Controls.Add(_lblTema, 0, 0);
        tataLetak.Controls.Add(lblRingkasan, 0, 1);
        tataLetak.Controls.Add(jalur, 0, 2);
        tataLetak.Controls.Add(barisBawah, 0, 3);

        Controls.Add(tataLetak);
        PasangHoverDanKlik(this);
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        if (_lblTema is not null)
        {
            _lblTema.MaximumSize = new Size(Math.Max(100, ClientSize.Width - Padding.Horizontal), 0);
        }
    }

    private void PasangHoverDanKlik(Control c)
    {
        c.MouseEnter += (_, _) =>
        {
            if (_terbuka && !_hover)
            {
                _hover = true;
                Invalidate();
            }
        };
        c.MouseLeave += (_, _) =>
        {
            if (_hover && !ClientRectangle.Contains(PointToClient(Cursor.Position)))
            {
                _hover = false;
                Invalidate();
            }
        };

        if (c is not TombolGame)
        {
            if (_terbuka)
                c.Cursor = Cursors.Hand;
            c.Click += (_, _) =>
            {
                if (_terbuka)
                    DuniaDipilih?.Invoke(this, EventArgs.Empty);
            };
        }

        foreach (Control anak in c.Controls)
        {
            PasangHoverDanKlik(anak);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        float f = UiSkala.Faktor;
        int lebar = Math.Max(1, (int)(Width / f));
        int tinggi = Math.Max(1, (int)(Height / f));
        g.ScaleTransform(f, f);

        var bounds = new Rectangle(2, 2, lebar - 6, tinggi - 7);
        if (bounds.Width <= 20 || bounds.Height <= 80)
            return;

        // Bayangan kartu
        var shadowRect = new Rectangle(bounds.X + 2, bounds.Y + 4, bounds.Width, bounds.Height);
        using (var shadowBrush = new SolidBrush(Color.FromArgb(55, 2, 6, 23)))
        {
            g.FillRoundedRectangle(shadowBrush, shadowRect, 18);
        }

        // Badan kartu
        Color warnaBadan = _terbuka ? Color.White : Color.FromArgb(226, 232, 240);
        using (var bodyBrush = new SolidBrush(warnaBadan))
        {
            g.FillRoundedRectangle(bodyBrush, bounds, 18);
        }

        // Pita header bergradien tema dunia (tinggi logis 78)
        const int tinggiHeader = 78;
        var rectHeader = new Rectangle(bounds.X, bounds.Y, bounds.Width, tinggiHeader);
        using (var clipPath = GraphicsExtensions.BuatRoundedPath(bounds, 18))
        {
            Region lama = g.Clip;
            g.SetClip(clipPath);

            Color atas = _terbuka ? _tema.WarnaUtama : Color.FromArgb(100, 116, 139);
            Color bawah = _terbuka ? _tema.WarnaGelap : Color.FromArgb(71, 85, 105);
            using (var hdrBrush = new LinearGradientBrush(rectHeader, atas, bawah, LinearGradientMode.Horizontal))
            {
                g.FillRectangle(hdrBrush, rectHeader);
            }

            using (var decoBrush = new SolidBrush(Color.FromArgb(36, Color.White)))
            {
                g.FillEllipse(decoBrush, rectHeader.Right - 96, rectHeader.Y - 16, 120, 110);
            }
            GambarIkonDuniaMini(g, rectHeader.Right - 64, rectHeader.Y + 14, _dunia.Nomor, _terbuka);

            g.Clip = lama;
        }

        // Status pill diukur dinamis, diletakkan di sebelah kiri area ikon (64 px kanan)
        string statusTeks = !_terbuka ? "TERKUNCI" : _bosKalah ? "SELESAI" : "TERBUKA";
        Color statusBg = !_terbuka
            ? Color.FromArgb(51, 65, 85)
            : _bosKalah
                ? Color.FromArgb(22, 163, 74)
                : Color.FromArgb(95, 15, 23, 42);

        using var pillFont = UiSkala.FontLogis(13F, FontStyle.Bold);
        int pillWidth = (int)Math.Ceiling(g.MeasureString(statusTeks, pillFont).Width) + 24;
        int pillX = bounds.Right - 68 - pillWidth;
        var rectStatus = new RectangleF(pillX, bounds.Y + 23, pillWidth, 32);

        using (var pillBrush = new SolidBrush(statusBg))
        {
            g.FillRoundedRectangle(pillBrush, Rectangle.Round(rectStatus), 16);
        }
        using (var whiteBrush = new SolidBrush(Color.White))
        using (var sfPill = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap })
        {
            g.DrawString(statusTeks, pillFont, whiteBrush, rectStatus, sfPill);
        }

        // Judul dunia & subjudul lingkungan pada header
        int lebarTeksHeader = Math.Max(80, pillX - (bounds.X + 18) - 12);
        using (var titleFont = UiSkala.FontLogis(16F, FontStyle.Bold))
        using (var subFont = UiSkala.FontLogis(13.5F, FontStyle.Regular))
        using (var whiteBrush = new SolidBrush(Color.White))
        using (var subBrush = new SolidBrush(Color.FromArgb(226, 232, 240)))
        using (var sfHeader = new StringFormat
        {
            Alignment = StringAlignment.Near,
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        })
        {
            var rectJudul = new RectangleF(bounds.X + 18, bounds.Y + 10, lebarTeksHeader, 32);
            g.DrawString($"Dunia {_dunia.Nomor}: {_dunia.Nama}", titleFont, whiteBrush, rectJudul, sfHeader);

            var rectSub = new RectangleF(bounds.X + 18, bounds.Y + 42, lebarTeksHeader, 26);
            string subTeks = _terbuka ? _tema.NamaLingkungan : "Selesaikan bos dunia sebelumnya untuk membuka";
            g.DrawString(subTeks, subFont, subBrush, rectSub, sfHeader);
        }

        // Border luar (menyala saat hover)
        Color borderWarna = _hover && _terbuka
            ? _tema.WarnaAksen
            : _terbuka
                ? Color.FromArgb(203, 213, 225)
                : Color.FromArgb(148, 163, 184);
        float tebal = _hover && _terbuka ? 3.0f : 1.5f;
        using (var borderPen = new Pen(borderWarna, tebal))
        {
            g.DrawRoundedRectangle(borderPen, bounds, 18);
        }

        base.OnPaint(e);
    }

    private static void GambarIkonDuniaMini(Graphics g, int x, int y, int nomorDunia, bool aktif)
    {
        Color warnaUtama = aktif ? Color.FromArgb(245, 255, 255, 255) : Color.FromArgb(160, 226, 232, 240);
        using var fillBrush = new SolidBrush(Color.FromArgb(70, Color.White));
        using var pen = new Pen(warnaUtama, 2.5f);

        switch (nomorDunia)
        {
            case 1:
                Point[] kristal = [new(x + 24, y + 2), new(x + 42, y + 22), new(x + 24, y + 48), new(x + 6, y + 22)];
                g.FillPolygon(fillBrush, kristal);
                g.DrawPolygon(pen, kristal);
                break;
            case 2:
                g.DrawRectangle(pen, x + 18, y + 4, 12, 10);
                g.FillEllipse(fillBrush, x + 8, y + 14, 32, 32);
                g.DrawEllipse(pen, x + 8, y + 14, 32, 32);
                break;
            case 3:
                g.DrawArc(pen, x + 6, y + 8, 16, 34, 100, 160);
                g.DrawArc(pen, x + 26, y + 8, 16, 34, 280, 160);
                g.FillEllipse(fillBrush, x + 19, y + 20, 10, 10);
                break;
            default:
                Point[] mahkota =
                [
                    new(x + 6, y + 40), new(x + 6, y + 16), new(x + 16, y + 26),
                    new(x + 24, y + 8), new(x + 32, y + 26), new(x + 42, y + 16), new(x + 42, y + 40)
                ];
                g.FillPolygon(fillBrush, mahkota);
                g.DrawPolygon(pen, mahkota);
                break;
        }
    }
}

/// <summary>
/// Progress bar kapsul membulat dengan warna isian sesuai tema dunia.
/// </summary>
public sealed class PanelProgresKapsul : Control
{
    public int Nilai { get; set; }
    public int Maksimum { get; set; } = 10;
    public Color WarnaIsi { get; set; } = Color.FromArgb(16, 185, 129);

    public PanelProgresKapsul()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int padY = UiSkala.Px(2);
        var rect = new Rectangle(0, padY, Width - 1, Math.Max(UiSkala.Px(8), Height - padY * 2));
        using (var trackBrush = new SolidBrush(Color.FromArgb(226, 232, 240)))
        {
            g.FillRoundedRectangle(trackBrush, rect, rect.Height / 2);
        }

        double rasio = Maksimum <= 0 ? 0 : Math.Clamp((double)Nilai / Maksimum, 0.0, 1.0);
        int lebarIsi = (int)Math.Round(rect.Width * rasio);
        if (lebarIsi >= UiSkala.Px(8))
        {
            var rectIsi = new Rectangle(rect.X, rect.Y, lebarIsi, rect.Height);
            using var fillBrush = new SolidBrush(WarnaIsi);
            g.FillRoundedRectangle(fillBrush, rectIsi, rect.Height / 2);
        }
    }
}
