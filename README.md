# Görev ve Proje Takip Uygulaması

C# Nesne Yönelimli Programlama dönem ödevi kapsamında geliştirilmiş konsol uygulamasıdır.  
Bir yazılım ekibinin tek bir projedeki görevlerini, hata kayıtlarını ve araştırmalarını takip etmesini; çalışanlara iş atamasını, işleri tamamlamasını ve geciken işleri raporlamasını sağlar.

## Öğrenci Bilgileri
- **Ad Soyad:** Taha Bulak
- **Öğrenci Numarası:** 251109022
- **GitHub Kullanıcı Adı:** [@Tahabulak27](https://github.com/Tahabulak27)
- **Çalışma Şekli:** Bireysel (tüm sınıflar, iş kuralları, konsol menüsü ve testler tarafımdan geliştirilmiştir)

## Gereksinimler ve Çalıştırma
- .NET 8 SDK veya üstü

Projeyi çalıştırmak için terminalde proje klasörüne girip şu komutu çalıştırın:
```bash
dotnet run
```

## Klasör Yapısı ve Sınıflar

- **`Modeller/IsDurumu.cs` (Enum):** İş kalemlerinin durumlarını tutar (`Yapilacak`, `DevamEdiyor`, `Tamamlandi`).
- **`Arayuzler/IAranabilir.cs` (Interface):** `bool Eslesir(string metin)` metodunu zorunlu kılan arama sözleşmesidir. Hem `Calisan` hem `IsKalemi` tarafından uygulanır.
- **`Hatalar/GecersizIslemException.cs` (Özel Exception):** İş kurallarına aykırı durumlarda fırlatılan özel hata sınıfıdır.
- **`Modeller/Calisan.cs`:** Çalışan bilgilerini (`Id`, `AdSoyad`, `Unvan`) kapsüller, `static` sayaçla benzersiz ID üretir ve atanmış işleri dışarıya salt okunur (`IReadOnlyList<IsKalemi>`) olarak sunar.
- **`Modeller/IsKalemi.cs` (Abstract Sınıf):** Tüm iş türlerinin soyut temel sınıfıdır. `abstract TeslimSuresiGun()` metodunu, `SonTarih` hesabını, `GeciktiMi()` kontrolünü ve temel `ToString()` biçimini içerir.
- **`Modeller/Gorev.cs`:** `IsKalemi`'nden türer. Önceliğe göre teslim süresi hesaplar (Yüksek: 3, Orta: 7, Düşük: 14 gün).
- **`Modeller/HataKaydi.cs`:** `IsKalemi`'nden türer. Kritik hatalarda 1 gün, normal hatalarda 3 gün teslim süresi belirler.
- **`Modeller/Arastirma.cs`:** `IsKalemi`'nden türer. Konu alanı ekler ve 14 günlük teslim süresi belirler.
- **`Servisler/Proje.cs` (Yönetici Sınıf):** Tüm çalışan ve iş listelerini yönetir. Ekleme, ID ile bulma, arama (`IAranabilir`), iş atama (en fazla 5 aktif iş, tamamlanmış iş atanamaz), tamamlama (atanmamış iş tamamlanamaz), gecikenler raporu ve açılış örnek verileri buradadır.
- **`Program.cs`:** Yalnızca renkli konsol menüsünü, kullanıcı girişlerini ve `try-catch` hata yakalamayı içerir.

## Uygulanan İş Kuralları
- Başlık, ad soyad, unvan ve araştırma konusu boş bırakılamaz.
- İş atandığında durum `DevamEdiyor`, tamamlandığında `Tamamlandi` olur.
- Tamamlanmış iş yeniden atanamaz; atanmamış iş tamamlanamaz.
- Bir çalışanın aynı anda en fazla **5** tamamlanmamış işi olabilir.
- Olmayan ID veya hatalı girişlerde program çökmez, `GecersizIslemException` yakalanıp kullanıcıya mesaj gösterilir.