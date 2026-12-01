using System.Text.Json;
using Logika.Exceptions;
using Logika.Konten;
using Logika.Model;
using Logika.Penilaian;

namespace Logika.Sesi;

/// <summary>
/// Pengatur utama alur permainan, progres 4 dunia, penilaian polimorfik, dan penyimpanan lokal.
/// </summary>
public sealed class SesiBelajar
{
    public const string KunciProgres = "menara_alkemis.progres";

    private readonly IPenyimpanan _penyimpanan;
    private readonly IPenilaiSkor _penilaiSkor;
    private readonly List<Dunia> _daftarDunia;
    private DataProgres _progres;
    private int _kedalamanTransaksi;
    private string? _alasanTransaksiTertunda;

    public IReadOnlyList<Dunia> DaftarDunia => _daftarDunia.AsReadOnly();
    public int IndeksDuniaAktif { get; private set; }
    public int IndeksTantanganAktif { get; private set; }
    public Dunia DuniaAktif => _daftarDunia[IndeksDuniaAktif];
    public Tantangan TantanganAktif => DuniaAktif.DaftarTantangan[IndeksTantanganAktif];
    public int TotalSkor => _progres.TotalSkor;
    public int TotalTantanganSelesai => _progres.DaftarProgresDunia.Sum(d => d.JumlahSelesai);
    public int TotalSemuaTantangan => _daftarDunia.Sum(d => d.DaftarTantangan.Count);
    public int PercobaanSalahPadaTantanganIni { get; private set; }
    public bool ApakahDuniaAktifSelesai => _progres.DaftarProgresDunia[IndeksDuniaAktif].BosTerkalahkan;
    public string? PeringatanPemulihanProgres { get; private set; }
    public bool SedangMemuat { get; private set; }

    public event EventHandler<ProgresBerubahEventArgs>? ProgresBerubah;

    public SesiBelajar(IPenyimpanan penyimpanan)
        : this(penyimpanan, PabrikDunia.BuatSemuaDunia(), new PenilaiSkorStandar())
    {
    }

    public SesiBelajar(IPenyimpanan penyimpanan, IReadOnlyList<Dunia> daftarDunia)
        : this(penyimpanan, daftarDunia, new PenilaiSkorStandar())
    {
    }

    public SesiBelajar(IPenyimpanan penyimpanan, IReadOnlyList<Dunia> daftarDunia, IPenilaiSkor penilaiSkor)
    {
        _penyimpanan = penyimpanan ?? throw new ArgumentNullException(nameof(penyimpanan));
        _penilaiSkor = penilaiSkor ?? throw new ArgumentNullException(nameof(penilaiSkor));
        ArgumentNullException.ThrowIfNull(daftarDunia);

        _daftarDunia = daftarDunia.ToList();
        if (_daftarDunia.Count == 0)
            throw new KontenSoalException("Sesi belajar minimal harus memiliki satu dunia.");

        _progres = BuatProgresAwal(_daftarDunia);
        MuatProgres();
    }

    public bool ApakahDuniaTerbuka(int indeksDunia)
    {
        ValidasiIndeksDunia(indeksDunia);
        return _progres.DaftarProgresDunia[indeksDunia].Terbuka;
    }

    public bool ApakahBosTerkalahkan(int indeksDunia)
    {
        ValidasiIndeksDunia(indeksDunia);
        return _progres.DaftarProgresDunia[indeksDunia].BosTerkalahkan;
    }

    public int JumlahTantanganSelesai(int indeksDunia)
    {
        ValidasiIndeksDunia(indeksDunia);
        return _progres.DaftarProgresDunia[indeksDunia].JumlahSelesai;
    }

    public int BintangDunia(int indeksDunia)
    {
        ValidasiIndeksDunia(indeksDunia);
        return _progres.DaftarProgresDunia[indeksDunia].BintangTerbaik;
    }

    public int SkorDunia(int indeksDunia)
    {
        ValidasiIndeksDunia(indeksDunia);
        return _progres.DaftarProgresDunia[indeksDunia].SkorTerbaik;
    }

