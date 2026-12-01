namespace Logika.Model;

/// <summary>
/// Membawa data jawaban pemain secara seragam untuk seluruh jenis <see cref="Tantangan"/>.
/// </summary>
public sealed class JawabanTantangan
{
    public string? TeksIsian { get; }
    public IReadOnlyList<int> UrutanIndeksKartu { get; }

    private JawabanTantangan(string? teksIsian, IReadOnlyList<int> urutanIndeksKartu)
    {
        TeksIsian = teksIsian;
        UrutanIndeksKartu = urutanIndeksKartu;
    }

    public static JawabanTantangan DariIsian(string teks)
    {
        return new JawabanTantangan(teks ?? string.Empty, Array.Empty<int>());
    }

    public static JawabanTantangan DariUrutan(IEnumerable<int> urutanIndeks)
    {
        ArgumentNullException.ThrowIfNull(urutanIndeks);
        return new JawabanTantangan(null, urutanIndeks.ToArray().AsReadOnly());
    }
}
