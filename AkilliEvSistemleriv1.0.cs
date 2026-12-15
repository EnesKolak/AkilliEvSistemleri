using System;
using System.Collections.Generic;
using System.IO;

interface IAyarlanabilir
{
    void Ayarla(int value);
}

interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

interface ISenaryo
{
    void Senaryo(List<Cihaz> cihazlar);
}

class EvdenCikisSenaryosu : ISenaryo
{
    public void Senaryo(List<Cihaz> cihazlar)
    {
        foreach (var cihaz in cihazlar)
        {
            if (cihaz.AcikMi == true && cihaz is not GuvenlikSistemi)
            {
                cihaz.Kapat();
            }
        }

        Console.WriteLine("Lambalar ve klimalar kapandi!");

        foreach (var cihaz in cihazlar)
        {
            if (cihaz.AcikMi == false && cihaz is GuvenlikSistemi)
            {
                cihaz.Ac();
            }
        }

        Console.WriteLine("Guvenlik sistemleri devrede!");
    }
}

class GeceSenaryosu : ISenaryo
{
    public void Senaryo(List<Cihaz> cihazlar)
    {
        foreach (var cihaz in cihazlar)
        {
            if (cihaz.AcikMi == true && cihaz is Klima)
            {
                cihaz.Kapat();
            }
        }

        Console.WriteLine("Klimalar kapandi!");

        foreach (var cihaz in cihazlar)
        {
            if (cihaz.AcikMi == false && cihaz is not Klima)
            {
                cihaz.Ac();
            }
        }
        Console.WriteLine("Lambalar acildi!");
        Console.WriteLine("Guvenlik sistemleri devrede!");
    }
}

class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($"{mesaj}");
    }
}

class DosyaKayitServisi
{
    private readonly string _dosyaYolu;

    public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
    {
        _dosyaYolu = dosyaYolu;
    }

    public void KayitEkle(string mesaj)
    {
        try
        {
            string zaman = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            string satir = $"[{zaman}] {mesaj}{Environment.NewLine}";
            File.AppendAllText(_dosyaYolu, satir);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Dosyaya yazma hatasi: {ex.Message}");
        }
    }

    public void GecmisiGoster()
    {
        try
        {
            if (!File.Exists(_dosyaYolu))
            {
                Console.WriteLine("Henuz kaydedilmis bir islem gecmisi bulunmuyor.");
                return;
            }

            string icerik = File.ReadAllText(_dosyaYolu);

            if (string.IsNullOrWhiteSpace(icerik))
            {
                Console.WriteLine("Islem gecmisi bos.");
                return;
            }

            Console.WriteLine("----- Islem Gecmisi -----");
            Console.WriteLine(icerik);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Dosya okuma hatasi: {ex.Message}");
        }
    }
}

class CihazYoneticisi
{
    private List<Cihaz> _cihazlar;
    private IBildirimServisi _bildirimServisi;
    private List<ISenaryo> _senaryolar;
    private DosyaKayitServisi _kayitServisi;
    public CihazYoneticisi(IBildirimServisi bildirimServisi, DosyaKayitServisi kayitServisi)
    {
        _bildirimServisi = bildirimServisi;
        _kayitServisi = kayitServisi;
        _cihazlar = new List<Cihaz>()
        {
            new Lamba("C01", "Salon Lambasi"),
            new Klima("C02", "Oturma Odasi Klimasi"),
            new GuvenlikSistemi("C03", "Giris Kapi Alarmi"),
        };

        _senaryolar = new List<ISenaryo>()
        {
            new EvdenCikisSenaryosu(),
            new GeceSenaryosu()
        };

    }

    private void BildirVeKaydet(string mesaj)
    {
        _bildirimServisi.BildirimGonder(mesaj);
        _kayitServisi.KayitEkle(mesaj);
    }

    public void IslemGecmisiniGoster()
    {
        _kayitServisi.GecmisiGoster();
    }

    public void CihazAyarla()
    {
        Console.Write("Ayarlanacak cihaz kimligini giriniz: ");
        string ayarlanacakKimlik = Console.ReadLine();

        Cihaz tempCihaz = CihazBul(ayarlanacakKimlik);

        if (tempCihaz == null)
        {
            Console.WriteLine("Belirtilen kimlikte bir cihaz bulunamadi!");
            return;
        }

        if (!(tempCihaz is IAyarlanabilir ayarlanabilirCihaz))
        {
            Console.WriteLine("Guvenlik sistemleri ayarlanamaz!");
            return;
        }

        if (!tempCihaz.AcikMi)
        {
            Console.WriteLine("Kapali cihaz ayarlanamaz!");
            return;
        }

        if (tempCihaz is Lamba)
            Console.Write("Yeni parlaklik degeri (1-100): ");
        else if (tempCihaz is Klima)
            Console.Write("Yeni hedef sicaklik (16-30 °C): ");

        if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
        {
            Console.WriteLine("Gecerli bir sayi giriniz! Mevcut ayar korundu.");
            return;
        }

        try
        {
            ayarlanabilirCihaz.Ayarla(yeniDeger);

            if (tempCihaz is Lamba)
                BildirVeKaydet($"{tempCihaz.Ad} %{yeniDeger} parlakliga ayarlandi.");
            else if (tempCihaz is Klima)
                BildirVeKaydet($"{tempCihaz.Ad} {yeniDeger} dereceye ayarlandi.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex.Message} Mevcut ayar korundu.");
        }
    }

