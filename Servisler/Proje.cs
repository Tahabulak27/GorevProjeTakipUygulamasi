using GorevTakip.Arayuzler;
using GorevTakip.Hatalar;
using GorevTakip.Modeller;
namespace GorevTakip.Servisler;
public class Proje
{
    private const int MaksimumAktifIs = 5;
    private string _ad = "";
    private readonly List<Calisan> _calisanlar = new List<Calisan>();
    private readonly List<IsKalemi> _isKalemleri = new List<IsKalemi>();
    public Proje(string ad)
    {
        Ad = ad;
    }
    public string Ad
    {
        get{return _ad;}
        set
        {
            if(string.IsNullOrWhiteSpace(value))
            throw new GecersizIslemException("Proje adı boş olamaz.");
            _ad = value.Trim();
        }
    }
    public IReadOnlyList<Calisan> Calisanlar
    {
        get {return _calisanlar.AsReadOnly();}
    }
    public IReadOnlyList<IsKalemi> IsKalemleri
    {
        get {return _isKalemleri.AsReadOnly();}
    }
    public Calisan CalisanEkle(string adsoyad, string unvan)
    {
        Calisan yeniCalisan = new Calisan(adsoyad, unvan);
        _calisanlar.Add(yeniCalisan);
        return yeniCalisan;
    }
    public void IsKalemiEkle(IsKalemi isKalemi)
    {
        if(isKalemi== null)
        throw new GecersizIslemException("Eklenecek iş kalemi boş olamaz.");
        if(_isKalemleri.Contains(isKalemi))
        throw new GecersizIslemException("Bu iş kalemi zaten projede var.");
        _isKalemleri.Add(isKalemi);
    }
    public Gorev GorevEkle(string baslik, string aciklama, int oncelik, DateTime? olusturmaTarihi = null)
    {
        Gorev gorev = new Gorev(baslik,aciklama,oncelik,olusturmaTarihi);
        IsKalemiEkle(gorev);
        return gorev;
    }
    public HataKaydi HataKaydiEkle(string baslik,string aciklama,bool kritikMi, DateTime? olusturmaTarihi = null)
    {
      HataKaydi hata = new HataKaydi(baslik,aciklama,kritikMi,olusturmaTarihi);
      IsKalemiEkle(hata);
      return hata;  
    }
    public Arastirma ArastirmaEkle(string baslik,string aciklama,string konu, DateTime? olusturmaTarihi= null)
    {
        Arastirma arastirma = new Arastirma(baslik,aciklama,konu,olusturmaTarihi);
        IsKalemiEkle(arastirma);
        return arastirma;
    }
    public Calisan CalisanBul(int id)
    {
        foreach(Calisan calisan in _calisanlar)
        {
            if(calisan.Id == id)
            return calisan;
        }
        throw new GecersizIslemException($"{id} numaralı çalışan bulunamadı.");
    }
    public IsKalemi IsKalemiBul(int id)
    {
        foreach(IsKalemi isKalemi in _isKalemleri)
        {
            if(isKalemi.Id == id)
            return isKalemi;
        }
        throw new GecersizIslemException($"{id} numaralı iş kalemi bulunamadı.");
    }
    public List<IAranabilir> Ara(string metin)
    {
        if(string.IsNullOrWhiteSpace(metin))
        throw new GecersizIslemException("Aranacak metin boş olamaz.");
        List<IAranabilir> sonuclar = new List<IAranabilir>();
        foreach (Calisan calisan in _calisanlar)
        {
            if (calisan.Eslesir(metin))
            {
                sonuclar.Add(calisan);
            }
        }
        foreach (IsKalemi isKalemi in _isKalemleri)
        {
            if(isKalemi.Eslesir(metin))
            {
                sonuclar.Add(isKalemi);
            }
        }
        return sonuclar;
    } 
    public void Ata(int isId,int calisanId)
    {
        IsKalemi isKalemi = IsKalemiBul(isId);
        Calisan calisan = CalisanBul(calisanId);
        if(isKalemi.Durum == IsDurumu.Tamamlandi)
        throw new GecersizIslemException("Tamamlanmış bir iş yeniden atanamaz.");
        if(isKalemi.AtananCalisan == calisan)
        throw new GecersizIslemException($"Bu iş zaten {calisan.AdSoyad} adlı çalışana atanmış.");
        if(calisan.AktifIsSayisi >= MaksimumAktifIs)
        throw new GecersizIslemException($"{calisan.AdSoyad} adlı çalışanın zaten {MaksimumAktifIs} tamamlanmamış işi var. Yeni iş atanamaz.");
        isKalemi.CalisanaAta(calisan);
    }
    public void Tamamla(int isId)
    {
        IsKalemi isKalemi = IsKalemiBul(isId);
        if (isKalemi.Durum == IsDurumu.Tamamlandi)
        throw new GecersizIslemException("Bu iş zaten tamamlanmış.");
        if (isKalemi.AtananCalisan == null)
        throw new GecersizIslemException("Atanmamış bir iş tamamlanamaz. Önce bir çalışana atayın.");
        isKalemi.Tamamla();
    }
    public List<IsKalemi> GecikenleriGetir()
    {
        List<IsKalemi> gecikenler = new List<IsKalemi>();
        foreach(IsKalemi isKalemi in _isKalemleri)
        {
            if(isKalemi.GeciktiMi())
            gecikenler.Add(isKalemi);
        }
        return gecikenler;
    }
    public void OrnekVerilerYukle()
    {
        DateTime bugun = DateTime.Now;
        Calisan Taha = CalisanEkle("Taha Bulak", "Backend Geliştirici");
        Calisan Rana = CalisanEkle("Rana Yeter", "Frontend Geliştirici");
        Calisan Sefa = CalisanEkle("Sefa Özdemir", "Test Uzmanı");
        Calisan Didem = CalisanEkle("Didem Çogalan", "UI/UX Tasarımcısı");
        CalisanEkle("Mehmet Erdogan", "Proje Yönetici");
        Gorev girisEkrani = GorevEkle("Kullanıcı giriş Ekranı","E-posta ve şifre iler giriş.",3,bugun.AddDays(-5));
        Gorev hesapOzeti = GorevEkle("Hesap özeti sayfasi", "Bakiye ve son işlemler listesi",2);
        GorevEkle("Profil fotoğrafı yükleme", "Kullanıcı profil resmi seçebilsin", 1, bugun.AddDays(-3));
        Gorev ikonTasarimi = GorevEkle("Uygulama ikon Tasarimi","Magaza için ikon seti",2,bugun.AddDays(-10));
        HataKaydi ciftKayit = HataKaydiEkle("Para transferinde çift kayıt", "Transfer iki kez işleniyor", true, bugun.AddDays(-2));
        HataKaydi sifreMaili = HataKaydiEkle("Şifre sıfırlama e-postası gitmiyor", "Mail sunucusu hatası", false, bugun.AddDays(-6));
        HataKaydiEkle("Karanlık modda yazılar okunmuyor", "Renk kontrastı düşük", false);
        ArastirmaEkle("Bulut sağlayıcı seçimi", "Maliyet ve performans karşılaştırması", "Azure - AWS - Google Cloud", bugun.AddDays(-20));
        Arastirma biyometrik = ArastirmaEkle("Biyometrik giriş", "Parmak izi ve yüz tanıma", "Mobil güvenlik", bugun.AddDays(-2));
        Ata(girisEkrani.Id, Rana.Id);
        Ata(hesapOzeti.Id, Rana.Id);
        Ata(ikonTasarimi.Id, Didem.Id);
        Ata(ciftKayit.Id, Taha.Id);
        Ata(biyometrik.Id, Taha.Id);
        Ata(sifreMaili.Id, Sefa.Id);
        Tamamla(sifreMaili.Id);
    }

}