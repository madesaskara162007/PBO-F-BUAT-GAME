namespace Logika.Model;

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
