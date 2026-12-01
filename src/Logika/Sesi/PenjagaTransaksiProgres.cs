namespace Logika.Sesi;

/// <summary>
/// Penjaga transaksi progres berpola <see cref="IDisposable"/> untuk menahan pancaran event
/// hingga seluruh pembaruan status selesai dengan aman.
/// </summary>
public sealed class PenjagaTransaksiProgres : IDisposable
{
    private readonly Action _selesaikanTransaksi;
    private bool _sudahDilepas;

    internal PenjagaTransaksiProgres(Action selesaikanTransaksi)
    {
        _selesaikanTransaksi = selesaikanTransaksi ?? throw new ArgumentNullException(nameof(selesaikanTransaksi));
    }

    public void Dispose()
    {
        if (_sudahDilepas)
            return;

        _sudahDilepas = true;
        _selesaikanTransaksi();
    }
}
