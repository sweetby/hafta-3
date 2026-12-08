# Akıllı Ev Simülatörü

C# konsol uygulaması — 3. Hafta: `CihazYoneticisi` sınıfı ve `IBildirimServisi` ile bildirim sistemi.

Önceki haftalar: [hafta-1](https://github.com/sweetby/hafta-1), [hafta-2](https://github.com/sweetby/hafta-2)

## Hafta 3 Soruları

### CihazYoneticisi neden oluşturuldu?
Hafta 2'de `Program` sınıfı hem menüyü yönetiyor hem de cihaz listesini tutup cihazları arıyor, açıyor, kapatıyor ve ayarlıyordu. Tek bir sınıf birden fazla iş yapıyordu. `CihazYoneticisi` ile cihaz işlemleri ayrı bir sınıfa taşındı. Artık `Program` yalnızca menüyle ve kullanıcıyla ilgileniyor, `CihazYoneticisi` ise yalnızca cihazları yönetiyor. Böylece kod daha okunaklı, test edilebilir ve değiştirilmesi kolay hale geldi.

### CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?
`CihazYoneticisi`, somut `KonsolBildirimServisi` sınıfını değil `IBildirimServisi` interface'ini kullanır. Bildirimin nasıl gönderildiğini (konsol, SMS, e-posta) bilmez, yalnızca "bildirim gönder" der. Bu sayede ileride `SmsBildirimServisi` gibi yeni bir sınıf yazıldığında `CihazYoneticisi` sınıfında hiçbir değişiklik yapmak gerekmez.

### Bildirim servisi neden constructor üzerinden verilmektedir?
`CihazYoneticisi` servisi kendi içinde `new KonsolBildirimServisi()` ile oluştursaydı yine o sınıfa bağımlı olurdu. Servis dışarıdan, constructor üzerinden verildiğinde (Dependency Injection) hangi servisin kullanılacağına `Program` karar verir. Servisi değiştirmek için yalnızca `Program` içindeki tek satırı değiştirmek yeterlidir. Ayrıca constructor zorunlu olduğu için `CihazYoneticisi` bildirim servisi olmadan oluşturulamaz.

### Kullanılan SOLID prensipleri nelerdir?

| Prensip | Projede kullanımı | Amacı |
|---|---|---|
| **S** - Single Responsibility (Tek Sorumluluk) | `Program` yalnızca menüyü, `CihazYoneticisi` yalnızca cihaz işlemlerini, `KonsolBildirimServisi` yalnızca bildirim yazdırmayı yönetir. Cihaz sınıfları bildirimle ilgilenmez. | Her sınıfın değişmek için tek bir nedeni olsun. |
| **O** - Open/Closed (Açık/Kapalı) | Yeni bir bildirim yöntemi `IBildirimServisi`'ni uygulayan yeni bir sınıfla eklenir; mevcut kod değişmez. Yeni ayarlanabilir bir cihaz da `IAyarlanabilir`'i uygulayarak eklenebilir. | Sistem gelişmeye açık, mevcut kodun değiştirilmesine kapalı olsun. |
| **L** - Liskov Substitution (Yerine Geçme) | `Lamba`, `Klima` ve `GuvenlikSistemi`, `Cihaz` beklenen her yerde (liste, açma, kapatma) sorunsuz kullanılır. | Alt sınıflar üst sınıfın yerine programı bozmadan geçebilsin. |
| **I** - Interface Segregation (Arayüz Ayrımı) | Ayar özellikleri `Cihaz`'a değil ayrı `IAyarlanabilir` interface'ine konuldu. Güvenlik sistemi kullanmadığı ayar metotlarını uygulamak zorunda kalmaz. | Sınıflar kullanmadıkları metotlara zorlanmasın. |
| **D** - Dependency Inversion (Bağımlılığın Tersine Çevrilmesi) | `CihazYoneticisi`, `KonsolBildirimServisi`'ne değil `IBildirimServisi` soyutlamasına bağlıdır ve servis constructor ile verilir. | Üst seviye sınıflar alt seviye detaylara değil, soyutlamalara bağlı olsun. |

## Çalıştırma

```bash
cd hafta3
dotnet run
```
