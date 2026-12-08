using System;
using System.Collections.Generic;
using System.Linq;

namespace AkilliEv.Hafta3
{
    // ===================== BİLDİRİM KATMANI =====================

    // İster 2: Bildirim gönderme davranışını temsil eden interface.
    // İleride SmsBildirimServisi, EpostaBildirimServisi gibi sınıflar da bunu uygulayabilir.
    public interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    // İster 3: Bildirimleri ekrana yazdıran servis.
    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
    }

    // ===================== CİHAZ YAPISI (Hafta 2'den korunur) =====================

    public interface IAyarlanabilir
    {
        string AyarAdi { get; }       // "Parlaklık" veya "Hedef sıcaklık"
        string GecerliAralik { get; } // Kullanıcıya gösterilecek aralık bilgisi
        string MevcutAyar { get; }    // Bildirimde kullanılacak biçimli değer: "%70", "22 °C"
        bool Ayarla(int deger);       // Geçersizse değer değişmez ve false döner
    }

    // İster 8: Cihaz sınıfları bildirimle ilgilenmez, yalnızca kendi durumunu yönetir.
    public abstract class Cihaz
    {
        public int Kimlik { get; }
        public string Ad { get; }
        public bool AcikMi { get; private set; }

        public abstract string Tur { get; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false; // Yeni cihazlar kapalı başlar
        }

        public void Ac()
        {
            AcikMi = true;
        }

        public void Kapat()
        {
            AcikMi = false;
        }

        protected abstract string OzelBilgi();

        public void BilgileriGoster()
        {
            Console.WriteLine($"[{Kimlik}] {Ad} ({Tur}) - {OzelBilgi()}");
        }
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; } = 50;

        public override string Tur => "Lamba";
        public string AyarAdi => "Parlaklık";
        public string GecerliAralik => "1-100 (%)";
        public string MevcutAyar => $"%{Parlaklik}";

        public Lamba(int kimlik, string ad) : base(kimlik, ad) { }

        public bool Ayarla(int deger)
        {
            if (deger < 1 || deger > 100)
                return false;

            Parlaklik = deger;
            return true;
        }

        protected override string OzelBilgi()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"{durum}, Parlaklık: %{Parlaklik}";
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; } = 24;

        public override string Tur => "Klima";
        public string AyarAdi => "Hedef sıcaklık";
        public string GecerliAralik => "16-30 (°C)";
        public string MevcutAyar => $"{HedefSicaklik} °C";

        public Klima(int kimlik, string ad) : base(kimlik, ad) { }

        public bool Ayarla(int deger)
        {
            if (deger < 16 || deger > 30)
                return false;

            HedefSicaklik = deger;
            return true;
        }

        protected override string OzelBilgi()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"{durum}, Hedef sıcaklık: {HedefSicaklik} °C";
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public override string Tur => "Güvenlik Sistemi";

        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad) { }

        protected override string OzelBilgi()
        {
            return AcikMi ? "Açık" : "Kapalı";
        }
    }

    // ===================== CİHAZ YÖNETİCİSİ =====================

    // İşlemlerin sonucunu menüye bildirmek için kullanılır.
    // Böylece hata mesajlarını kullanıcıya menü gösterir, yönetici konsola bağımlı olmaz.
    public enum IslemSonucu
    {
        Basarili,
        CihazBulunamadi,
        KimlikZatenVar,
        AyarlanabilirDegil,
        CihazKapali,
        GecersizDeger
    }

    // İster 4-5: Cihaz listesini ve cihaz işlemlerini yöneten ayrı sınıf.
    public class CihazYoneticisi
    {
        private readonly List<Cihaz> cihazlar = new List<Cihaz>();

        // İster 6 ve 10: Somut sınıfa (KonsolBildirimServisi) değil, interface'e bağlıdır.
        // Servis içeride "new" ile oluşturulmaz, constructor üzerinden dışarıdan verilir.
        private readonly IBildirimServisi bildirimServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            this.bildirimServisi = bildirimServisi;
        }

        public IslemSonucu CihazEkle(Cihaz cihaz)
        {
            if (cihazlar.Any(c => c.Kimlik == cihaz.Kimlik))
                return IslemSonucu.KimlikZatenVar;

            cihazlar.Add(cihaz);
            bildirimServisi.BildirimGonder($"{cihaz.Ad} eklendi.");
            return IslemSonucu.Basarili;
        }

        public Cihaz? CihazBul(int kimlik)
        {
            return cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
        }

        public IReadOnlyList<Cihaz> CihazlariListele()
        {
            return cihazlar.AsReadOnly();
        }

        public IslemSonucu CihazAc(int kimlik)
        {
            Cihaz? cihaz = CihazBul(kimlik);
            if (cihaz == null)
                return IslemSonucu.CihazBulunamadi;

            cihaz.Ac();
            bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
            return IslemSonucu.Basarili;
        }

        public IslemSonucu CihazKapat(int kimlik)
        {
            Cihaz? cihaz = CihazBul(kimlik);
            if (cihaz == null)
                return IslemSonucu.CihazBulunamadi;

            cihaz.Kapat();
            bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
            return IslemSonucu.Basarili;
        }

        // Değer sormadan önce cihazın ayarlanıp ayarlanamayacağını kontrol eder.
        public IslemSonucu AyarlanabilirMi(int kimlik)
        {
            Cihaz? cihaz = CihazBul(kimlik);
            if (cihaz == null)
                return IslemSonucu.CihazBulunamadi;

            if (cihaz is not IAyarlanabilir)
                return IslemSonucu.AyarlanabilirDegil;

            if (!cihaz.AcikMi)
                return IslemSonucu.CihazKapali;

            return IslemSonucu.Basarili;
        }

        public IslemSonucu CihazAyarla(int kimlik, int deger)
        {
            IslemSonucu kontrol = AyarlanabilirMi(kimlik);
            if (kontrol != IslemSonucu.Basarili)
                return kontrol;

            Cihaz cihaz = CihazBul(kimlik)!;
            IAyarlanabilir ayarlanabilir = (IAyarlanabilir)cihaz;

            if (!ayarlanabilir.Ayarla(deger))
                return IslemSonucu.GecersizDeger; // Mevcut değer korunur, bildirim gönderilmez

            bildirimServisi.BildirimGonder(
                $"{cihaz.Ad} {ayarlanabilir.AyarAdi.ToLower()} {ayarlanabilir.MevcutAyar} olarak ayarlandı.");
            return IslemSonucu.Basarili;
        }
    }

    // ===================== PROGRAM (yalnızca menü) =====================

    internal class Program
    {
        static CihazYoneticisi yonetici = null!;

        static void Main(string[] args)
        {
            // Hangi bildirim servisinin kullanılacağına burada karar verilir.
            // SMS'e geçmek için yalnızca bu satır değişir, CihazYoneticisi'ne dokunulmaz.
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            yonetici = new CihazYoneticisi(bildirimServisi);

            // Başlangıç cihazları
            yonetici.CihazEkle(new Lamba(1, "Salon Lambası"));
            yonetici.CihazEkle(new Klima(2, "Yatak Odası Kliması"));
            yonetici.CihazEkle(new GuvenlikSistemi(3, "Ev Güvenlik Sistemi"));

            bool devam = true;

            while (devam)
            {
                Console.WriteLine();
                Console.WriteLine("===== AKILLI EV SİSTEMİ =====");
                Console.WriteLine("1 - Cihazları Listele");
                Console.WriteLine("2 - Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string? secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        CihazlariListele();
                        break;
                    case "2":
                        CihazEkle();
                        break;
                    case "3":
                        SonucuGoster(yonetici.CihazAc(SayiAl("Cihaz kimliği: ")));
                        break;
                    case "4":
                        SonucuGoster(yonetici.CihazKapat(SayiAl("Cihaz kimliği: ")));
                        break;
                    case "5":
                        CihazAyarla();
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Programdan çıkılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim!");
                        break;
                }
            }
        }

        static void CihazlariListele()
        {
            IReadOnlyList<Cihaz> liste = yonetici.CihazlariListele();

            if (liste.Count == 0)
            {
                Console.WriteLine("Kayıtlı cihaz yok.");
                return;
            }

            Console.WriteLine("--- Cihaz Listesi ---");
            foreach (Cihaz cihaz in liste)
            {
                cihaz.BilgileriGoster();
            }
        }

        static void CihazEkle()
        {
            int kimlik = SayiAl("Cihaz kimliği: ");

            if (yonetici.CihazBul(kimlik) != null)
            {
                SonucuGoster(IslemSonucu.KimlikZatenVar);
                return;
            }

            Console.Write("Cihaz adı: ");
            string? ad = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Cihaz adı boş olamaz!");
                return;
            }

            Console.WriteLine("Cihaz türü:");
            Console.WriteLine("1 - Lamba");
            Console.WriteLine("2 - Klima");
            Console.WriteLine("3 - Güvenlik Sistemi");
            Console.Write("Seçiminiz: ");
            string? turSecim = Console.ReadLine();

            Cihaz? yeniCihaz = turSecim switch
            {
                "1" => new Lamba(kimlik, ad),
                "2" => new Klima(kimlik, ad),
                "3" => new GuvenlikSistemi(kimlik, ad),
                _ => null
            };

            if (yeniCihaz == null)
            {
                Console.WriteLine("Geçersiz cihaz türü!");
                return;
            }

            SonucuGoster(yonetici.CihazEkle(yeniCihaz));
        }

        static void CihazAyarla()
        {
            int kimlik = SayiAl("Cihaz kimliği: ");

            // Önce cihazın ayarlanabilir olup olmadığı kontrol edilir
            IslemSonucu kontrol = yonetici.AyarlanabilirMi(kimlik);
            if (kontrol != IslemSonucu.Basarili)
            {
                SonucuGoster(kontrol);
                return;
            }

            IAyarlanabilir ayarlanabilir = (IAyarlanabilir)yonetici.CihazBul(kimlik)!;
            int deger = SayiAl($"Yeni {ayarlanabilir.AyarAdi.ToLower()} değeri ({ayarlanabilir.GecerliAralik}): ");

            IslemSonucu sonuc = yonetici.CihazAyarla(kimlik, deger);
            if (sonuc == IslemSonucu.GecersizDeger)
            {
                Console.WriteLine($"Geçersiz değer! Geçerli aralık: {ayarlanabilir.GecerliAralik}. Mevcut ayar korundu.");
                return;
            }

            SonucuGoster(sonuc);
        }

        // İster 9: Hatalı durumlarda kullanıcı bilgilendirilir, program çalışmaya devam eder.
        // Başarılı durumda bir şey yazılmaz; bildirimi zaten bildirim servisi gönderir.
        static void SonucuGoster(IslemSonucu sonuc)
        {
            switch (sonuc)
            {
                case IslemSonucu.CihazBulunamadi:
                    Console.WriteLine("Bu kimliğe sahip bir cihaz bulunamadı!");
                    break;
                case IslemSonucu.KimlikZatenVar:
                    Console.WriteLine("Bu kimliğe sahip bir cihaz zaten var!");
                    break;
                case IslemSonucu.AyarlanabilirDegil:
                    Console.WriteLine("Bu cihaz ayarlanabilir değildir. Yalnızca açılıp kapatılabilir.");
                    break;
                case IslemSonucu.CihazKapali:
                    Console.WriteLine("Cihaz kapalı. Ayarlamak için önce cihazı açınız.");
                    break;
                case IslemSonucu.GecersizDeger:
                    Console.WriteLine("Geçersiz değer! Mevcut ayar korundu.");
                    break;
            }
        }

        static int SayiAl(string mesaj)
        {
            while (true)
            {
                Console.Write(mesaj);
                string? giris = Console.ReadLine();

                if (int.TryParse(giris, out int sayi))
                    return sayi;

                Console.WriteLine("Lütfen geçerli bir sayı giriniz.");
            }
        }
    }
}
