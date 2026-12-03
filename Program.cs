using AracKiralama.Data;
using AracKiralama.Entities;
using AracKiralama.Services;

namespace AracKiralama
{
    internal class Program
    {
        static KiralamaServisi servis = new KiralamaServisi();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            VeriDepo.SeedAraclar();
            VeriDepo.SeedMusteriler();

            AnaSayfaYazdir();

            bool devam = true;
            while (devam)
            {
                MenuYazdir();
                string? secim = Console.ReadLine()?.Trim();

                switch (secim)
                {
                    case "1": MusaitAraclariListeleMenu(); break;
                    case "2": FiyatHesaplaMenu(); break;
                    case "3": RezervasyonYapMenu(); break;
                    case "4": AracTeslimAlMenu(); break;
                    case "5": servis.RezervasyonlariListele(); break;
                    case "6": servis.MusteriListele(); break;
                    case "7": MusteriEkleMenu(); break;
                    case "8": servis.IstatistikleriGoster(); break;
                    case "9": RezervasyonIptalMenu(); break;
                    case "0":
                        Console.WriteLine("\n  Güle güle!\n");
                        devam = false;
                        break;
                    default:
                        Console.WriteLine("  ⚠️  Geçersiz seçim.");
                        break;
                }
            }
        }

        
        static void AnaSayfaYazdir()
        {
            Console.Clear();
            Console.WriteLine(new string('═', 50));
            Console.WriteLine($"   {KiralamaServisi.SirketAdi}");
            Console.WriteLine(new string('═', 50));
        }

        static void MenuYazdir()
        {
        
            Console.WriteLine("   ANA MENÜ");
            Console.WriteLine(new string('─', 50));
            Console.WriteLine("  1 - Müsait Araçları Listele");
            Console.WriteLine("  2 - Fiyat Hesapla");
            Console.WriteLine("  3 - Rezervasyon Yap");
            Console.WriteLine("  4 - Araç Teslim Al");
            Console.WriteLine("  5 - Rezervasyonları Listele");
            Console.WriteLine("  6 - Müşterileri Listele");
            Console.WriteLine("  7 - Yeni Müşteri Ekle");
            Console.WriteLine("  8 - İstatistikler");
            Console.WriteLine("  9-  Rezervasyon İptal Et");
            Console.WriteLine("  0 - Çıkış");
            Console.WriteLine(new string('─', 50));
            Console.Write("  Seçiminiz: ");
        }

