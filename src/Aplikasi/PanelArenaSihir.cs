using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Aplikasi;

/// <summary>
/// Kanvas animasi pertarungan Alkemis melawan Monster/Bos dengan latar unik untuk setiap dunia.
/// </summary>
public sealed class PanelArenaSihir : Panel
{
    private int _nomorDunia = 1;
    private TemaDunia _tema = TemaDunia.UntukDunia(1);
    private string _namaMusuh = "Penjaga Gerbang";
    private bool _apakahBos;
    private int _selesaiDiDunia;
    private int _totalDiDunia = 7;

    private bool _sedangAnimasi;
    private bool _seranganBerhasil;
    private double _progresAnimasi;
    private string _teksMelayang = string.Empty;

    public PanelArenaSihir()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        MinimumSize = UiSkala.Ukuran(600, 140);
    }

    public void AturStatus(
        int nomorDunia,
        TemaDunia tema,
        string namaMusuh,
        bool apakahBos,
        int tantanganSelesai,
        int totalTantangan)
    {
        _nomorDunia = nomorDunia;
        _tema = tema ?? TemaDunia.UntukDunia(nomorDunia);
        _namaMusuh = namaMusuh;
        _apakahBos = apakahBos;
        _selesaiDiDunia = Math.Clamp(tantanganSelesai, 0, Math.Max(1, totalTantangan));
        _totalDiDunia = Math.Max(1, totalTantangan);
        Invalidate();
    }

    internal void MulaiAnimasi(bool berhasil, string teksMelayang)
    {
        _sedangAnimasi = true;
        _seranganBerhasil = berhasil;
        _progresAnimasi = 0.0;
        _teksMelayang = teksMelayang;
        Invalidate();
    }

    internal void PerbaruiProgresAnimasi(double progres, bool selesai)
    {
        _progresAnimasi = Math.Clamp(progres, 0.0, 1.0);
        if (selesai)
        {
            _sedangAnimasi = false;
            _teksMelayang = string.Empty;
        }
        Invalidate();
    }

    internal void ResetAnimasi()
    {
        _sedangAnimasi = false;
        _progresAnimasi = 0.0;
        _teksMelayang = string.Empty;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        float f = UiSkala.Faktor;
        int lebar = Math.Max(1, (int)(Width / f));
        int tinggi = Math.Max(1, (int)(Height / f));
        g.ScaleTransform(f, f);

        var rect = new Rectangle(0, 0, lebar, tinggi);
        if (rect.Width <= 40 || rect.Height <= 40)
            return;

        using var clipPath = GraphicsExtensions.BuatRoundedPath(new Rectangle(0, 0, rect.Width - 1, rect.Height - 1), 16);
        g.SetClip(clipPath);

        using (var bgBrush = new LinearGradientBrush(
            rect,
            _tema.WarnaLatarArenaAtas,
            _tema.WarnaLatarArenaBawah,
            LinearGradientMode.Vertical))
        {
            g.FillRectangle(bgBrush, rect);
        }

        int groundY = rect.Height - 26;
        GambarDekorasiLingkungan(g, rect.Width, groundY);

        using (var groundBrush = new SolidBrush(Color.FromArgb(95, 15, 23, 42)))
        {
            g.FillRectangle(groundBrush, 0, groundY, rect.Width, 26);
        }
        using (var groundLine = new Pen(Color.FromArgb(140, _tema.WarnaAksen), 2))
        {
            g.DrawLine(groundLine, 0, groundY, rect.Width, groundY);
        }

        int alkemisX = 96;
        int alkemisY = groundY - 68;
        GambarAlkemis(g, alkemisX, alkemisY);

        int shakeX = 0;
        if (_sedangAnimasi && _seranganBerhasil && _progresAnimasi > 0.52)
            shakeX = (int)(Math.Sin(_progresAnimasi * 48) * 9);

        int musuhX = rect.Width - 180 + shakeX;
        int musuhY = groundY - (_apakahBos ? 80 : 66);
        GambarMusuhDunia(g, musuhX, musuhY, _apakahBos);

        GambarLabelAlkemis(g);
        GambarHpBar(g, rect.Width - 336, 10, 312);

        if (_sedangAnimasi)
        {
            GambarSerangan(g, alkemisX + 58, alkemisY + 24, musuhX + 26, musuhY + 34, rect.Width);
        }

        g.ResetClip();
        using var borderPen = new Pen(Color.FromArgb(110, _tema.WarnaAksen), 2);
        g.DrawRoundedRectangle(borderPen, new Rectangle(0, 0, rect.Width - 1, rect.Height - 1), 16);
    }

    private void GambarDekorasiLingkungan(Graphics g, int width, int groundY)
    {
        using (var starBrush = new SolidBrush(Color.FromArgb(85, 255, 255, 255)))
        {
            for (int i = 0; i < 16; i++)
            {
                int sx = (i * 113 + 30) % Math.Max(80, width - 20);
                int sy = (i * 37 + 12) % Math.Max(35, groundY - 35);
                g.FillEllipse(starBrush, sx, sy, i % 3 == 0 ? 4 : 2, i % 3 == 0 ? 4 : 2);
            }
        }

        using var siluetBrush = new SolidBrush(Color.FromArgb(55, _tema.WarnaAksen));
        switch (_nomorDunia)
        {
            case 1:
                Point[] k1 = [new(240, groundY), new(258, groundY - 40), new(276, groundY)];
                Point[] k2 = [new(width - 310, groundY), new(width - 288, groundY - 52), new(width - 266, groundY)];
                g.FillPolygon(siluetBrush, k1);
                g.FillPolygon(siluetBrush, k2);
                break;
            case 2:
                g.FillEllipse(siluetBrush, width / 2 - 26, groundY - 34, 52, 34);
                g.FillEllipse(siluetBrush, width / 2 - 10, groundY - 52, 12, 12);
                g.FillEllipse(siluetBrush, width / 2 + 8, groundY - 64, 9, 9);
                break;
            case 3:
                g.FillRectangle(siluetBrush, 260, groundY - 72, 24, 72);
                g.FillRectangle(siluetBrush, width - 310, groundY - 84, 26, 84);
                break;
            default:
                g.FillEllipse(siluetBrush, width / 2 - 22, 16, 44, 44);
                using (var cutBrush = new SolidBrush(_tema.WarnaLatarArenaAtas))
                {
                    g.FillEllipse(cutBrush, width / 2 - 12, 12, 42, 42);
                }
                g.FillRectangle(siluetBrush, width / 2 - 16, groundY - 62, 32, 62);
                break;
        }
    }

    private void GambarAlkemis(Graphics g, int x, int y)
    {
        using (var auraBrush = new SolidBrush(Color.FromArgb(45, 56, 189, 248)))
        {
            g.FillEllipse(auraBrush, x - 4, y + 58, 56, 14);
        }

        using var robeBrush = new LinearGradientBrush(
            new Rectangle(x, y + 22, 48, 46),
            Color.FromArgb(56, 189, 248),
            Color.FromArgb(14, 116, 144),
            LinearGradientMode.Vertical);
        Point[] jubah = [new(x + 24, y + 22), new(x + 2, y + 68), new(x + 46, y + 68)];
        g.FillPolygon(robeBrush, jubah);

        using var scarfBrush = new SolidBrush(Color.FromArgb(250, 204, 21));
        g.FillRoundedRectangle(scarfBrush, new Rectangle(x + 12, y + 24, 24, 8), 4);

        using var skinBrush = new SolidBrush(Color.FromArgb(254, 215, 170));
        g.FillEllipse(skinBrush, x + 12, y + 6, 24, 24);
        using var eyeBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
        g.FillEllipse(eyeBrush, x + 26, y + 14, 4, 5);

        using var hatBrush = new SolidBrush(Color.FromArgb(30, 58, 138));
        Point[] topi = [new(x + 22, y - 14), new(x + 5, y + 11), new(x + 41, y + 11)];
        g.FillPolygon(hatBrush, topi);
        g.FillRoundedRectangle(hatBrush, new Rectangle(x + 1, y + 8, 46, 7), 3);

        using var staffPen = new Pen(Color.FromArgb(245, 158, 11), 4);
        g.DrawLine(staffPen, x + 48, y + 66, x + 58, y + 16);
        int orbSize = _sedangAnimasi ? 18 : 13;
        using var glowBrush = new SolidBrush(Color.FromArgb(95, _tema.WarnaAksen));
        g.FillEllipse(glowBrush, x + 58 - orbSize, y + 16 - orbSize, orbSize * 2, orbSize * 2);
        using var orbBrush = new SolidBrush(_tema.WarnaAksen);
        g.FillEllipse(orbBrush, x + 51, y + 9, 14, 14);
    }

    private void GambarMusuhDunia(Graphics g, int x, int y, bool bos)
    {
        int w = bos ? 78 : 62;
        int h = bos ? 80 : 66;

        using var bodyBrush = new LinearGradientBrush(
            new Rectangle(x, y, w, h),
            _tema.WarnaBos,
            _tema.WarnaGelap,
            LinearGradientMode.Vertical);
        using var borderPen = new Pen(Color.FromArgb(220, Color.White), 2);

        if (_nomorDunia == 1)
        {
            g.FillRoundedRectangle(bodyBrush, new Rectangle(x, y + 10, w, h - 10), 14);
            g.DrawRoundedRectangle(borderPen, new Rectangle(x, y + 10, w, h - 10), 14);
            using var symFont = UiSkala.FontLogis(16F, FontStyle.Bold);
            using var symBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
            g.DrawString("x", symFont, symBrush, x + (w / 2f) - 8, y + h - 34);
        }
        else if (_nomorDunia == 2)
        {
            using var wingBrush = new SolidBrush(Color.FromArgb(180, _tema.WarnaAksen));
            Point[] sayapKanan = [new(x + w - 10, y + 26), new(x + w + 18, y + 6), new(x + w + 8, y + 44)];
            g.FillPolygon(wingBrush, sayapKanan);
            g.FillRoundedRectangle(bodyBrush, new Rectangle(x, y + 12, w, h - 12), 24);
            g.DrawRoundedRectangle(borderPen, new Rectangle(x, y + 12, w, h - 12), 24);
        }
        else if (_nomorDunia == 3)
        {
            Point[] jubah = [new(x + w / 2, y + 8), new(x, y + h), new(x + w, y + h)];
            g.FillPolygon(bodyBrush, jubah);
            g.DrawPolygon(borderPen, jubah);
            g.FillEllipse(bodyBrush, x + (w / 2) - 16, y + 2, 32, 32);
        }
        else
        {
            g.FillRoundedRectangle(bodyBrush, new Rectangle(x, y + 12, w, h - 12), 20);
            g.DrawRoundedRectangle(borderPen, new Rectangle(x, y + 12, w, h - 12), 20);
        }

        if (bos)
        {
            using var crownBrush = new SolidBrush(Color.FromArgb(250, 204, 21));
            Point[] mahkota =
            [
                new(x + 12, y + 14), new(x + 18, y - 4), new(x + 30, y + 9),
                new(x + w / 2, y - 10), new(x + w - 30, y + 9), new(x + w - 18, y - 4), new(x + w - 12, y + 14)
            ];
            g.FillPolygon(crownBrush, mahkota);
        }

        using var eyeBg = new SolidBrush(Color.White);
        using var pupilBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
        int eyeY = y + (h / 3) + 4;
        g.FillEllipse(eyeBg, x + (w / 4) - 2, eyeY, 12, 12);
        g.FillEllipse(eyeBg, x + (w * 2 / 3) - 6, eyeY, 12, 12);
        g.FillEllipse(pupilBrush, x + (w / 4), eyeY + 3, 6, 6);
        g.FillEllipse(pupilBrush, x + (w * 2 / 3) - 4, eyeY + 3, 6, 6);

        if (_sedangAnimasi && !_seranganBerhasil && _progresAnimasi > 0.35)
        {
            using var shieldPen = new Pen(Color.FromArgb(251, 146, 60), 5);
            g.DrawArc(shieldPen, x - 22, y + 4, 30, h - 4, 105, 150);
        }
    }

    private static void GambarLabelAlkemis(Graphics g)
    {
        var rect = new RectangleF(18, 10, 184, 32);
        using (var bgBrush = new SolidBrush(Color.FromArgb(130, 15, 23, 42)))
        {
            g.FillRoundedRectangle(bgBrush, Rectangle.Round(rect), 16);
        }
        using var font = UiSkala.FontLogis(13.5F, FontStyle.Bold);
        using var brush = new SolidBrush(Color.FromArgb(224, 242, 254));
        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap };
        g.DrawString("Alkemis Muda", font, brush, rect, sf);
    }

    private void GambarHpBar(Graphics g, int x, int y, int lebar)
    {
        double rasioSisa = Math.Max(0.0, 1.0 - ((double)_selesaiDiDunia / _totalDiDunia));
        int sisa = Math.Max(0, _totalDiDunia - _selesaiDiDunia);
        int isiLebar = (int)Math.Round((lebar - 4) * rasioSisa);

        using var labelFont = UiSkala.FontLogis(13.5F, FontStyle.Bold);
        using var textBrush = new SolidBrush(Color.White);
        using var sf = new StringFormat
        {
            Alignment = StringAlignment.Far,
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };
        string tag = _apakahBos
            ? $"BOS: {_namaMusuh} ({sisa}/{_totalDiDunia})"
            : $"{_namaMusuh} ({sisa}/{_totalDiDunia})";
        g.DrawString(tag, labelFont, textBrush, new RectangleF(x, y, lebar, 28), sf);

        int barY = y + 30;
        var trackRect = new Rectangle(x, barY, lebar, 18);
        using (var trackBrush = new SolidBrush(Color.FromArgb(180, 15, 23, 42)))
        {
            g.FillRoundedRectangle(trackBrush, trackRect, 9);
        }
        using (var borderPen = new Pen(Color.FromArgb(140, Color.White), 1.5f))
        {
            g.DrawRoundedRectangle(borderPen, trackRect, 9);
        }

        if (isiLebar > 8)
        {
            Color hpColor = rasioSisa > 0.55
                ? Color.FromArgb(239, 68, 68)
                : rasioSisa > 0.25
                    ? Color.FromArgb(245, 158, 11)
                    : Color.FromArgb(220, 38, 38);
            using var hpBrush = new SolidBrush(hpColor);
            g.FillRoundedRectangle(hpBrush, new Rectangle(x + 2, barY + 2, isiLebar, 14), 7);
        }
    }

    private void GambarSerangan(Graphics g, int startX, int startY, int targetX, int targetY, int panelWidth)
    {
        double t = _progresAnimasi;
        double travelT = _seranganBerhasil
            ? Math.Min(1.0, t / 0.62)
            : (t < 0.48 ? t / 0.48 : 1.0 - ((t - 0.48) / 0.52));

        Color warnaBola = _seranganBerhasil
            ? Color.FromArgb(52, 211, 153)
            : Color.FromArgb(251, 146, 60);

        for (int i = 3; i >= 1; i--)
        {
            double tailT = Math.Max(0.0, travelT - (i * 0.06));
            int tx = (int)(startX + (targetX - startX) * tailT);
            int ty = (int)(startY + Math.Sin(tailT * Math.PI) * -30);
            int r = 14 - (i * 3);
            using var tailBrush = new SolidBrush(Color.FromArgb(130 - (i * 30), warnaBola));
            g.FillEllipse(tailBrush, tx - r, ty - r, r * 2, r * 2);
        }

        int curX = (int)(startX + (targetX - startX) * travelT);
        int curY = (int)(startY + Math.Sin(travelT * Math.PI) * -30);

        using (var glowBrush = new SolidBrush(Color.FromArgb(120, warnaBola)))
        {
            g.FillEllipse(glowBrush, curX - 18, curY - 18, 36, 36);
        }
        using (var coreBrush = new SolidBrush(Color.White))
        {
            g.FillEllipse(coreBrush, curX - 9, curY - 9, 18, 18);
        }

        if (_seranganBerhasil && t >= 0.58)
        {
            double burst = (t - 0.58) / 0.42;
            int radius = (int)(burst * 48);
            int alpha = Math.Clamp((int)(255 * (1.0 - burst)), 0, 255);

            using var wavePen = new Pen(Color.FromArgb(alpha, _tema.WarnaAksen), 3);
            g.DrawEllipse(wavePen, targetX - radius, targetY - radius, radius * 2, radius * 2);

            using var burstPen = new Pen(Color.FromArgb(alpha, 250, 204, 21), 3);
            for (int a = 0; a < 10; a++)
            {
                double rad = a * Math.PI / 5.0;
                int px = targetX + (int)(Math.Cos(rad) * radius);
                int py = targetY + (int)(Math.Sin(rad) * radius);
                g.DrawLine(burstPen, targetX, targetY, px, py);
            }
        }

        if (!string.IsNullOrWhiteSpace(_teksMelayang))
        {
            using var floatFont = UiSkala.FontLogis(15.5F, FontStyle.Bold);
            Color warnaTeks = _seranganBerhasil
                ? Color.FromArgb(167, 243, 208)
                : Color.FromArgb(253, 230, 138);
            using var floatBrush = new SolidBrush(warnaTeks);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap };
            var rectTeks = new RectangleF(Math.Max(180, panelWidth / 2f - 140), 14 + (float)((1.0 - t) * 14), 280, 34);
            g.DrawString(_teksMelayang, floatFont, floatBrush, rectTeks, sf);
        }
    }
}
