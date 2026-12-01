public interface IAyarlanabilir
{
    public void Ayarla(int deger);
}

public abstract class Cihaz1
{
    public string Kimlik { get; private set; }
    public string Ad { get; set; }
    protected bool AcikMi { get; private set; }

    protected Cihaz1(string kimlik, string ad)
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

public class Lamba : Cihaz1, IAyarlanabilir
{
    private int Parlaklik { get; set; }
    public Lamba(string kimlik, string ad):base(kimlik, ad)
    {
        Parlaklik = 50;
    }

    public void Ayarla(int deger)
    {
        try
        {
            if (AcikMi == false) throw new Exception("Lamba kapaliyken ayarlanamaz.");
            if (deger<1 || deger>100) throw new Exception("Parlaklik degeri 1-100 arasında olmalidir.");
            Parlaklik = deger;
            Console.WriteLine($"Parlaklık %{Parlaklik} yapıldı.");
        }
        catch(Exception ex)
        {
            Console.WriteLine($"HATA: {ex.Message}");
        }
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik}");
        Console.WriteLine($"Ad: {Ad}");
        Console.WriteLine($"Durum: {(AcikMi ? "AÇIK" : "KAPALI")}");
        Console.WriteLine($"Parlaklik: {Parlaklik}");
    }
}

public class Klima : Cihaz1, IAyarlanabilir
{
    private int HedefSicaklik { get; set; }
    public Klima(string kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public void Ayarla(int deger)
    {
        try
        {
            if (!AcikMi) throw new Exception("Klima kapaliyken ayarlanamaz.");
            if (deger is <16 or >30) throw new Exception("Hedef sicaklik degeri 16-30 derece arasında olmalidir.");
            HedefSicaklik = deger;
            Console.WriteLine($"Hedef sıcaklık {HedefSicaklik} derece yapıldı.");
        }
        catch(Exception ex)
        {
            Console.WriteLine($"HATA: {ex.Message}");
        }
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik}");
        Console.WriteLine($"Ad: {Ad}");
        Console.WriteLine($"Durum: {(AcikMi ? "AÇIK" : "KAPALI")}");
        Console.WriteLine($"Hedef sicaklik: {HedefSicaklik}");
    }
}

public class GuvenlikSistemi : Cihaz1
{
    public GuvenlikSistemi(string kimlik, string ad) : base(kimlik, ad)
    {
    }
    
    public override void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik}");
        Console.WriteLine($"Ad: {Ad}");
        Console.WriteLine($"Durum: {(AcikMi ? "AÇIK" : "KAPALI")}");
    }
}

class Week2
{
    static void Main1()
    {
        List<Cihaz1> cihazlar1 = new List<Cihaz1>();

        while (true)
        {
            Console.WriteLine("MENÜ\n1. Cihazları Listele\n2. Yeni Cihaz Ekle\n3. Cihazı Aç\n4. Cihazı Kapat\n5. Cihaz Ayarla\n0. Çıkış");
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine();
            Console.WriteLine();

            switch (secim)
            {
                case "1":
                    if (cihazlar1.Count == 0)
                    {
                        Console.WriteLine("Kayıtlı cihaz bulunmamaktadır.");
                    }
                    else
                    {
                        foreach (Cihaz1 cihaz in cihazlar1)
                        {
                            cihaz.BilgileriGoster();
                        }
                    }
                    break;
                
                case "2":
                    try
                    {
                        Console.Write("Cihaz Kimliği: ");
                        string yeniKimlik = Console.ReadLine();
                        foreach (Cihaz1 c in cihazlar1)
                        {
                            if (c.Kimlik == yeniKimlik)
                            {
                                throw new Exception("Bu kimliğe sahip bir cihaz var.");
                            }
                        }
                        
                        Console.Write("Cihaz Adı: ");
                        string yeniAd = Console.ReadLine();

                        Console.Write("Cihaz Türü Seçiniz (1: Lamba, 2: Klima, 3: Güvenlik Sistemi): ");
                        string turSecim = Console.ReadLine();

                        switch (turSecim)
                        {
                            case "1":
                                Lamba yeniLamba=new Lamba(yeniKimlik, yeniAd);
                                cihazlar1.Add(yeniLamba);
                                break;
                            case "2":
                                Klima yeniKlima=new  Klima(yeniKimlik, yeniAd);
                                cihazlar1.Add(yeniKlima);
                                break;
                            case "3":
                                GuvenlikSistemi yeniGS= new GuvenlikSistemi(yeniKimlik, yeniAd);
                                cihazlar1.Add(yeniGS);
                                break;
                            default:
                                throw new Exception("Geçersiz cihaz türü seçtiniz.");
                        }
                        Console.WriteLine("Cihaz başarıyla eklendi.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"HATA: {ex.Message}");
                    }
                    break;
                
                case "3":
                    try
                    {
                        Console.Write("Açmak istediğiniz cihazın kimliğini giriniz: ");
                        string acKimlik = Console.ReadLine();
                        bool bulunduMu = false;

                        foreach (Cihaz1 cihaz in cihazlar1)
                        {
                            if (cihaz.Kimlik == acKimlik)
                            {
                                cihaz.Ac();
                                Console.WriteLine($"{cihaz.Ad} açıldı.");
                                bulunduMu = true;
                                break;
                            }
                        }

                        if (!bulunduMu) throw new Exception("Belirtilen kimliğe sahip bir cihaz bulunamadı!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"HATA: {ex.Message}");
                    }

                    break;
                case "4":
                    try
                    {
                        Console.Write("Kapatmak istediğiniz cihazın kimliğini giriniz: ");
                        string kapatKimlik = Console.ReadLine();
                        bool bulunduMu = false;

                        foreach (Cihaz1 cihaz in cihazlar1)
                        {
                            if (cihaz.Kimlik == kapatKimlik)
                            {
                                cihaz.Kapat();
                                Console.WriteLine($"{cihaz.Ad} kapandi.");
                                bulunduMu = true;
                                break;
                            }
                        }

                        if (!bulunduMu) throw new Exception("Belirtilen kimliğe sahip bir cihaz bulunamadı!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"HATA: {ex.Message}");
                    }
                    break;
                
                case "5":
                    try
                    {
                        Console.Write("Aranan Cihaz Kimliği: ");
                        string arananKimlik = Console.ReadLine();
                        bool kimlikBulundu = false;
                        Cihaz1 arananCihaz=null;
                        foreach (Cihaz1 c in cihazlar1)
                        {
                            if (c.Kimlik == arananKimlik)
                            {
                                kimlikBulundu = true;
                                arananCihaz = c;
                                break;
                            }
                        }
                        if (!kimlikBulundu) throw new Exception("Bu kimlige sahip cihaz bulunamadi.");
                        if (arananCihaz is IAyarlanabilir ayarlanabilir)
                        {
                            Console.Write("Yeni değeri giriniz: ");
                            if(!int.TryParse(Console.ReadLine(), out int yeniDeger)) throw new Exception("Geçerli bir sayı giriniz");
                            ayarlanabilir.Ayarla(yeniDeger);
                        }
                        else
                        {
                            throw new Exception("Bu cihaz ayarlanamaz.");
                        }

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"HATA: {ex.Message}");
                    }
                    
                    break;
                case "0":
                    Console.WriteLine("Çıkış yapılıyor...");
                    return;
                default:
                    Console.WriteLine("Gecersiz secim.");
                    break;
            }
        }
    }
}