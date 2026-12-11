using GorevTakip.Arayuzler;
using GorevTakip.Hatalar;
namespace GorevTakip.Modeller;

public abstract class IsKalemi : IAranabilir
{
    private static int _sayac = 0;
    private readonly int _id;
    private string _baslik = "";
    private string _aciklama = "";
    private readonly DateTime _olusturmaTarihi;
    private IsDurumu _durum;
    private Calisan? _atananCalisan;
    protected IsKalemi(string baslik, string aciklama, DateTime? olusturmaTarihi = null)
    {
        Baslik = baslik;
        Aciklama = aciklama;
        DateTime tarih = olusturmaTarihi ?? DateTime.Now;
        if (tarih > DateTime.Now)
            throw new GecersizIslemException("Oluşturma tarihi gelecekte olamaz.");
        _olusturmaTarihi = tarih;
        _durum = IsDurumu.Yapilacak;
        _atananCalisan = null;
        _sayac++;
        _id = _sayac;

    }
    public int Id
    {
        get { return _id; }
    }
    public string Baslik
    {
        get { return _baslik; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("Başlık Boş Olamaz.");
            _baslik = value.Trim();
        }
    }
    public string Aciklama
    {
        get { return _aciklama; }
        set { _aciklama = (value ?? "").Trim(); }
    }
    public DateTime OlusturmaTarihi
    {
        get { return _olusturmaTarihi; }
    }
    public IsDurumu Durum
    {
        get { return _durum; }
    }
    public Calisan? AtananCalisan
    {
        get { return _atananCalisan; }
    }
    public DateTime SonTarih
    {
        get { return OlusturmaTarihi.AddDays(TeslimSuresiGun()); }
    }
    public abstract string TurAdi { get; }
    public abstract int TeslimSuresiGun();
    public bool GeciktiMi()
    {
        return Durum != IsDurumu.Tamamlandi && DateTime.Today > SonTarih.Date;
    }
    public void CalisanaAta(Calisan calisan)
    {
        if (_atananCalisan != null)
            _atananCalisan.IsCikar(this);
        _atananCalisan = calisan;
        calisan.IsEkle(this);
        _durum = IsDurumu.DevamEdiyor;
    }
    public void Tamamla()
    {
        _durum = IsDurumu.Tamamlandi;               // Hoca: tamamlanınca Tamamlandi olur
    }
    public bool Eslesir(string metin)               // IAranabilir sözleşmesi. Başlıkta veya açıklamada geçiyor mu?
    {
        if (string.IsNullOrWhiteSpace(metin))
            return false;
        return Baslik.Contains(metin, StringComparison.CurrentCultureIgnoreCase)
            || Aciklama.Contains(metin, StringComparison.CurrentCultureIgnoreCase);
    }
    public override string ToString()               // Temel ToString. Alt sınıflar bunun SONUNA kendi bilgisini ekleyecek
    {
        string atanan = AtananCalisan == null ? "-" : AtananCalisan.AdSoyad;   // Kısa if: koşul ? doğruysa : yanlışsa. Atanan yoksa "-" yaz
        return $"[{Id}] {TurAdi} | {Baslik} | Durum: {Durum} | Son tarih: {SonTarih:dd.MM.yyyy} | Atanan: {atanan}";
    }                                               // {SonTarih:dd.MM.yyyy} → tarihi 11.12.2026 şeklinde yazar
}


