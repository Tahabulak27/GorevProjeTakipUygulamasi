using GorevTakip.Arayuzler;
using GorevTakip.Hatalar;
namespace GorevTakip.Modeller;
public class Calisan : IAranabilir
{
    private static int _sayac = 0;
    private  readonly int _id;
    private string _adSoyad = "";
    private string _unvan = "";
    private readonly List<IsKalemi> _isler = new List<IsKalemi>();

    public Calisan(string adSoyad, string unvan)
    {
    AdSoyad = adSoyad;
    Unvan = unvan;
    _sayac++;
    _id = _sayac;

    }
    public int Id
    {
        get
        {
            return _id;
        }
    }
    public string AdSoyad
    {
        get{return _adSoyad;}
        set
        {
            if(string.IsNullOrWhiteSpace(value))
            throw new GecersizIslemException("Ad Soyad boş olamaz");
            _adSoyad = value.Trim();
        }
    }
    public string Unvan
    {
        get{return _unvan;}
        set
        {
            if(string.IsNullOrWhiteSpace(value))
            throw new GecersizIslemException("Unvan boş olamaz");
            _unvan = value.Trim();
        }
    }
    public IReadOnlyList<IsKalemi> Isler
    {
        get { return _isler.AsReadOnly(); }
    }
    public int AktifIsSayisi
    {
        get
        {
            int sayi = 0;
            foreach (IsKalemi isKalemi in _isler)
            {
                if (isKalemi.Durum != IsDurumu.Tamamlandi)
                    sayi++;
            }
            return sayi;
        }
    }
    internal void IsEkle(IsKalemi isKalemi)
    {
        _isler.Add(isKalemi);
    }
    internal void IsCikar(IsKalemi isKalemi)
    {
        _isler.Remove(isKalemi);
    }
    public bool Eslesir(string metin)
    {
        if(string.IsNullOrWhiteSpace(metin))
        return false;
        return AdSoyad.Contains(metin,StringComparison.CurrentCultureIgnoreCase) || 
        Unvan.Contains(metin,StringComparison.CurrentCultureIgnoreCase);
    }
    public override string ToString()
    {
        return $"[{Id}] {AdSoyad} - {Unvan} (Aktif iş: {AktifIsSayisi})";
    }
}
