using System.Media;

namespace Aplikasi;

/// <summary>
/// Mengelola Timer animasi serangan sihir pada arena dan melepas resource saat form ditutup.
/// </summary>
public sealed class PengendaliAnimasi : IDisposable
{
    private readonly System.Windows.Forms.Timer _timer;
    private readonly PanelArenaSihir _arena;
    private double _progresAnimasi;
    private bool _sedangAnimasi;
    private bool _sudahDispose;

    public bool SuaraAktif { get; set; } = true;

    public PengendaliAnimasi(PanelArenaSihir arena)
    {
        _arena = arena ?? throw new ArgumentNullException(nameof(arena));
        _timer = new System.Windows.Forms.Timer { Interval = 25 };
        _timer.Tick += PadaDetakTimer;
    }

    public void MainkanSerangan(bool berhasil, string teksMelayang)
    {
        if (_sudahDispose)
            return;

        _progresAnimasi = 0.0;
        _sedangAnimasi = true;
        _arena.MulaiAnimasi(berhasil, teksMelayang);
        _timer.Start();

        PutarEfekSuara(berhasil);
    }

    public void Hentikan()
    {
        _sedangAnimasi = false;
        _timer.Stop();
        _arena.ResetAnimasi();
    }

    private void PadaDetakTimer(object? sender, EventArgs e)
    {
        if (!_sedangAnimasi)
        {
            _timer.Stop();
            return;
        }

        _progresAnimasi += 0.048;
        if (_progresAnimasi >= 1.0)
        {
            _sedangAnimasi = false;
            _timer.Stop();
            _arena.PerbaruiProgresAnimasi(1.0, selesai: true);
            return;
        }

        _arena.PerbaruiProgresAnimasi(_progresAnimasi, selesai: false);
    }

    private void PutarEfekSuara(bool berhasil)
    {
        if (!SuaraAktif)
            return;

        try
        {
            if (berhasil)
                SystemSounds.Asterisk.Play();
            else
                SystemSounds.Hand.Play();
        }
        catch (Exception ex) when (ex is InvalidOperationException or SystemException)
        {
            // Perangkat audio tidak tersedia: abaikan dengan aman agar permainan tetap berjalan.
        }
    }

    public void Dispose()
    {
        if (_sudahDispose)
            return;

        _sudahDispose = true;
        _timer.Stop();
        _timer.Tick -= PadaDetakTimer;
        _timer.Dispose();
    }
}
