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
