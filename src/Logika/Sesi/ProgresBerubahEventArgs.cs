namespace Logika.Sesi;

/// <summary>
/// Data argumen event ketika progres belajar pemain mengalami perubahan.
/// </summary>
public sealed class ProgresBerubahEventArgs : EventArgs
{
    public string Alasan { get; }
    public int TotalSkor { get; }
    public int IndeksDuniaAktif { get; }
    public int IndeksTantanganAktif { get; }
    public bool BosTerkalahkan { get; }

    public ProgresBerubahEventArgs(
        string alasan,
        int totalSkor,
        int indeksDuniaAktif,
        int indeksTantanganAktif,
        bool bosTerkalahkan)
    {
        Alasan = alasan ?? string.Empty;
        TotalSkor = totalSkor;
        IndeksDuniaAktif = indeksDuniaAktif;
        IndeksTantanganAktif = indeksTantanganAktif;
        BosTerkalahkan = bosTerkalahkan;
    }
}
