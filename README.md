# AkilliEvSistemleri

## Hafta 2 Soruları

### 1. Hafta 1 deki cihaz sınıfı ile hafta 2 de nasıl değişti?
Hafta 1 deki Cihaz sınıfı normal bir sınıftı ve her cihaz bu sınıfta üretiliyordu sadece enumlara göre o cihazın ne olduğunu anlayabiliyorduk fakat hafta 2 deki cihaz sınıfı abstract bir sınıf oldu ve bu diğer sınıfların oluşumunda büyük rol oynadı ve cihaz oluşturulurken artık kendi enumuna göre değil kendi sınıfına göre ayrışıyor diğer sınıflardan.

### 2. Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?
Artık her cihaz türünün kendine özgü özellikleri ve doğrulama kuralları bulunuyor. Tek sınıfta enum ile devam edilseydi cihazlar kendilerine ait olmayan alanları taşımak zorunda kalacak ve kod if/switch bloklarıyla karmaşıklaşacaktı. Ayrı sınıflar sayesinde kalıtım ve çok biçimlilik (polymorphism) uygulanarak daha düzenli ve genişletilebilir bir yapı kuruldu.

### 3. IAyarlanabilir neden yalnızca Lamba ve Klimada kullanıldı?
Ayarla yeteneği tüm cihazlar için ortak değildir; GuvenlikSistemi yalnızca açılıp kapatılabilir. Bu metot Cihaz sınıfına eklenseydi GuvenlikSistemi gereksiz bir davranışı miras almak zorunda kalacaktı. IAyarlanabilir arayüzü ile ayarlanabilme özelliği yalnızca bu yeteneğe sahip olan Lamba ve Klima sınıflarına tanımlandı ve her sınıf bu metodu kendi kurallarına göre uyguladı.

## Hafta 3 Soruları

### 1. CihazYoneticisi neden oluşturuldu?
`Program` sınıfındaki cihaz listesi tutma, arama, ekleme, açma, kapatma ve ayarlama gibi iş mantığı yükünü ayırmak için oluşturuldu. Bu sayede `Program` yalnızca kullanıcı menüsünü yönetirken, tüm cihaz operasyonları ve bildirim akışı tek bir merkezden (`CihazYoneticisi`) kontrol edildi.

### 2. CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?
Doğrudan somut bir sınıfa bağlı olmak sıkı bağımlılık oluşturur. İleride SMS, e-posta veya mobil bildirim gibi yeni bir yöntem eklenmek istendiğinde `CihazYoneticisi` sınıfında değişiklik yapmamak için soyut bir arayüze (`IBildirimServisi`) bağlı olacak şekilde tasarlandı.

### 3. Bildirim servisi neden constructor üzerinden verilmektedir?
`CihazYoneticisi` oluşturulduğu anda kullanacağı bildirim servisinin baştan belli ve hazır olması için constructor üzerinden verilir. Böylece yönetici sınıfı kendi içinde bir bildirim nesnesi oluşturmak zorunda kalmaz; ileride farklı bir bildirim yöntemi kullanılmak istendiğinde sınıfın içine girip kod değiştirmeden, sadece `CihazYoneticisi` oluşturulurken gönderilen servisi değiştirmek yeterli olur.

