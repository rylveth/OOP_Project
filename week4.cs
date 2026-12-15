public interface ISenaryo
{
    string senaryoAd { get; }
    void Calistir(List<Cihaz4> cihazlar);
}

public class EvdenCikisSenaryosu: ISenaryo
{
    public string senaryoAd { get; private set; } = "Evden Çıkış Senaryosu";
    public void Calistir(List<Cihaz4> cihazlar)
    {
        foreach(Cihaz4 cihaz in cihazlar)
        {
            if(cihaz is Lamba4 || cihaz is Klima4) cihaz.Kapat();
            else if (cihaz is GuvenlikSistemi4) cihaz.Ac();
        }
    }
}

public class GeceSenaryosu: ISenaryo
{
    public string senaryoAd { get; private set; } = "Gece Senaryosu";
    public void Calistir(List<Cihaz4> cihazlar)
    {
        foreach (Cihaz4 cihaz in cihazlar)
        {
            if (cihaz is Lamba4 lamba)
            {
                lamba.Ac();
                lamba.Ayarla(10);
            }
            else if (cihaz is Klima4 klima)
            {
                klima.Ac();
                klima.Ayarla(20);
            }
            else if (cihaz is GuvenlikSistemi4) cihaz.Ac();
        }
    }
}

public class DosyaKayitServisi
{
    private readonly string _dosyaYolu;

    public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
    {
        _dosyaYolu = dosyaYolu;
    }

    public void KayitEkle(string mesaj)
    {
        string zamanDamgaliKayit = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {mesaj}{Environment.NewLine}";
        File.AppendAllText(_dosyaYolu, zamanDamgaliKayit);
    }

    public void GecmisiGoster()
    {
        if (!File.Exists(_dosyaYolu))
        {
            Console.WriteLine("Henüz kayıtlı bir işlem geçmişi bulunmamaktadır.");
            return;
        }

        string icerik = File.ReadAllText(_dosyaYolu);
        if (string.IsNullOrWhiteSpace(icerik))
        {
            Console.WriteLine("İşlem geçmişi dosyası boş.");
            return;
        }

        Console.WriteLine("--- İŞLEM GEÇMİŞİ ---");
        Console.WriteLine(icerik);
    }
}

public interface IBildirimServisi4
{
    void BildirimGonder(string mesaj);
}

public class KonsolBildirimServisi4 : IBildirimServisi4
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($"BİLDİRİM: {mesaj}");
    }
}

public class CihazYoneticisi4
{
    private readonly List<Cihaz4> _cihazlar;
    private readonly IBildirimServisi4 _bildirimServisi;
    private readonly DosyaKayitServisi _dosyaKayitServisi;
    
    public CihazYoneticisi4(IBildirimServisi4 bildirimServisi, DosyaKayitServisi dosyaKayitServisi)
    {
        _cihazlar = new List<Cihaz4>();
        _bildirimServisi = bildirimServisi;
        _dosyaKayitServisi = dosyaKayitServisi;
    }

    public Cihaz4 CihazBul(string kimlik)
    {
        foreach (Cihaz4 c in _cihazlar)
        {
            if (c.Kimlik == kimlik)
                return c;
        }
        return null;
    }

    public void CihazEkle(Cihaz4 yeniCihaz)
    {
        if (CihazBul(yeniCihaz.Kimlik) != null)
        {
            throw new Exception("Bu kimliğe sahip bir cihaz zaten var.");
        }

        _cihazlar.Add(yeniCihaz);
        _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi.");
        _dosyaKayitServisi.KayitEkle($"Cihaz eklendi: {yeniCihaz.Ad} (Kimlik: {yeniCihaz.Kimlik})");
    }

    public void CihazlariListele()
    {
        if (_cihazlar.Count == 0)
        {
            Console.WriteLine("Kayıtlı cihaz bulunmamaktadır.");
            return;
        }

        foreach (Cihaz4 cihaz in _cihazlar)
        {
            cihaz.BilgileriGoster();
        }
    }