        static void MusaitAraclariListeleMenu()
        {
            Console.WriteLine("\n  Segment filtresi girin (boş bırakırsanız hepsi görünür):");
            Console.WriteLine("  [Ekonomi / Orta / Ust / Luks / SUV / Minivan / Ticari]");
            Console.Write("  Segment: ");
            string? segment = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(segment)) segment = null;
            servis.MusaitAraclariListele(segment);
        }

        static void FiyatHesaplaMenu()
        {
            servis.MusaitAraclariListele();

            Console.Write("\n  Araç ID: ");
            if (!int.TryParse(Console.ReadLine(), out int aracId)) { Console.WriteLine("Geçersiz ID."); return; }

            Console.Write("  Gün sayısı: ");
            if (!int.TryParse(Console.ReadLine(), out int gun)) { Console.WriteLine("Geçersiz gün."); return; }
            if (gun <= 0)
            {
                Console.WriteLine("Gün sayısı 0'dan büyük olmalıdır.");
                return;
            }

            servis.MusteriListele();
            Console.Write("  Müşteri ID (protokol indirimi için, boş geçilebilir): ");
            string? musteriInput = Console.ReadLine()?.Trim();
            Musteri? musteri = null;
            if (!string.IsNullOrEmpty(musteriInput) && int.TryParse(musteriInput, out int mId))
                musteri = servis.MusteriBul(mId);

            servis.FiyatHesapla(aracId, gun, musteri);
        }

        static void RezervasyonYapMenu()
        {
            servis.MusteriListele();
            Console.WriteLine("\n  Müşteri seçin veya yeni müşteri eklemek için 0 girin.");
            Console.Write("  Müşteri ID: ");

            if (!int.TryParse(Console.ReadLine(), out int musteriId))
            {
                Console.WriteLine("Geçersiz ID.");
                return;
            }

            if (musteriId == 0)
            {
                MusteriEkleMenu();

                servis.MusteriListele();
                Console.Write("\n  Yeni eklenen müşterinin ID'sini girin: ");

                if (!int.TryParse(Console.ReadLine(), out musteriId))
                {
                    Console.WriteLine("Geçersiz ID.");
                    return;
                }
            }

            Musteri? secilenMusteri = servis.MusteriBul(musteriId);

            if (secilenMusteri == null)
            {
                Console.WriteLine("Geçerli müşteri ID giriniz.");
                return;
            }

            if (secilenMusteri is YabanciMusteri yabanci && !yabanci.UluslararasiEhliyetVarMi)
            {
                Console.WriteLine("❌ Yabancı uyruklu müşterinin uluslararası ehliyeti yok. Rezervasyon yapılamaz.");
                return;
            }


            Console.Write("  Çıkış tarihi (gg.aa.yyyy, boş = bugün): ");
            string? cikisInput = Console.ReadLine()?.Trim();

            DateTime cikisTarihi;

            if (string.IsNullOrEmpty(cikisInput))
            {
                cikisTarihi = DateTime.Today;
            }
            else if (!DateTime.TryParseExact(cikisInput, "dd.MM.yyyy", null,
                System.Globalization.DateTimeStyles.None, out cikisTarihi))
            {
                Console.WriteLine("Geçersiz çıkış tarihi.");
                return;
            }

            Console.Write("  Teslim tarihi (gg.aa.yyyy): ");
            string? teslimInput = Console.ReadLine()?.Trim();

            if (!DateTime.TryParseExact(teslimInput, "dd.MM.yyyy", null,
                System.Globalization.DateTimeStyles.None, out DateTime teslimTarihi))
            {
                Console.WriteLine("Geçersiz teslim tarihi.");
                return;
            }

            if (teslimTarihi <= cikisTarihi)
            {
                Console.WriteLine("Teslim tarihi çıkış tarihinden sonra olmalıdır.");
                return;
            }

            List<Arac> uygunAraclar = servis.MusaitAraclariGetir(cikisTarihi, teslimTarihi);

            Console.WriteLine("\n" + new string('═', 70));
            Console.WriteLine($"  {cikisTarihi:dd.MM.yyyy} - {teslimTarihi:dd.MM.yyyy} ARASI UYGUN ARAÇLAR");
            Console.WriteLine(new string('─', 70));

            if (uygunAraclar.Count == 0)
            {
                Console.WriteLine("  Bu tarih aralığında uygun araç bulunamadı.");
                Console.WriteLine(new string('═', 70));
                return;
            }

            foreach (var a in uygunAraclar)
                Console.WriteLine("  " + a.AracBilgileri());

            Console.WriteLine(new string('═', 70));

            Console.Write("  Araç ID: ");
            if (!int.TryParse(Console.ReadLine(), out int aracId))
            {
                Console.WriteLine("Geçersiz ID.");
                return;
            }

            Arac? secilenArac = servis.AracBul(aracId);

            if (secilenArac == null)
            {
                Console.WriteLine("❌ Araç bulunamadı.");
                return;
            }

            if (!uygunAraclar.Any(a => a.AracId == aracId))
            {
                Console.WriteLine("❌ Seçtiğiniz araç bu tarih aralığı için uygun değil.");
                return;
            }

            if (secilenMusteri.EhliyetSinifi != secilenArac.Model.GerekenEhliyetSinifi)
            {
                Console.WriteLine($"❌ Bu araç için {secilenArac.Model.GerekenEhliyetSinifi} sınıfı ehliyet gerekiyor. Müşterinin ehliyeti: {secilenMusteri.EhliyetSinifi}");
                return;
            }

            Console.Write("  Ek sigorta eklensin mi? (e/h): ");
            bool ekSigorta = Console.ReadLine()?.Trim().ToLower() == "e";

            servis.RezervasyonOlustur(musteriId, aracId, cikisTarihi, teslimTarihi, ekSigorta);
        }

        static void AracTeslimAlMenu()
        {
            servis.RezervasyonlariListele();

            if (VeriDepo.Rezervasyonlar.Count == 0)
            return;

            Console.Write("\n  Rezervasyon ID: ");
            if (!int.TryParse(Console.ReadLine(), out int rezId)) { Console.WriteLine("Geçersiz ID."); return; }

            Console.Write("  Teslim KM: ");
            if (!int.TryParse(Console.ReadLine(), out int km)) { Console.WriteLine("Geçersiz KM."); return; }

            servis.AracTeslimAl(rezId, km);
        }

        // 7 - Yeni Müşteri Ekle
        static void MusteriEkleMenu()
        {
            Console.WriteLine("\n  YENİ MÜŞTERİ EKLEME");
            
            Console.Write("  Ad: ");
            string ad = Console.ReadLine() ?? "";
            
            Console.Write("  Soyad: ");
            string soyad = Console.ReadLine() ?? "";
            
            Console.Write("  TC No (yabancı için boş bırakın): ");
            string? tcNo = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(tcNo)) tcNo = null;
            
            Console.Write("  Telefon: ");
            string telefon = Console.ReadLine() ?? "";

            Console.Write("  Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("  Ehliyet sınıfı (B/C1): ");
            string ehliyetSinifi = Console.ReadLine()?.Trim().ToUpper() ?? "B";

            if (string.IsNullOrWhiteSpace(ehliyetSinifi))
            ehliyetSinifi = "B";

            string? pasaportNo = null;
            bool uluslararasiEhliyetVarMi = false;

            if (tcNo == null)
            {
                Console.Write("  Pasaport No: ");
                pasaportNo = Console.ReadLine()?.Trim();

                Console.Write("  Uluslararası ehliyeti var mı? (e/h): ");
                uluslararasiEhliyetVarMi = Console.ReadLine()?.Trim().ToLower() == "e";
            }

            Console.Write("  Kurum adı (protokol için, boş geçilebilir): ");
            string? kurum = Console.ReadLine()?.Trim();
            string? unvan = null;
            if (!string.IsNullOrEmpty(kurum))
            {
                Console.Write("  Unvan: ");
                unvan = Console.ReadLine()?.Trim();
            }

            try
            {
                var m = servis.MusteriEkle(ad, soyad, tcNo, telefon, email, ehliyetSinifi, pasaportNo, kurum, unvan, uluslararasiEhliyetVarMi);
                Console.WriteLine($"\n✅ Müşteri eklendi: {m.MusteriBilgileri()}");
            }
            catch (ArgumentException hata)
            {
                Console.WriteLine($"❌ Hata: {hata.Message}");
            }
        }

        static void RezervasyonIptalMenu()
        {
            Console.WriteLine("\n--- Rezervasyon İptal Et ---");

            servis.RezervasyonlariListele();

            Console.Write("  İptal edilecek Rezervasyon ID: ");
            
            if (!int.TryParse(Console.ReadLine(), out int rezervasyonId))
            {
                Console.WriteLine("Geçersiz rezervasyon ID.");
                return;
            }

            servis.RezervasyonIptal(rezervasyonId);
        }

    }
}