    public void PilihDunia(int indeksDunia)
    {
        ValidasiIndeksDunia(indeksDunia);
        var progresDunia = _progres.DaftarProgresDunia[indeksDunia];
        if (!progresDunia.Terbuka)
            throw new InvalidOperationException($"Dunia {_daftarDunia[indeksDunia].Nama} masih terkunci. Kalahkan bos dunia sebelumnya terlebih dahulu.");

        using (MulaiTransaksi("PilihDunia"))
        {
            IndeksDuniaAktif = indeksDunia;
            _progres.DuniaTerakhirDipilih = indeksDunia;
            PercobaanSalahPadaTantanganIni = 0;

            var dunia = _daftarDunia[indeksDunia];
            int indeksBerikut = -1;
            for (int i = 0; i < dunia.DaftarTantangan.Count; i++)
            {
                if (!progresDunia.IdTantanganSelesai.Contains(dunia.DaftarTantangan[i].Id))
                {
                    indeksBerikut = i;
                    break;
                }
            }

            IndeksTantanganAktif = indeksBerikut >= 0 ? indeksBerikut : 0;
            SimpanProgres();
        }
    }

    public HasilPemeriksaan KirimJawaban(JawabanTantangan jawaban)
    {
        ArgumentNullException.ThrowIfNull(jawaban);

        Tantangan tantangan = TantanganAktif;
        HasilPemeriksaan hasil = tantangan.Evaluasi(jawaban, PercobaanSalahPadaTantanganIni);
        var progresDunia = _progres.DaftarProgresDunia[IndeksDuniaAktif];

        if (!hasil.Benar)
        {
            PercobaanSalahPadaTantanganIni++;
            progresDunia.TotalKesalahanSesi++;
            SimpanProgres();
            return hasil;
        }

        int poin = _penilaiSkor.HitungPoin(tantangan, PercobaanSalahPadaTantanganIni);
        bool bosKalahSekarang = false;

        using (MulaiTransaksi("JawabanBenar"))
        {
            bool baruPertamaKali = !progresDunia.IdTantanganSelesai.Contains(tantangan.Id);
            if (baruPertamaKali)
            {
                progresDunia.IdTantanganSelesai.Add(tantangan.Id);
                progresDunia.JumlahSelesai = progresDunia.IdTantanganSelesai.Count;
                progresDunia.SkorTerbaik += poin;
                _progres.TotalSkor += poin;
            }

            bool rondeTerakhir = IndeksTantanganAktif == DuniaAktif.DaftarTantangan.Count - 1;
            bool semuaBosSelesai = DuniaAktif.DaftarTantanganBos.All(b => progresDunia.IdTantanganSelesai.Contains(b.Id));
            bosKalahSekarang = tantangan.ApakahBos && rondeTerakhir && semuaBosSelesai;

            if (bosKalahSekarang)
            {
                progresDunia.BosTerkalahkan = true;
                int bintang = _penilaiSkor.HitungBintang(DuniaAktif.DaftarTantangan.Count, progresDunia.TotalKesalahanSesi);
                progresDunia.BintangTerbaik = Math.Max(progresDunia.BintangTerbaik, bintang);

                if (IndeksDuniaAktif + 1 < _daftarDunia.Count)
                    _progres.DaftarProgresDunia[IndeksDuniaAktif + 1].Terbuka = true;
            }

            PercobaanSalahPadaTantanganIni = 0;
            SimpanProgres();
        }

        return hasil.DenganPoinDanStatusBos(poin, bosKalahSekarang);
    }

    public bool LanjutTantangan()
    {
        if (IndeksTantanganAktif + 1 < DuniaAktif.DaftarTantangan.Count)
        {
            IndeksTantanganAktif++;
            PercobaanSalahPadaTantanganIni = 0;
            PicuProgresBerubah("LanjutTantangan");
            return true;
        }

        return false;
    }

    public void UlangiDuniaAktif()
    {
        using (MulaiTransaksi("UlangiDunia"))
        {
            IndeksTantanganAktif = 0;
            PercobaanSalahPadaTantanganIni = 0;
            _progres.DaftarProgresDunia[IndeksDuniaAktif].TotalKesalahanSesi = 0;
            SimpanProgres();
        }
    }

    public void ResetSemuaProgres()
    {
        using (MulaiTransaksi("ResetProgres"))
        {
            _progres = BuatProgresAwal(_daftarDunia);
            IndeksDuniaAktif = 0;
            IndeksTantanganAktif = 0;
            PercobaanSalahPadaTantanganIni = 0;
            PeringatanPemulihanProgres = null;
            SimpanProgres();
        }
    }

