using System.Text.Json;
using Logika;
using Logika.Exceptions;

namespace Aplikasi.Services;

/// <summary>
/// Implementasi <see cref="IPenyimpanan"/> berbasis berkas JSON di folder %AppData%\&lt;namaAplikasi&gt;\progres.json.
/// Data tersimpan lokal di komputer pengguna tanpa dikirim ke jaringan.
/// </summary>
public sealed class PenyimpananJson : IPenyimpanan
{
    private readonly string _jalur;
    private readonly Dictionary<string, string> _data;

    public string JalurBerkas => _jalur;
    public string? KesalahanTerakhir { get; private set; }

    public PenyimpananJson(string namaAplikasi)
    {
        if (string.IsNullOrWhiteSpace(namaAplikasi))
            throw new ArgumentException("Nama aplikasi tidak boleh kosong.", nameof(namaAplikasi));

        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            namaAplikasi.Trim());
        Directory.CreateDirectory(folder);
        _jalur = Path.Combine(folder, "progres.json");
        _data = BacaBerkas();
    }

    public string? Muat(string kunci)
    {
        if (string.IsNullOrWhiteSpace(kunci))
            throw new ArgumentException("Kunci penyimpanan tidak boleh kosong.", nameof(kunci));

        if (!string.IsNullOrEmpty(KesalahanTerakhir))
        {
            string pesan = KesalahanTerakhir;
            KesalahanTerakhir = null;
            throw new ProgresRusakException(pesan, kunci);
        }

        return _data.TryGetValue(kunci, out var nilai) ? nilai : null;
    }

    public void Simpan(string kunci, string nilai)
    {
        if (string.IsNullOrWhiteSpace(kunci))
            throw new ArgumentException("Kunci penyimpanan tidak boleh kosong.", nameof(kunci));

        _data[kunci] = nilai ?? string.Empty;
        try
        {
            string json = JsonSerializer.Serialize(_data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_jalur, json);
            KesalahanTerakhir = null;
        }
        catch (IOException ex)
        {
            KesalahanTerakhir = $"Gagal menulis progres ke berkas lokal: {ex.Message}";
        }
    }

    private Dictionary<string, string> BacaBerkas()
    {
        if (!File.Exists(_jalur))
            return new Dictionary<string, string>();

        try
        {
            string isi = File.ReadAllText(_jalur);
            if (string.IsNullOrWhiteSpace(isi))
            {
                KesalahanTerakhir = "Berkas progres.json kosong.";
                return new Dictionary<string, string>();
            }

            return JsonSerializer.Deserialize<Dictionary<string, string>>(isi)
                ?? throw new JsonException("Hasil deserialisasi null.");
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            KesalahanTerakhir = $"Berkas progres.json rusak atau tidak dapat dibaca ({ex.Message}).";
            return new Dictionary<string, string>();
        }
    }
}
