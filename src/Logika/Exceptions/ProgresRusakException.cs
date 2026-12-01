namespace Logika.Exceptions;

public class ProgresRusakException : Exception
{
    public string? KunciData { get; }

    public ProgresRusakException()
    {
    }

    public ProgresRusakException(string pesan, string? kunciData = null)
        : base(pesan)
    {
        KunciData = kunciData;
    }

    public ProgresRusakException(string pesan, Exception innerException, string? kunciData = null)
        : base(pesan, innerException)
    {
        KunciData = kunciData;
    }
}