    public static DataProgres ParseProgresStrict(string json, int jumlahDunia)
    {
        if (string.IsNullOrWhiteSpace(json))
            throw new ProgresRusakException("Berkas progres kosong.", KunciProgres);

        DataProgres? terurai;
        try
        {
            terurai = JsonSerializer.Deserialize<DataProgres>(json);
        }
        catch (JsonException ex)
        {
            throw new ProgresRusakException("Format JSON progres tidak dapat dibaca.", ex, KunciProgres);
        }

        if (terurai is null ||
            terurai.VersiFormat <= 0 ||
            terurai.TotalSkor < 0 ||
            terurai.DaftarProgresDunia is null ||
            terurai.DaftarProgresDunia.Count != jumlahDunia)
        {
            throw new ProgresRusakException("Struktur data progres tidak sesuai dengan daftar dunia saat ini.", KunciProgres);
        }

        foreach (var d in terurai.DaftarProgresDunia)
        {
            if (d is null || d.NomorDunia <= 0 || d.JumlahSelesai < 0 || d.SkorTerbaik < 0 || d.BintangTerbaik < 0 || d.BintangTerbaik > 3)
                throw new ProgresRusakException("Terdapat nilai progres dunia yang tidak valid.", KunciProgres);

            d.IdTantanganSelesai ??= new List<string>();
        }

        if (terurai.DaftarProgresDunia.Count > 0)
            terurai.DaftarProgresDunia[0].Terbuka = true;

        return terurai;
    }

    private void MuatProgres()
    {
        SedangMemuat = true;
        try
        {
            string? mentah = _penyimpanan.Muat(KunciProgres);
            if (string.IsNullOrWhiteSpace(mentah))
            {
                _progres = BuatProgresAwal(_daftarDunia);
                return;
            }

            _progres = ParseProgresStrict(mentah, _daftarDunia.Count);
            int indeksTersimpan = Math.Clamp(_progres.DuniaTerakhirDipilih, 0, _daftarDunia.Count - 1);
            IndeksDuniaAktif = _progres.DaftarProgresDunia[indeksTersimpan].Terbuka ? indeksTersimpan : 0;
            IndeksTantanganAktif = 0;
        }
        catch (ProgresRusakException ex)
        {
            PeringatanPemulihanProgres = $"Data progres lama tidak valid ({ex.Message}) dan telah dipulihkan ke kondisi awal.";
            _progres = BuatProgresAwal(_daftarDunia);
            IndeksDuniaAktif = 0;
            IndeksTantanganAktif = 0;
            SimpanProgres();
        }
        finally
        {
            SedangMemuat = false;
        }
    }

    private void SimpanProgres()
    {
        string json = JsonSerializer.Serialize(_progres);
        _penyimpanan.Simpan(KunciProgres, json);
    }

    private PenjagaTransaksiProgres MulaiTransaksi(string alasan)
    {
        _kedalamanTransaksi++;
        _alasanTransaksiTertunda = alasan;
        return new PenjagaTransaksiProgres(() =>
        {
            _kedalamanTransaksi--;
            if (_kedalamanTransaksi == 0 && _alasanTransaksiTertunda is not null)
            {
                string alasanAkhir = _alasanTransaksiTertunda;
                _alasanTransaksiTertunda = null;
                PicuProgresBerubah(alasanAkhir);
            }
        });
    }

    private void PicuProgresBerubah(string alasan)
    {
        if (_kedalamanTransaksi > 0)
        {
            _alasanTransaksiTertunda = alasan;
            return;
        }

        ProgresBerubah?.Invoke(
            this,
            new ProgresBerubahEventArgs(
                alasan,
                TotalSkor,
                IndeksDuniaAktif,
                IndeksTantanganAktif,
                ApakahDuniaAktifSelesai));
    }

    private void ValidasiIndeksDunia(int indeksDunia)
    {
        if (indeksDunia < 0 || indeksDunia >= _daftarDunia.Count)
            throw new ArgumentOutOfRangeException(nameof(indeksDunia), "Indeks dunia berada di luar jangkauan.");
    }

    private static DataProgres BuatProgresAwal(IReadOnlyList<Dunia> daftarDunia)
    {
        var data = new DataProgres
        {
            VersiFormat = 1,
            TotalSkor = 0,
            DuniaTerakhirDipilih = 0,
            DaftarProgresDunia = new List<ProgresDunia>()
        };

        for (int i = 0; i < daftarDunia.Count; i++)
        {
            data.DaftarProgresDunia.Add(new ProgresDunia
            {
                NomorDunia = daftarDunia[i].Nomor,
                Terbuka = i == 0,
                BosTerkalahkan = false,
                JumlahSelesai = 0,
                SkorTerbaik = 0,
                BintangTerbaik = 0,
                TotalKesalahanSesi = 0,
                IdTantanganSelesai = new List<string>()
            });
        }

        return data;
    }
}