    public void CihazAc(string kimlik)
    {
        Cihaz4 cihaz = CihazBul(kimlik);
        if (cihaz == null) 
            throw new Exception("Belirtilen kimliğe sahip bir cihaz bulunamadı!");

        cihaz.Ac();
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
        _dosyaKayitServisi.KayitEkle($"Cihaz açıldı: {cihaz.Ad} (Kimlik: {cihaz.Kimlik})");
    }

    public void CihazKapat(string kimlik)
    {
        Cihaz4 cihaz = CihazBul(kimlik);
        if (cihaz == null) 
            throw new Exception("Belirtilen kimliğe sahip bir cihaz bulunamadı!");

        cihaz.Kapat();
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
        _dosyaKayitServisi.KayitEkle($"Cihaz kapatıldı: {cihaz.Ad} (Kimlik: {cihaz.Kimlik})");
    }

    public void CihazAyarla(string kimlik, int yeniDeger)
    {
        Cihaz4 cihaz = CihazBul(kimlik);
        if (cihaz == null) throw new Exception("Bu kimliğe sahip cihaz bulunamadı.");

        if (cihaz is IAyarlanabilir4 ayarlanabilir)
        {
            ayarlanabilir.Ayarla(yeniDeger);
            string birimMesaji = cihaz is Klima4 ? $"{yeniDeger} dereceye" : $"%{yeniDeger} seviyesine";
            _bildirimServisi.BildirimGonder($"{cihaz.Ad} {birimMesaji} ayarlandı.");
            _dosyaKayitServisi.KayitEkle($"Cihaz ayarlandı: {cihaz.Ad} (Kimlik: {cihaz.Kimlik}) -> {birimMesaji}");
        }
        else
        {
            throw new Exception("Bu cihaz ayarlanamaz.");
        }
    }

    public void SenaryoCalistir(ISenaryo senaryo)
    {
        if (senaryo == null) throw new Exception("Senaryo adı boş olamaz.");
        senaryo.Calistir(_cihazlar);
        _bildirimServisi.BildirimGonder($"{senaryo.senaryoAd} çalıştırıldı.");
        _dosyaKayitServisi.KayitEkle($"{senaryo.senaryoAd} çalıştırıldı.");
    }
    
    public void İslemGecmisiniGoster()
    {
        _dosyaKayitServisi.GecmisiGoster();
    }
}

public interface IAyarlanabilir4
{
    public void Ayarla(int deger);
}

public abstract class Cihaz4
{
    public string Kimlik { get; private set; }
    public string Ad { get; set; }
    protected bool AcikMi { get; private set; }

    protected Cihaz4(string kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }
    
    public void Ac()
    {
        AcikMi = true;
    }

    public void Kapat()
    {
        AcikMi = false;
    }

    public abstract void BilgileriGoster();
}

public class Lamba4 : Cihaz4, IAyarlanabilir4
{
    private int Parlaklik { get; set; }
    public Lamba4(string kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik = 50;
    }

    public void Ayarla(int deger)
    {
        if (AcikMi == false) throw new Exception("Lamba kapaliyken ayarlanamaz.");
        if (deger < 1 || deger > 100) throw new Exception("Parlaklik degeri 1-100 arasında olmalidir.");
        Parlaklik = deger;
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik}");
        Console.WriteLine($"Ad: {Ad}");
        Console.WriteLine($"Durum: {(AcikMi ? "AÇIK" : "KAPALI")}");
        Console.WriteLine($"Parlaklik: {Parlaklik}");
    }
}

public class Klima4 : Cihaz4, IAyarlanabilir4
{
    private int HedefSicaklik { get; set; }
    public Klima4(string kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public void Ayarla(int deger)
    {
        if (!AcikMi) throw new Exception("Klima kapaliyken ayarlanamaz.");
        if (deger is < 16 or > 30) throw new Exception("Hedef sicaklik degeri 16-30 derece arasında olmalidir.");
        HedefSicaklik = deger;
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik}");
        Console.WriteLine($"Ad: {Ad}");
        Console.WriteLine($"Durum: {(AcikMi ? "AÇIK" : "KAPALI")}");
        Console.WriteLine($"Hedef sicaklik: {HedefSicaklik}");
    }
}

