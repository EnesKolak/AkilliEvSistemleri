# AkilliEvSistemleri

### 1. Hafta 1 deki cihaz sınıfı ile hafta 2 de nasıl değişti?
Hafta 1 deki Cihaz sınıfı normal bir sınıftı ve her cihaz bu sınıfta üretiliyordu sadece enumlara göre o cihazın ne olduğunu anlayabiliyorduk fakat hafta 2 deki cihaz sınıfı abstract bir sınıf oldu ve bu diğer sınıfların oluşumunda büyük rol oynadı ve cihaz oluşturulurken artık kendi enumuna göre değil kendi sınıfına göre ayrışıyor diğer sınıflardan.

### 2. Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?
Artık her cihaz türünün kendine özgü özellikleri ve doğrulama kuralları bulunuyor. Tek sınıfta enum ile devam edilseydi cihazlar kendilerine ait olmayan alanları taşımak zorunda kalacak ve kod if/switch bloklarıyla karmaşıklaşacaktı. Ayrı sınıflar sayesinde kalıtım ve çok biçimlilik (polymorphism) uygulanarak daha düzenli ve genişletilebilir bir yapı kuruldu.

### 3. IAyarlanabilir neden yalnızca Lamba ve Klimada kullanıldı?
Ayarla yeteneği tüm cihazlar için ortak değildir; GuvenlikSistemi yalnızca açılıp kapatılabilir. Bu metot Cihaz sınıfına eklenseydi GuvenlikSistemi gereksiz bir davranışı miras almak zorunda kalacaktı. IAyarlanabilir arayüzü ile ayarlanabilme özelliği yalnızca bu yeteneğe sahip olan Lamba ve Klima sınıflarına tanımlandı ve her sınıf bu metodu kendi kurallarına göre uyguladı.
