using System;
using System.Collections.Generic;

interface IAyarlanabilir
{
    void Ayarla();
}

abstract class Cihaz
{
    public string Kimlik { get; set; }
    public string Ad { get; set; }
    public bool AcikMi { get; set; }

    public Cihaz(string kimlik, string ad)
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

    public virtual void BilgileriGoster()
    {
        string durum = AcikMi ? "Acik" : "Kapali";
        Console.WriteLine($"Cihaz Kimligi: {Kimlik}");
        Console.WriteLine($"Cihaz Adi: {Ad}");
        Console.WriteLine($"Cihaz Acik Mi?: {durum}");
    }
}

class Lamba : Cihaz , IAyarlanabilir
{
    private int _parlaklik;
    public int Parlaklik 
    {
        get;
        set
        {
            if (1 <= _parlaklik && _parlaklik <= 100)
            {
                _parlaklik = value;
            }
            else
            {
                throw new Exception("Parlaklik degeri 1-100 arasinda olmalidir!");
            }

        } 
    }
    public Lamba(string kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik = 50;
        AcikMi = false;
    }
    // 
    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Cihaz Turu: Lamba");
    }
}

class Klima : Cihaz , IAyarlanabilir
{
    private double _hedefSicaklik;

    public double HedefSicaklik 
    { 
        get;
        set
        {
            if (16 <= _hedefSicaklik && _hedefSicaklik <= 24)
            {
                _hedefSicaklik = value;
            }
            else
            {
                throw new Exception("Sicaklik 16 - 24 derece arasinda olmalidir");
            }

        }
    }

    public Klima(string kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
        AcikMi = false;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Cihaz Turu: Klima");
    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik, string ad) : base(kimlik, ad)
    {
        AcikMi = false;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Cihaz Turu: Guvenlik Sistemi");
    }
}

namespace MyNamespace
{
    class Program
    {
        static void Main(string[] args)
        {

            Lamba l1 = new Lamba("C01", "Salon Lambasi");
            Klima k1 = new Klima("C02", "Oturma Odasi Klimasi");
            GuvenlikSistemi g1 = new GuvenlikSistemi("C03", "Giris Kapi Alarmi");
            
            int secim;

            // Liste isini coz

            do
            {
                Console.WriteLine("----- Akilli Ev Yonetim Sistemi -----");
                Console.WriteLine();
                Console.WriteLine("1- Listele");
                Console.WriteLine("2- Yeni Cihaz Ekle");
                Console.WriteLine("3- Cihaz Ac");
                Console.WriteLine("4- Cihaz Kapat");
                Console.WriteLine("5- Cihaz Ayarla");
                Console.WriteLine("0- Cikis");
                Console.Write("Seciminiz: ");

                if (!int.TryParse(Console.ReadLine(), out secim))
                {
                    Console.WriteLine("Lutfen gecerli bir sayi giriniz!");
                    secim = -1;
                    continue;
                }

                switch (secim)
                {
                    case 1:
                        if (cihazlar.Count == 0)
                        {
                            Console.WriteLine("Liste bos!");
                            break;
                        }
                        else
                        {
                            Console.WriteLine("----- Cihaz Bilgisi -----");
                            Console.WriteLine();

                            foreach (var cihaz in cihazlar)
                            {
                                cihaz.BilgileriGoster();
                                Console.WriteLine();
                            }
                        }

                        break;
                    case 2:

                        // Cihaz Turu kısmını degistir

                        Console.Write("Eklenecek Cihaz Kimligi: ");
                        string tempKimlik = Console.ReadLine();

                        if (CihazBul(cihazlar, tempKimlik) != null)
                        {
                            Console.WriteLine("Bu kimlige sahip bir cihaz zaten mevcut!");
                            break;
                        }

                        Console.Write("Eklenecek Cihaz Adi: ");
                        string tempAd = Console.ReadLine();

                        Console.WriteLine("Cihaz Turu Seciniz (0- Lamba, 1- Klima, 2- GuvenlikSistemi): ");
                        string turGiris = Console.ReadLine();

                        if (!Enum.TryParse(turGiris, true, out CihazTuru tempTur) || !Enum.IsDefined(typeof(CihazTuru), tempTur))
                        {
                            Console.WriteLine("HATA: Gecersiz cihaz turu girdiniz!");
                            break;
                        }

                        cihazlar.Add(new Cihaz(tempKimlik, tempAd, tempTur));
                        Console.WriteLine("Cihaz basariyla eklendi.");
                        break;

                    case 3:
                        Console.Write("Acilacak cihaz kimligini giriniz: ");
                        string acilacakKimlik = Console.ReadLine();
                        Cihaz acilacakCihaz = CihazBul(cihazlar, acilacakKimlik);

                        if (acilacakCihaz == null)
                        {
                            Console.WriteLine("HATA: Belirtilen kimlikte bir cihaz bulunamadi!");
                        }
                        else
                        {
                            acilacakCihaz.Ac();
                            Console.WriteLine($"{acilacakCihaz.Ad} acildi.");
                        }
                        break;

                    case 4:
                        Console.Write("Kapatilacak cihaz kimligini giriniz: ");
                        string kapatilacakKimlik = Console.ReadLine();
                        Cihaz kapatilacakCihaz = CihazBul(cihazlar, kapatilacakKimlik);

                        if (kapatilacakCihaz == null)
                        {
                            Console.WriteLine("HATA: Belirtilen kimlikte bir cihaz bulunamadi!");
                        }
                        else
                        {
                            kapatilacakCihaz.Kapat();
                            Console.WriteLine($"{kapatilacakCihaz.Ad} kapatildi.");
                        }
                        break;

                    case 5:
                        // Cihaz Ayarla kısmını düzenle
                        CihazAyarla(tempCihaz);

                        Console.WriteLine("");
                        break;
                    case 0:
                        Console.WriteLine("Sistem Kapaniyor!");
                        break;
                    default:
                        Console.WriteLine("Yanlis deger girdiniz! Lutfen tekrar deneyiniz!");
                        break;
                }
            }
            while (secim != 0);

            static Cihaz CihazBul(List<Cihaz> cihazlar, string kimlik)
            {
                foreach (var cihaz in cihazlar)
                {
                    if (cihaz.Kimlik == kimlik)
                    {
                        return cihaz;
                    }
                }
                return null;
            }

        }

    }

}
