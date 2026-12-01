namespace Logika.Exceptions;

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
