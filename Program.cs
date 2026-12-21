using System.Text;
using GorevTakip.Arayuzler;
using GorevTakip.Hatalar;
using GorevTakip.Modeller;
using GorevTakip.Servisler;
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
Proje proje = new Proje("E-Ticaret Platformu");
proje.OrnekVerilerYukle();
bool devam = true;
while (devam)
{
    Console.Clear();
    BaslikYazdir(proje.Ad);
    MenuYazdir();
    Console.Write("\n  Seçiminiz: ");
    string? secim = Console.ReadLine()?.Trim();
    Console.WriteLine();
    try
    {
        switch (secim)
        {
            case "1":
            CalisanEkleEkrani(proje);
            break;
            case "2":
                IsKalemiEkleEkrani(proje);
                break;
            case "3":
                TumunuListeleEkrani(proje);
                break;
            case "4":
                AramaEkrani(proje);
                break;
            case "5":
                IsAtaEkrani(proje);
                break;
            case "6":
                IsTamamlaEkrani(proje);
                break;
            case "7":
                GecikenlerRaporuEkrani(proje);
                break;
            case "0":
                devam = false;                                  // Döngüden çık
                BilgiYazdir("Programdan çıkılıyor. Görüşmek üzere!");
                break;
            default:
                HataYazdir("Geçersiz seçim! Lütfen 0 ile 7 arasında bir sayı girin.");
                break;
        }
    }
    catch(GecersizIslemException hata)
    {
        HataYazdir("Hata :"+hata.Message);
    }
    catch(Exception hata)
    {
        HataYazdir("Beklenmeyen bir hata oluştu:" + hata.Message);
    }
    if (devam)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\n Devam etmek için bir tuşa basın...");
        Console.ResetColor();
        Console.ReadKey(true);
    }
}
static void BaslikYazdir(string projeAdi)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
    Console.WriteLine("║           GÖREV VE PROJE TAKİP UYGULAMASI                ║");
    Console.WriteLine($"║  Proje: {projeAdi,-48} ║");                   // -48 = sola yasla, 48 karaktere tamamla (çerçeve kaymasın)
    Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
    Console.ResetColor();
}
static void MenuYazdir()
{
    Console.WriteLine("  [1] Çalışan ekle");
    Console.WriteLine("  [2] İş kalemi ekle  (Görev / Hata Kaydı / Araştırma)");
    Console.WriteLine("  [3] Tümünü listele");
    Console.WriteLine("  [4] Ara");
    Console.WriteLine("  [5] İş ata");
    Console.WriteLine("  [6] İş tamamla");
    Console.WriteLine("  [7] Rapor (geciken işler)");
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine("  [0] Çıkış");
    Console.ResetColor();
    Console.WriteLine("────────────────────────────────────────────────────────────");
}
static void CalisanEkleEkrani(Proje proje)
{
    BolumBasligi("YENİ ÇALIŞAN EKLE");
    string adSoyad = MetinOku("Ad Soyad: ");
    string unvan = MetinOku("Unvan: "); 
    Calisan eklenen = proje.CalisanEkle(adSoyad,unvan);
    BasariYazdir($"Çalışan eklendi: {eklenen}");
}
static void IsKalemiEkleEkrani(Proje proje)
{
    BolumBasligi("YENİ İŞ KALEMİ EKLE");
    Console.WriteLine("  Tür seçin:  [1] Görev   [2] Hata Kaydı   [3] Araştırma");
    string tur = MetinOku("Tür (1-3): ");
    if(tur !="1" && tur != "2" && tur !="3")
    throw new GecersizIslemException("Yanlış seçim yaptınız. Lütfen 1, 2 veya 3 girmelisiniz.");
    string baslik = MetinOku("Başlık: ");
    string aciklama = MetinOku("Açıklama (isteğe bağlı): ");
    if(tur == "1")
    {
        int oncelik = SayiOku("Öncelik (1: Düşük, 2: Orta, 3: Yüksek): ");
        Gorev eklenen = proje.GorevEkle(baslik,aciklama,oncelik);
        BasariYazdir($"Görev eklendi: {eklenen}");
    }
    else if(tur == "2")
    {
        Console.Write("  Kritik mi? (E/H): ");
        string? cevap = Console.ReadLine()?.Trim().ToUpper();
        if(cevap != "E" && cevap != "H")
        throw new GecersizIslemException("Lütfen sadece E (Evet) veya H (Hayır) girin.");
        bool kritikMi = (cevap == "E");                         
        HataKaydi eklenen = proje.HataKaydiEkle(baslik, aciklama, kritikMi);
        BasariYazdir($"Hata kaydı eklendi: {eklenen}");
    }
    else
    {
        string konu = MetinOku("Araştırma konusu: ");
        Arastirma eklenen = proje.ArastirmaEkle(baslik, aciklama, konu);
        BasariYazdir($"Araştırma eklendi: {eklenen}");
    }
}
static void TumunuListeleEkrani(Proje proje)
{
    BolumBasligi($"ÇALIŞANLAR ({proje.Calisanlar.Count})");
    if (proje.Calisanlar.Count == 0)
        BilgiYazdir("Henüz çalışan eklenmemiş.");
    else
    {
        foreach (Calisan calisan in proje.Calisanlar)
            Console.WriteLine("  " + calisan);
    }
    Console.WriteLine();
    BolumBasligi($"İŞ KALEMLERİ ({proje.IsKalemleri.Count})");
    if (proje.IsKalemleri.Count == 0)
        BilgiYazdir("Henüz iş kalemi eklenmemiş.");
    else
    {
        foreach (IsKalemi isKalemi in proje.IsKalemleri)        
        {
            if (isKalemi.Durum == IsDurumu.Tamamlandi)
                Console.ForegroundColor = ConsoleColor.Green;   
            else if (isKalemi.GeciktiMi())
                Console.ForegroundColor = ConsoleColor.Red;     
            else if (isKalemi.Durum == IsDurumu.DevamEdiyor)
                Console.ForegroundColor = ConsoleColor.Yellow;  
            Console.WriteLine("  " + isKalemi);
            Console.ResetColor();                               
        }
    }
}
static void AramaEkrani(Proje proje)
{
    BolumBasligi("ARAMA");
    string metin = MetinOku("Aranacak kelime (ad, unvan, başlık veya açıklama): ");
    List<IAranabilir> sonuclar = proje.Ara(metin);              
    if (sonuclar.Count == 0)
        BilgiYazdir($"'{metin}' ile eşleşen kayıt bulunamadı.");
    else
    {
        BasariYazdir($"{sonuclar.Count} sonuç bulundu:");
        foreach (IAranabilir sonuc in sonuclar)
            Console.WriteLine("  " + sonuc);
    }
}
static void IsAtaEkrani(Proje proje)
{
    BolumBasligi("İŞ ATA");
    KisaListeleriGoster(proje);                                 
    int isId = SayiOku("\n  Atanacak iş kalemi ID: ");
    int calisanId = SayiOku("Atanacak çalışan ID: ");
    proje.Ata(isId, calisanId);
    BasariYazdir($"{isId} numaralı iş, {calisanId} numaralı çalışana atandı.");
}
static void IsTamamlaEkrani(Proje proje)
{
    BolumBasligi("İŞ TAMAMLA");
    foreach (IsKalemi isKalemi in proje.IsKalemleri)
        Console.WriteLine("  " + isKalemi);
    int isId = SayiOku("\n  Tamamlanacak iş kalemi ID: ");
    proje.Tamamla(isId);
    BasariYazdir($"{isId} numaralı iş tamamlandı olarak işaretlendi.");
}
static void GecikenlerRaporuEkrani(Proje proje)
{
    BolumBasligi("GECİKEN İŞ KALEMLERİ RAPORU");
    List<IsKalemi> gecikenler = proje.GecikenleriGetir();
    if (gecikenler.Count == 0)
    {
        BasariYazdir("Harika! Geciken iş kalemi bulunmuyor.");
        return;
    }
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine($"  Toplam {gecikenler.Count} gecikmiş iş bulundu:\n");
    Console.ResetColor();
    // Hoca şartı: türü, başlığı, son tarihi ve atanan çalışanla birlikte listeler
    Console.WriteLine("  {0,-4} {1,-12} {2,-32} {3,-12} {4}", "ID", "TÜR", "BAŞLIK", "SON TARİH", "ATANAN ÇALIŞAN");
    Console.WriteLine("  " + new string('─', 78));
    foreach (IsKalemi isKalemi in gecikenler)
    {
        string atanan = isKalemi.AtananCalisan == null ? "Atanmamış" : isKalemi.AtananCalisan.AdSoyad;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  {isKalemi.Id,-4} {isKalemi.TurAdi,-12} {isKalemi.Baslik,-32} {isKalemi.SonTarih:dd.MM.yyyy}   {atanan}");
        Console.ResetColor();
    }
}
static void KisaListeleriGoster(Proje proje)
{
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("  -- Çalışanlar --");
    Console.ResetColor();
    foreach (Calisan c in proje.Calisanlar)
        Console.WriteLine("  " + c);
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("\n  -- İş Kalemleri --");
    Console.ResetColor();
    foreach (IsKalemi k in proje.IsKalemleri)
        Console.WriteLine("  " + k);
}
static string MetinOku(string etiket)
{
    Console.Write("  " + etiket);
    return Console.ReadLine() ?? "";                            
}
static int SayiOku(string etiket)
{
    Console.Write("  " + etiket);
    string? giris = Console.ReadLine();
    if (!int.TryParse(giris, out int sayi))                    
        throw new GecersizIslemException("Lütfen geçerli bir tam sayı girin.");
    return sayi;
}
static void BolumBasligi(string baslik)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"  ═══ {baslik} ═══");
    Console.ResetColor();
}
static void BasariYazdir(string mesaj)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("  ✔ " + mesaj);
    Console.ResetColor();
}
static void HataYazdir(string mesaj)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("  ✖ " + mesaj);
    Console.ResetColor();
}
static void BilgiYazdir(string mesaj)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("  ℹ " + mesaj);
    Console.ResetColor();
}