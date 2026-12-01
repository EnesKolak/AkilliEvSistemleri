using System;
using System.Collections.Generic;

interface IAyarlanabilir
{
    void Ayarla(int value);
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
    public int Parlaklik { get; set; }
    public Lamba(string kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik = 50;
        AcikMi = false;
    }
    
    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine("Cihaz Turu: Lamba");
        Console.WriteLine($"Parlaklik Degeri: %{Parlaklik}");
    }

    public void Ayarla(int value)
    {
        if (1 <= value && value <= 100)
        {
            Parlaklik = value;
        }
        else
        {
            throw new Exception("Parlaklik degeri 1-100 arasinda olmalidir!");
        }
    }
}

class Klima : Cihaz , IAyarlanabilir
{
    public double HedefSicaklik { get; set; }

    public Klima(string kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
        AcikMi = false;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine("Cihaz Turu: Klima");
        Console.WriteLine($"Parlaklik Degeri: {HedefSicaklik}°C");
    }

    public void Ayarla(int value)
    {
        if (16 <= value && value <= 24)
        {
            HedefSicaklik = value;
        }
        else
        {
            throw new Exception("Sicaklik 16 - 24 derece arasinda olmalidir");
        }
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
        Console.WriteLine("Cihaz Turu: Guvenlik Sistemi");
    }
}

namespace MyNamespace
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>()
            {
                new Lamba("C01", "Salon Lambasi"),
                new Klima("C02", "Oturma Odasi Klimasi"),
                new GuvenlikSistemi("C03", "Giris Kapi Alarmi"),
            };

            int secim;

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

                        Console.Write("Eklenecek Cihaz Kimligi: ");
                        string tempKimlik = Console.ReadLine();

                        if (CihazBul(cihazlar, tempKimlik) != null)
                        {
                            Console.WriteLine("Bu kimlige sahip bir cihaz zaten mevcut!");
                            break;
                        }

                        Console.Write("Eklenecek Cihaz Adi: ");
                        string tempAd = Console.ReadLine();

                        int turGiris;

                        do
                        {
                            Console.WriteLine("Cihaz Turu Numarasi Seciniz : \n0- Lamba \n1- Klima \n2- GuvenlikSistemi");
                            if (int.TryParse(Console.ReadLine(), out turGiris) && (turGiris >= 0 && turGiris <= 2))
                            {
                                break;
                            }
                            Console.WriteLine("HATA: Lutfen 0, 1 veya 2 giriniz!");

                        } while (turGiris != 0 && turGiris != 1 && turGiris != 2);

                        if (turGiris == 0)
                        {
                            Lamba tempLamba = new Lamba(tempKimlik, tempAd);
                            cihazlar.Add(tempLamba);
                        }
                        else if (turGiris == 1)
                        {
                            Klima tempKlima = new Klima(tempKimlik, tempAd);
                            cihazlar.Add(tempKlima);
                        }
                        else if (turGiris == 2)
                        {
                            GuvenlikSistemi tempGuvenlik = new GuvenlikSistemi(tempKimlik, tempAd);
                            cihazlar.Add(tempGuvenlik);
                        }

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
                        Console.Write("Acilacak cihaz kimligini giriniz: ");
                        string ayarlanacakKimlik = Console.ReadLine();

                        Cihaz tempCihaz = CihazBul(cihazlar, ayarlanacakKimlik);

                        if (tempCihaz == null)
                        {
                            throw new Exception("Cihaz bulunamadı!");
                        }

                        if (!(tempCihaz is IAyarlanabilir ayarlanabilirCihaz))
                        {
                            throw new Exception("Guvenlik sistemleri ayarlanamaz!");
                        }

                        if (!tempCihaz.AcikMi)
                        {
                            Console.WriteLine("Kapali cihaz ayarlanamaz!");
                            break;
                        }

                        if (tempCihaz is Lamba)
                            Console.Write("Yeni parlaklik degeri (1-100): ");
                        else if (tempCihaz is Klima)
                            Console.Write("Yeni hedef sicaklik (16-30 °C): ");

                        if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
                        {
                            Console.WriteLine("Gecerli bir sayi giriniz! Mevcut ayar korundu.");
                            break;
                        }

                        try
                        {
                            ayarlanabilirCihaz.Ayarla(yeniDeger);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"{ex.Message} Mevcut ayar korundu.");
                        }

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

        }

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
