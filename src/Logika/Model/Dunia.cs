using Logika.Exceptions;

namespace Logika.Model;

/// <summary>
/// Merepresentasikan satu dunia pembelajaran yang terdiri atas latihan dan tantangan bos beruntun di akhir.
/// </summary>
public sealed class Dunia
{
    private readonly List<Tantangan> _daftarTantangan;

    public int Nomor { get; }
    public string Kode { get; }
    public string Nama { get; }
    public string Tema { get; }
    public string NamaBos { get; }
    public string RingkasanMateri { get; }
    public IReadOnlyList<Tantangan> DaftarTantangan => _daftarTantangan.AsReadOnly();
    public int JumlahLatihan { get; }
    public int JumlahSoalBos => _daftarTantangan.Count - JumlahLatihan;
    public IReadOnlyList<Tantangan> DaftarTantanganBos => _daftarTantangan.Skip(JumlahLatihan).ToList().AsReadOnly();

    public Dunia(
        int nomor,
        string kode,
        string nama,
        string tema,
        string namaBos,
        string ringkasanMateri,
        IEnumerable<Tantangan> daftarTantangan)
    {
        if (nomor <= 0)
            throw new KontenSoalException("Nomor dunia harus lebih dari nol.", kode);
        if (string.IsNullOrWhiteSpace(kode))
            throw new KontenSoalException("Kode dunia tidak boleh kosong.");
        if (string.IsNullOrWhiteSpace(nama))
            throw new KontenSoalException("Nama dunia tidak boleh kosong.", kode);
        if (string.IsNullOrWhiteSpace(tema))
            throw new KontenSoalException("Tema dunia tidak boleh kosong.", kode);
        if (string.IsNullOrWhiteSpace(namaBos))
            throw new KontenSoalException("Nama bos dunia tidak boleh kosong.", kode);
        if (string.IsNullOrWhiteSpace(ringkasanMateri))
            throw new KontenSoalException("Ringkasan materi dunia tidak boleh kosong.", kode);

        ArgumentNullException.ThrowIfNull(daftarTantangan);
        _daftarTantangan = daftarTantangan.ToList();

        if (_daftarTantangan.Count < 2)
            throw new KontenSoalException(
                $"Dunia '{nama}' minimal harus memiliki 2 tantangan (latihan dan bos).",
                kode);

        int indeksBosPertama = _daftarTantangan.FindIndex(t => t.ApakahBos);
        if (indeksBosPertama <= 0 || !_daftarTantangan.Skip(indeksBosPertama).All(t => t.ApakahBos))
            throw new KontenSoalException(
                $"Dunia '{nama}' harus memiliki latihan di awal diikuti satu atau beberapa tantangan bos berurutan di akhir.",
                kode);

        Nomor = nomor;
        Kode = kode.Trim();
        Nama = nama.Trim();
        Tema = tema.Trim();
        NamaBos = namaBos.Trim();
        RingkasanMateri = ringkasanMateri.Trim();
        JumlahLatihan = indeksBosPertama;
    }

    public override string ToString() => $"Dunia {Nomor}: {Nama} (Bos: {NamaBos})";
}
