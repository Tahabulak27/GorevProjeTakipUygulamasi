using GorevTakip.Hatalar;

namespace GorevTakip.Modeller;

public class Arastirma : IsKalemi                           // 3. alt sınıf. Hoca: "3 alt sınıf" şartı tamam
{
    private string _konu = "";                              // Hoca: ek alan Konu

    public Arastirma(string baslik, string aciklama, string konu, DateTime? olusturmaTarihi = null)
        : base(baslik, aciklama, olusturmaTarihi)
    {
        Konu = konu;                                        // Property üzerinden → boşluk kontrolü çalışır
    }

    public string Konu
    {
        get { return _konu; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("Araştırma konusu boş olamaz.");

            _konu = value.Trim();
        }
    }

    public override string TurAdi
    {
        get { return "Araştırma"; }
    }

    public override int TeslimSuresiGun()                   // Hoca: araştırma her zaman 14 gün
    {
        return 14;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Konu: {Konu}";
    }
}
