namespace Logika.Sesi;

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
