namespace Logika;

public interface IPenyimpanan
{

    string? Muat(string kunci);

    void Simpan(string kunci, string nilai);
}
