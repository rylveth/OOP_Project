public interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

public class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($"BİLDİRİM: {mesaj}");
    }
}

public class CihazYoneticisi
{
    private readonly List<Cihaz3> _cihazlar;
    private readonly IBildirimServisi _bildirimServisi;
    
    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        _cihazlar = new List<Cihaz3>();
        _bildirimServisi = bildirimServisi;
    }

    public Cihaz3 CihazBul(string kimlik)
    {
        foreach (Cihaz3 c in _cihazlar)
        {
            if (c.Kimlik == kimlik)
                return c;
        }
        return null;
    }

    public void CihazEkle(Cihaz3 yeniCihaz)
    {
        if (CihazBul(yeniCihaz.Kimlik) != null)
        {
            throw new Exception("Bu kimliğe sahip bir cihaz zaten var.");
        }

        _cihazlar.Add(yeniCihaz);
        _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi.");
    }

    public void CihazlariListele()
    {
        if (_cihazlar.Count == 0)
        {
            Console.WriteLine("Kayıtlı cihaz bulunmamaktadır.");
            return;
        }

        foreach (Cihaz3 cihaz in _cihazlar)
        {
            cihaz.BilgileriGoster();
        }
    }

    public void CihazAc(string kimlik)
    {
        Cihaz3 cihaz = CihazBul(kimlik);
        if (cihaz == null) 
            throw new Exception("Belirtilen kimliğe sahip bir cihaz bulunamadı!");

        cihaz.Ac();
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
    }

    public void CihazKapat(string kimlik)
    {
        Cihaz3 cihaz = CihazBul(kimlik);
        if (cihaz == null) 
            throw new Exception("Belirtilen kimliğe sahip bir cihaz bulunamadı!");

        cihaz.Kapat();
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
    }

    public void CihazAyarla(string kimlik, int yeniDeger)
    {
        Cihaz3 cihaz = CihazBul(kimlik);
        if (cihaz == null) 
            throw new Exception("Bu kimliğe sahip cihaz bulunamadı.");

        if (cihaz is IAyarlanabilir3 ayarlanabilir)
        {
            ayarlanabilir.Ayarla(yeniDeger);
            string birimMesaji = cihaz is Klima3 ? $"{yeniDeger} dereceye" : $"%{yeniDeger} seviyesine";
            _bildirimServisi.BildirimGonder($"{cihaz.Ad} {birimMesaji} ayarlandı.");
        }
        else
        {
            throw new Exception("Bu cihaz ayarlanamaz.");
        }
    }
}

public interface IAyarlanabilir3
{
    public void Ayarla(int deger);
}

public abstract class Cihaz3
{
    public string Kimlik { get; private set; }
    public string Ad { get; set; }
    protected bool AcikMi { get; private set; }

    protected Cihaz3(string kimlik, string ad)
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

public class Lamba3 : Cihaz3, IAyarlanabilir3
{
    private int Parlaklik { get; set; }
    public Lamba3(string kimlik, string ad) : base(kimlik, ad)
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

public class Klima3 : Cihaz3, IAyarlanabilir3
{
    private int HedefSicaklik { get; set; }
    public Klima3(string kimlik, string ad) : base(kimlik, ad)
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

public class GuvenlikSistemi3 : Cihaz3
{
    public GuvenlikSistemi3(string kimlik, string ad) : base(kimlik, ad)
    {
    }
    
    public override void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik}");
        Console.WriteLine($"Ad: {Ad}");
        Console.WriteLine($"Durum: {(AcikMi ? "AÇIK" : "KAPALI")}");
    }
}

class Week3
{
    static void Main3()
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

        while (true)
        {
            Console.WriteLine("\nMENÜ\n1. Cihazları Listele\n2. Yeni Cihaz Ekle\n3. Cihazı Aç\n4. Cihazı Kapat\n5. Cihaz Ayarla\n0. Çıkış");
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

                        Cihaz3 yeniCihaz = turSecim switch
                        {
                            "1" => new Lamba3(yeniKimlik, yeniAd),
                            "2" => new Klima3(yeniKimlik, yeniAd),
                            "3" => new GuvenlikSistemi3(yeniKimlik, yeniAd),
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