### 4. Kullanılan SOLID Prensipleri ve Kullanım Amaçları
- **Single Responsibility Principle (Tek Sorumluluk Prensibi):** Her sınıf tek bir görev üstlenir. `Program` menüyü, `CihazYoneticisi` cihaz işlemlerini, `KonsolBildirimServisi` bildirim göndermeyi, `Lamba`/`Klima`/`GuvenlikSistemi` ise yalnızca kendi durum ve davranışlarını yönetir.
- **Open/Closed Principle (Açık-Kapalı Prensibi):** Sistem yeni özelliklere açık, mevcut kodun değiştirilmesine kapalıdır. Yeni bir bildirim türü (`SmsBildirimServisi` gibi) veya yeni bir cihaz eklendiğinde `CihazYoneticisi` kodunun değiştirilmesine gerek kalmaz.
- **Liskov Substitution Principle (Liskov Yerine Geçme Prensibi):** `Lamba`, `Klima` ve `GuvenlikSistemi` alt sınıfları, temel `Cihaz` sınıfının yerine sorunsuz şekilde kullanılabilir ve `List<Cihaz>` içinde ortak olarak yönetilebilir.
- **Interface Segregation Principle (Arayüz Ayrımı Prensibi):** Ayarlanabilme özelliği `IAyarlanabilir` arayüzü ile ayrılmıştır. Böylece ayarlanamayan `GuvenlikSistemi` sınıfı gereksiz yere `Ayarla()` metodunu uygulamaya zorlanmaz.
- **Dependency Inversion Principle (Bağımlılıkların Tersine Çevrilmesi Prensibi):** Üst seviye `CihazYoneticisi` sınıfı, alt seviye somut `KonsolBildirimServisi` sınıfına değil, soyut `IBildirimServisi` arayüzüne bağımlıdır.

# Akıllı Ev Yönetim Sistemi

## Projenin Amacı
Bu proje, C# programlama dili ile geliştirilmiş konsol tabanlı bir **Akıllı Ev Yönetim Sistemi** uygulamasıdır. Evdeki farklı türdeki akıllı cihazların merkezi olarak yönetilmesini, durumlarının ve ayarlarının kontrol edilmesini, otomasyon senaryolarının çalıştırılmasını ve yapılan işlemlerin kalıcı olarak bir metin dosyasında (`islem_gecmisi.txt`) tutulmasını amaçlar.

## Temel Özellikler
- **Cihaz Yönetimi:** Başlangıçta tanımlı cihazlarla (`Salon Lambasi`, `Oturma Odasi Klimasi`, `Giris Kapi Alarmi`) gelir; çalışma sırasında yeni `Lamba`, `Klima` veya `GuvenlikSistemi` eklenebilir ve tüm cihazlar listelenebilir.
- **Durum Kontrolü:** Cihaz kimliği (`C01`, `C02` vb.) üzerinden cihaz açma ve kapatma işlemleri yapılabilir.
- **Cihaz Ayarlama:** Açık durumdaki ayarlanabilir cihazlarda lamba parlaklığı (`1–100`) ve klima hedef sıcaklığı (`16–30 °C`) güncellenebilir.
- **Otomasyon Senaryoları:**
  - *Evden Çıkış Senaryosu:* Güvenlik sistemi dışındaki açık cihazları kapatır, güvenlik sistemlerini devreye alır.
  - *Gece Senaryosu:* Açık klimaları kapatır, lambaları ve güvenlik sistemlerini açar.
- **Kalıcı İşlem Geçmişi:** Cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemleri tarih-saat damgasıyla `islem_gecmisi.txt` dosyasının sonuna eklenir. Program yeniden başlatıldığında eski kayıtlar korunur ve menüden görüntülenebilir.
- **Hata Yönetimi:** Olmayan cihaz kimliği, aynı kimliğin tekrar eklenmesi, geçersiz aralık değerleri, kapalı veya ayarlanamayan cihazı ayarlama, sayı yerine farklı değer girilmesi ve dosya henüz yokken geçmiş görüntüleme durumlarında program çökmeden çalışmaya devam eder.

## Kullanılan OOP Kavramları
- **Soyutlama (Abstraction):** `Cihaz` sınıfı `abstract` olarak tanımlanarak tüm cihazlar için ortak bir şablon oluşturulmuştur. Ayrıca `IAyarlanabilir`, `IBildirimServisi` ve `ISenaryo` arayüzleri ile ortak davranışlar soyutlanmıştır.
- **Kalıtım (Inheritance):** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları ortak özellik ve metotları (`Kimlik`, `Ad`, `AcikMi`, `Ac()`, `Kapat()`) `Cihaz` taban sınıfından miras alır.
- **Çok Biçimlilik (Polymorphism):** `BilgileriGoster()` metodu `Cihaz` sınıfında `virtual`, alt sınıflarda `override` edilerek her cihazın kendi bilgilerini yazdırması sağlanmıştır. Ayrıca cihazlar `List<Cihaz>`, senaryolar ise `List<ISenaryo>` koleksiyonları üzerinden tek tip olarak yönetilir.
- **Kapsülleme (Encapsulation):** `CihazYoneticisi` içindeki listeler ve servisler (`_cihazlar`, `_senaryolar`, `_bildirimServisi`, `_kayitServisi`) ile `DosyaKayitServisi` içindeki `_dosyaYolu` alanı `private` tanımlanmıştır. `Ayarla()` metotlarında geçersiz değer girişleri kontrol altına alınmıştır.

