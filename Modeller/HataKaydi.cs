namespace GorevTakip.Modeller;

public class HataKaydi : IsKalemi                           // HataKaydi da IsKalemi'nden miras alır
{
    private bool _kritikMi;                                 // bool = sadece true (evet) / false (hayır). Hoca: ek alan KritikMi

    public HataKaydi(string baslik, string aciklama, bool kritikMi, DateTime? olusturmaTarihi = null)
        : base(baslik, aciklama, olusturmaTarihi)           // Önce IsKalemi'nin constructor'ı çalışır
    {
        _kritikMi = kritikMi;                               // bool'un yanlış bir değeri olamaz, kontrol gerekmez
    }

    public bool KritikMi
    {
        get { return _kritikMi; }
        set { _kritikMi = value; }
    }

    public override string TurAdi
    {
        get { return "Hata Kaydı"; }
    }

    public override int TeslimSuresiGun()                   // Hoca: kritikse 1, değilse 3 gün
    {
        if (KritikMi)                                       // KritikMi true ise
            return 1;
        return 3;                                           // değilse
    }

    public override string ToString()
    {
        string kritiklik = KritikMi ? "KRİTİK" : "Normal";  // Kısa if: koşul ? doğruysa : yanlışsa
        return base.ToString() + $" | {kritiklik}";
    }
}
