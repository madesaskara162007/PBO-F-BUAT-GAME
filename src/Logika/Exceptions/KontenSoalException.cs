namespace Logika.Exceptions;

/// <summary>
/// Exception yang dilempar ketika definisi soal atau dunia pada konten pembelajaran tidak valid.
/// </summary>
public class KontenSoalException : Exception
{
    public string? KodeTantangan { get; }

    public KontenSoalException()
    {
    }

    public KontenSoalException(string pesan, string? kodeTantangan = null)
        : base(pesan)
    {
        KodeTantangan = kodeTantangan;
    }

    public KontenSoalException(string pesan, Exception innerException, string? kodeTantangan = null)
        : base(pesan, innerException)
    {
        KodeTantangan = kodeTantangan;
    }
}
