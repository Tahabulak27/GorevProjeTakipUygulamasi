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
    Console.WriteLine("\n Seçiminiz:");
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