namespace Logika.Model;

/// <summary>
/// Struktur data progres pemain yang disimpan dan dimuat melalui <see cref="IPenyimpanan"/>.
/// </summary>
public sealed class DataProgres
{
    public int VersiFormat { get; set; } = 1;
    public int TotalSkor { get; set; }
    public int DuniaTerakhirDipilih { get; set; }
    public List<ProgresDunia> DaftarProgresDunia { get; set; } = new();
}

/// <summary>
/// Ringkasan capaian pemain pada satu dunia.
/// </summary>
public sealed class ProgresDunia
{
    public int NomorDunia { get; set; }
    public bool Terbuka { get; set; }
    public bool BosTerkalahkan { get; set; }
    public int JumlahSelesai { get; set; }
    public int SkorTerbaik { get; set; }
    public int BintangTerbaik { get; set; }
    public int TotalKesalahanSesi { get; set; }
    public List<string> IdTantanganSelesai { get; set; } = new();
}