    public void CihazKapat()
    {
        Console.Write("Kapatilacak cihaz kimligini giriniz: ");
        string kapatilacakKimlik = Console.ReadLine();
        Cihaz kapatilacakCihaz = CihazBul(kapatilacakKimlik);

        if (kapatilacakCihaz == null)
        {
            Console.WriteLine("Belirtilen kimlikte bir cihaz bulunamadi!");
        }
        else
        {
            kapatilacakCihaz.Kapat();
            BildirVeKaydet($"{kapatilacakCihaz.Ad} kapatildi.");
        }
    }

    public void CihazAc()
    {
        Console.Write("Acilacak cihaz kimligini giriniz: ");
        string acilacakKimlik = Console.ReadLine();
        Cihaz acilacakCihaz = CihazBul(acilacakKimlik);

        if (acilacakCihaz == null)
        {
            Console.WriteLine("Belirtilen kimlikte bir cihaz bulunamadi!");
        }
        else
        {
            acilacakCihaz.Ac();
            BildirVeKaydet($"{acilacakCihaz.Ad} acildi.");
        }
    }

    public void CihazEkle()
    {
        Console.Write("Eklenecek Cihaz Kimligi: ");
        string tempKimlik = Console.ReadLine();

        if (CihazBul(tempKimlik) != null)
        {
            Console.WriteLine("Bu kimlige sahip bir cihaz zaten mevcut!");
            return;
        }

        Console.Write("Eklenecek Cihaz Adi: ");
        string tempAd = Console.ReadLine();

        int turGiris;

        while (true)
        {
            Console.WriteLine("Cihaz Turu Numarasi Seciniz : \n0- Lamba \n1- Klima \n2- GuvenlikSistemi");
            if (int.TryParse(Console.ReadLine(), out turGiris) && turGiris >= 0 && turGiris <= 2)
            {
                break;
            }
            Console.WriteLine("Lutfen 0, 1 veya 2 giriniz!");
        }
        if (turGiris == 0)
            _cihazlar.Add(new Lamba(tempKimlik, tempAd));
        else if (turGiris == 1)
            _cihazlar.Add(new Klima(tempKimlik, tempAd));
        else if (turGiris == 2)
            _cihazlar.Add(new GuvenlikSistemi(tempKimlik, tempAd));

        BildirVeKaydet($"{tempAd} sisteme eklendi.");
    }

    public void CihazlariListele()
    {
        if (_cihazlar.Count == 0)
        {
            Console.WriteLine("Liste bos!");
        }
        else
        {
            Console.WriteLine("----- Cihaz Bilgisi -----");
            Console.WriteLine();

            foreach (var cihaz in _cihazlar)
            {
                cihaz.BilgileriGoster();
                Console.WriteLine();
            }
        }
    }

    public Cihaz CihazBul(string kimlik)
    {
        foreach (var cihaz in _cihazlar)
        {
            if (cihaz.Kimlik == kimlik)
            {
                return cihaz;
            }
        }
        return null;
    }

    public void SenaryoCalistir()
    {
        Console.Write("Hangi senaryoyu calistirmak istiyorsunuz? :");
        int secim;

        while (true)
        {
            Console.WriteLine("Senaryo seciniz : \n0- Evden Cikis Senaryosu \n1- Gece Senaryosu");
            if (int.TryParse(Console.ReadLine(), out secim) && secim >= 0 && secim <= 1)
            {
                break;
            }
            Console.WriteLine("Lutfen 0 veya 1 giriniz!");
        }
        ISenaryo secilenSenaryo = _senaryolar[secim];
        secilenSenaryo.Senaryo(_cihazlar);

        string senaryoAdi = secim == 0 ? "Evden cikis senaryosu" : "Gece senaryosu";
        BildirVeKaydet($"{senaryoAdi} calistirildi.");
    }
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

class Lamba : Cihaz, IAyarlanabilir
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

class Klima : Cihaz, IAyarlanabilir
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
        Console.WriteLine($"Hedef Sicaklik: {HedefSicaklik}°C");
    }

    public void Ayarla(int value)
    {
        if (16 <= value && value <= 30)
        {
            HedefSicaklik = value;
        }
        else
        {
            throw new Exception("Sicaklik 16 - 30 derece arasinda olmalidir!");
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
            DosyaKayitServisi kayitServisi = new DosyaKayitServisi();
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi,kayitServisi);

            int secim;

            do
            {
                Console.WriteLine("----- Akilli Ev Yonetim Sistemi -----");
                Console.WriteLine();
                Console.WriteLine("1- Cihazlari Listele");
                Console.WriteLine("2- Cihaz Ekle");
                Console.WriteLine("3- Cihaz Ac");
                Console.WriteLine("4- Cihaz Kapat");
                Console.WriteLine("5- Cihaz Ayarla");
                Console.WriteLine("6- Senaryo Calistir");
                Console.WriteLine("7- Islem Gecmisini Goster");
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
                        yonetici.CihazlariListele();
                        break;
                    case 2:
                        yonetici.CihazEkle();
                        break;
                    case 3:
                        yonetici.CihazAc();
                        break;
                    case 4:
                        yonetici.CihazKapat();
                        break;
                    case 5:
                        yonetici.CihazAyarla();
                        break;
                    case 6:
                        yonetici.SenaryoCalistir();
                        break;
                    case 7:
                        yonetici.IslemGecmisiniGoster();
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
    }
}
