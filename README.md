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
