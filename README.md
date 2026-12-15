HAFTA2:
- Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?
  Hafta 1'de tek başına somut bir sınıf olan Cihaz doğrudan nesne üretilemeyen abstract (soyut) bir temel sınıfa dönüştürüldü.
  Cihaz türünü tutan CihazTuru enum özelliği kaldırıldı ve her alt sınıfın kendi detaylarını yazdırabilmesi için BilgileriGoster()
  metodu abstract yapılarak çok biçimlilik (polymorphism) sağlandı.

- Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?
  Her cihazın kendine özgü özellikleri ve doğrulama kuralları olduğu için Single Responsibility gereği
  ayrı sınıflara ayrıldı. Bu sayede yeni bir cihaz türü eklendiğinde mevcut sınıfları değiştirmek yerine
  kalıtım yoluyla sistemi genişletmek (Open/Closed) kolaylaştı.

- IAyarlanabilir neden yalnızca lamba ve klimada kullanıldı?
  Lamba parlaklık, Klima ise sıcaklık ayarına sahipken GuvenlikSistemi için sayısal bir ayarlama davranışı yoktur.
  Interface Segregation gereği, güvenlik sistemini kullanmayacağı Ayarla() metodunu uygulamaya zorlamamak için bu arayüz yalnızca ayarlanabilir cihazlara verildi.

HAFTA3:
- CihazYoneticisi neden oluşturuldu?
  Solid prensiplerinden Single Responsibility'i sağlamak için arayüz oluşturma
  ve iş mantığının sorumluluklarını birbirinden ayırmak için oluşturduk.
  
- CihazYoneticisi neden doğrudan KonsolBildirimServisine bağlı değildir?
  Solid prensiplerinden Open/Closed'u sağlamak için, eğer sonradan kodumuza bir
  SMS, e-posta vb. bir bildirim yöntemi eklediğimizde önceki kodumuzun yapısını
  değiştirmemek için birbirlerinden bağımsız olarak kurduk.
  
- Bildirim servisi neden constructor üzerinden verilmektedir?
  Dependency injection uygulayarak sınıfın hangi bildirim servisini kullanacağını dışarıdan belirleyebilmek için constructor üzerinden almaktayız.

- Kullanılan Solid prensepleri nelerder? Kullanım amaçlarını yazınız.
  Single Responsibility: Sınıfların tek bir sorumluluğu var.
  Open/Closed: Ayrı bir özellik eklemek istediğimizde kodumuzu değiştirmek zorunda değiliz.
  Liskov: Lamba ve diğer alt sınıflar Cihaz sınıfının yerini alabilir.
  Interface Segregation: IAyarlanabilir ve IBildirimServisi interface'lerimiz birbirlerinden ayrı yani aşırı şişmiş interface'lerimiz yok.
  Dependency Inversion: CihazYoneticisi bir sınıfa bağımlı değil, bir arayüze bağımlı.

  HAFTA4:
## Projenin Amacı
Bu proje, C# nesne yönelimli programlama (OOP) ve SOLID prensipleri kullanılarak akıllı ev cihazlarının yönetilmesini, farklı otomasyon senaryolarının çalıştırılmasını ve yapılan işlemlerin kalıcı olarak bir metin dosyasına kaydedilmesini amaçlar.

## Temel Özellikler
* **Cihaz Yönetimi:** Yeni cihaz ekleme (Lamba, Klima, Güvenlik Sistemi), mevcut cihazları listeleme, cihaz açma/kapatma ve ayarlanabilir cihazların değerlerini güncelleme.
* **Otomasyon Senaryoları (`ISenaryo`):** *Evden Çıkış Senaryosu* ve *Gece Senaryosu* ile cihaz durumlarının toplu olarak değiştirilmesi.
* **Bildirim Desteği:** Gerçekleşen işlemler için konsol üzerinden bildirim gönderilmesi (`IBildirimServisi4`).
* **İşlem Geçmişi Kaydı (`DosyaKayitServisi`):** Cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemlerinin zaman damgasıyla `islem_gecmisi.txt` dosyasına eklenmesi (program yeniden başlatıldığında eski kayıtlar korunur) ve menüden görüntülenmesi.

## Kullanılan OOP Kavramları
* **Soyutlama (Abstraction):** `Cihaz4` abstract sınıfı ve `ISenaryo`, `IAyarlanabilir4`, `IBildirimServisi4` arayüzleri ile ortak davranışlar tanımlanmıştır.
* **Kalıtım (Inheritance):** `Lamba4`, `Klima4` ve `GuvenlikSistemi4` sınıfları `Cihaz4` sınıfından türetilmiştir.
* **Kapsülleme (Encapsulation):** Cihazların durum ve ayar alanları (`AcikMi`, `Parlaklik`, `HedefSicaklik`, `Kimlik`) kontrollü erişim belirleyiciler ve doğrulama kurallarıyla (örneğin kapalı cihazın ayarlanamaması veya sıcaklık/parlaklık sınırları) korunmuştur.
* **Çok Biçimlilik (Polymorphism):** `Cihaz4` ve `ISenaryo` referansları üzerinden farklı somut sınıfların kendi davranışlarını çalıştırması sağlanmıştır.

## Kullanılan SOLID Prensipleri
* **Single Responsibility Principle (SRP):** Dosya okuma/yazma işlemleri `DosyaKayitServisi`, bildirim işlemleri `KonsolBildirimServisi4`, cihaz ve senaryo koordinasyonu ise `CihazYoneticisi4` sınıfına ayrılmıştır.
* **Open/Closed Principle (OCP):** Yeni otomasyon senaryoları, mevcut yönetici ve senaryo sınıflarını değiştirmeden `ISenaryo` arayüzünü uygulayan yeni sınıflar eklenerek sisteme dahil edilebilir.
* **Dependency Inversion Principle (DIP):** `CihazYoneticisi4`, somut bildirim sınıfı yerine `IBildirimServisi4` arayüzüne bağımlı olacak şekilde tasarlanmıştır.

## Programın Nasıl Çalıştırılacağı
1. Projeyi Visual Studio, Rider veya .NET CLI üzerinden açın.
2. Giriş metodu (`Main`) üzerinden uygulamayı derleyip çalıştırın.
3. Konsolda görüntülenen menü üzerinden `0-7` arasındaki seçeneklerle cihaz ekleyebilir, ayarlayabilir, senaryo çalıştırabilir ve `islem_gecmisi.txt` üzerinden işlem geçmişini görüntüleyebilirsiniz.