## Kullanılan SOLID Prensipleri
- **Tek Sorumluluk Prensibi (SRP):** Her sınıf tek bir görev üstlenir. Cihaz sınıfları kendi durum ve kurallarını yönetir, `KonsolBildirimServisi` konsola bildirim yazar, `DosyaKayitServisi` yalnızca dosya kayıt/okuma işlemlerinden sorumludur, senaryo sınıfları ise yalnızca ilgili otomasyonu uygular.
- **Açık/Kapalı Prensibi (OCP):** Mevcut yapıyı bozmadan `Cihaz` sınıfından türeterek yeni cihaz türleri, `ISenaryo` arayüzünü uygulayarak yeni senaryolar veya `IBildirimServisi` ile yeni bildirim kanalları sisteme eklenebilir.
- **Liskov'un Yerine Geçme Prensibi (LSP):** `Lamba`, `Klima` ve `GuvenlikSistemi` nesneleri, taban sınıf olan `Cihaz` tipinin kullanıldığı her yerde (`List<Cihaz>`, `Ac()`, `Kapat()`, `BilgileriGoster()`) sorunsuz şekilde yerine geçebilir.
- **Arayüz Ayrımı Prensibi (ISP):** Ayarlama davranışı ayrı bir `IAyarlanabilir` arayüzüne bölünmüştür. Böylece `GuvenlikSistemi` desteklemediği bir `Ayarla()` metodunu uygulamak zorunda bırakılmaz.
- **Bağımlılıkların Tersine Çevrilmesi Prensibi (DIP):** `CihazYoneticisi`, somut bildirim ve senaryo sınıfları yerine `IBildirimServisi` ve `ISenaryo` arayüzlerine bağımlıdır; bildirim servisi yapıcı metot (Constructor Injection) aracılığıyla dışarıdan verilir.

## Programın Çalıştırılması

### Gereksinimler
- .NET SDK (.NET 6.0 veya üzeri)

### IDE Üzerinden Çalıştırma
1. Proje klasörünü **Visual Studio** veya **Visual Studio Code** ile açın.
2. Projeyi derleyip çalıştırın (`F5` veya `dotnet run`).
3. Açılan konsol menüsünden `1–7` arası numaraları girerek işlemleri gerçekleştirebilir, `0` ile çıkış yapabilirsiniz.
4. İlk kayıt oluşturan işlemden sonra `islem_gecmisi.txt` dosyası uygulamanın çalıştığı dizinde otomatik olarak oluşturulur.

### Program Çıktıları

<img width="771" height="767" alt="Ekran görüntüsü 2026-12-15 231522" src="https://github.com/user-attachments/assets/a961af39-cd3e-4537-91a9-c07507f0ceda" />


<img width="624" height="778" alt="Ekran görüntüsü 2026-12-15 231537" src="https://github.com/user-attachments/assets/78ae9d57-cd87-498b-bafe-80718c30c9cf" />


<img width="642" height="916" alt="Ekran görüntüsü 2026-12-15 231551" src="https://github.com/user-attachments/assets/9c8d22b5-33ea-42c8-8a48-c63ee948be74" />


<img width="820" height="924" alt="Ekran görüntüsü 2026-12-15 231604" src="https://github.com/user-attachments/assets/b017f0b6-e0f4-40e8-8de3-f8b6a43b2687" />


<img width="697" height="164" alt="Ekran görüntüsü 2026-12-15 231804" src="https://github.com/user-attachments/assets/b21db706-30b2-48f3-9a69-de0fefc530e2" />