public class GuvenlikSistemi4 : Cihaz4
{
    public GuvenlikSistemi4(string kimlik, string ad) : base(kimlik, ad)
    {
    }
    
    public override void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik}");
        Console.WriteLine($"Ad: {Ad}");
        Console.WriteLine($"Durum: {(AcikMi ? "AÇIK" : "KAPALI")}");
    }
}

class Week4
{
    static void Main3()
    {
        IBildirimServisi4 bildirimServisi = new KonsolBildirimServisi4();
        DosyaKayitServisi dosyaKayitServisi = new DosyaKayitServisi();
        CihazYoneticisi4 yonetici = new CihazYoneticisi4(bildirimServisi, dosyaKayitServisi);

        while (true)
        {
            Console.WriteLine("\nMENÜ\n1. Cihazları Listele\n2. Yeni Cihaz Ekle\n3. Cihazı Aç\n4. Cihazı Kapat\n5. Cihaz Ayarla\n6. Senaryo Çalıştır\n7. İşlem Geçmişini Göster\n0. Çıkış");
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine();
            Console.WriteLine();

            try
            {
                switch (secim)
                {
                    case "1":
                        yonetici.CihazlariListele();
                        break;

                    case "2":
                        Console.Write("Cihaz Kimliği: ");
                        string yeniKimlik = Console.ReadLine();

                        Console.Write("Cihaz Adı: ");
                        string yeniAd = Console.ReadLine();

                        Console.Write("Cihaz Türü Seçiniz (1: Lamba, 2: Klima, 3: Güvenlik Sistemi): ");
                        string turSecim = Console.ReadLine();

                        Cihaz4 yeniCihaz = turSecim switch
                        {
                            "1" => new Lamba4(yeniKimlik, yeniAd),
                            "2" => new Klima4(yeniKimlik, yeniAd),
                            "3" => new GuvenlikSistemi4(yeniKimlik, yeniAd),
                            _ => throw new Exception("Geçersiz cihaz türü seçtiniz.")
                        };

                        yonetici.CihazEkle(yeniCihaz);
                        break;

                    case "3":
                        Console.Write("Açmak istediğiniz cihazın kimliğini giriniz: ");
                        string acKimlik = Console.ReadLine();
                        yonetici.CihazAc(acKimlik);
                        break;

                    case "4":
                        Console.Write("Kapatmak istediğiniz cihazın kimliğini giriniz: ");
                        string kapatKimlik = Console.ReadLine();
                        yonetici.CihazKapat(kapatKimlik);
                        break;

                    case "5":
                        Console.Write("Aranan Cihaz Kimliği: ");
                        string arananKimlik = Console.ReadLine();
                        
                        Console.Write("Yeni değeri giriniz: ");
                        if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
                            throw new Exception("Geçerli bir sayı giriniz.");

                        yonetici.CihazAyarla(arananKimlik, yeniDeger);
                        break;
                    case "6":
                        Console.Write("Senaryo seçiniz (Gece=1, Evden Çıkış=2: ");
                        string senaryoSecim = Console.ReadLine();
                        ISenaryo secilenSenaryo = senaryoSecim switch
                        {
                            "1" => new GeceSenaryosu(),
                            "2" => new EvdenCikisSenaryosu(),
                            _ => throw new Exception("Geçersiz seçim.")
                        };
                        yonetici.SenaryoCalistir(secilenSenaryo);
                        break;
                    
                    case "7":
                        yonetici.İslemGecmisiniGoster();
                        break;

                    case "0":
                        Console.WriteLine("Çıkış yapılıyor...");
                        return;

                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"HATA: {ex.Message}");
            }
        }
    }
}