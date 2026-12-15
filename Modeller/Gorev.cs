using GorevTakip.Hatalar;                                   // GecersizIslemException için

namespace GorevTakip.Modeller;

public class Gorev : IsKalemi                               // ": IsKalemi" = Gorev, IsKalemi'nden MİRAS alır (KALITIM). Id, Baslik, Durum... hepsi otomatik geldi
{
    private int _oncelik;                                   // Hoca: ek alan Oncelik (1 düşük, 2 orta, 3 yüksek)

    public Gorev(string baslik, string aciklama, int oncelik, DateTime? olusturmaTarihi = null)
        : base(baslik, aciklama, olusturmaTarihi)           // base(...) = önce üst sınıfın (IsKalemi) constructor'ını çalıştır. Başlık kontrolü, Id verme orada yapılır
    {
        Oncelik = oncelik;                                  // Sonra Gorev'e özel alanı ata (property üzerinden → kontrol çalışır)
    }

    public int Oncelik
    {
        get { return _oncelik; }
        set
        {
            if (value < 1 || value > 3)                     // 1'den küçük VEYA 3'ten büyükse geçersiz
                throw new GecersizIslemException("Öncelik 1 (düşük), 2 (orta) veya 3 (yüksek) olmalıdır.");

            _oncelik = value;
        }
    }

    public string OncelikAdi                                // Ekranda 3 yerine "Yüksek" yazdırmak için
    {
        get
        {
            if (_oncelik == 3) return "Yüksek";
            if (_oncelik == 2) return "Orta";
            return "Düşük";
        }
    }

    public override string TurAdi                           // override = üst sınıftaki abstract TurAdi'nin içini burada dolduruyoruz
    {
        get { return "Görev"; }
    }

    public override int TeslimSuresiGun()                   // ÇOK BİÇİMLİLİK: aynı metot, her alt sınıfta farklı çalışır
    {
        switch (Oncelik)                                    // switch = bir değere göre farklı yollara git (çoklu if gibi)
        {
            case 3: return 3;                               // Yüksek öncelik → 3 gün
            case 2: return 7;                               // Orta → 7 gün
            default: return 14;                             // default = yukarıdakilerin hiçbiri değilse → Düşük → 14 gün
        }
    }

    public override string ToString()
    {
        return base.ToString() + $" | Öncelik: {OncelikAdi}";   // base.ToString() = IsKalemi'nin yazdığı kısmı al, SONUNA öncelik bilgisini ekle
    }
}
