using System.Linq;
using System.IO;
using AracKiralama.Data;
using AracKiralama.Entities;

namespace AracKiralama.Services
{
    public class KiralamaServisi
    {
        private static string sirketAdi = "ÜRÜN RENT A CAR";
        public static string SirketAdi => sirketAdi;

        public void Log(string mesaj, string dosyaAdi = "islem_log.txt")
        {
            try
            {
                string yol = AppContext.BaseDirectory + dosyaAdi;
                FileStream fs = new FileStream(yol, FileMode.Append);
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {mesaj}");
                fs.Flush();
                sw.Close();
                fs.Close();
            }
            catch { }
        }


        public Musteri? MusteriBul(int musteriId)
        {
            return VeriDepo.Musteriler.Find(m => m.MusteriId == musteriId);
            
        }

        public void MusteriListele()
        {
            Console.WriteLine("\n" + new string('═', 60));
            Console.WriteLine($"  MÜŞTERİ LİSTESİ  (Toplam: {VeriDepo.Musteriler.Count})");
            Console.WriteLine(new string('─', 60));
            foreach (var m in VeriDepo.Musteriler)
                Console.WriteLine("  " + m.MusteriBilgileri());
            Console.WriteLine(new string('═', 60));
        }

        public Musteri MusteriEkle(string ad, string soyad, string? tcNo,
                    string telefon, string email,
                    string ehliyetSinifi,
                    string? pasaportNo = null,
                    string? kurumAdi = null,
                    string? unvan = null,
                    bool uluslararasiEhliyetVarMi = true)
        {
            if (!string.IsNullOrWhiteSpace(tcNo) &&
            VeriDepo.Musteriler.OfType<YerliMusteri>().Any(m => m.TcNo == tcNo))
            {
                throw new ArgumentException("Bu TC No ile kayıtlı müşteri zaten var.");
            }

            if (tcNo == null && string.IsNullOrWhiteSpace(pasaportNo))
            {
                throw new ArgumentException("Yabancı müşteri için pasaport no zorunludur.");
            }

            Musteri yeni;

            if (tcNo != null)
            {
                yeni = new YerliMusteri(
                    VeriDepo.YeniMusteriId(), ad, soyad, tcNo, telefon, email, ehliyetSinifi);
            }
            else
            {
                yeni = new YabanciMusteri(
                    VeriDepo.YeniMusteriId(), ad, soyad, telefon, email, pasaportNo!, uluslararasiEhliyetVarMi, ehliyetSinifi);
            }
            yeni.KurumAdi = kurumAdi;
            yeni.Unvan = unvan;

            VeriDepo.Musteriler.Add(yeni);

            Log($"MÜŞTERİ EKLENDİ | {yeni.AdSoyad} | ID: {yeni.MusteriId}");

            return yeni;
        }


  
        public List<Arac> MusaitAraclariGetir(string? segment = null)
        {
            if (segment == null)
                return VeriDepo.Araclar.FindAll(a => a.Musait);
            return VeriDepo.Araclar.FindAll(a => a.Musait && a.Segment == segment);
        }

        public List<Arac> MusaitAraclariGetir(DateTime cikisTarihi, DateTime teslimTarihi, string? segment = null)
        {
            bool kisAyinaDenkGeliyor = RezervasyonKisAyinaDenkGeliyorMu(cikisTarihi, teslimTarihi);

            return VeriDepo.Araclar.FindAll(a =>
                a.Musait &&
                (segment == null || a.Segment == segment) &&
                !TarihCakismasiVarMi(a.AracId, cikisTarihi, teslimTarihi) &&
                (!kisAyinaDenkGeliyor || a.KisLastigiTakiliMi)
            );
        }

        public void MusaitAraclariListele() => MusaitAraclariListele(null);

        public void MusaitAraclariListele(string? segment)
        {
            var liste = MusaitAraclariGetir(segment);
            string baslik = segment == null ? "TÜM MÜSAİT ARAÇLAR" : $"{segment.ToUpper()} SEGMENTİ";

            Console.WriteLine("\n" + new string('═', 70));
            Console.WriteLine($"  {baslik}  (Toplam: {liste.Count})");
            Console.WriteLine(new string('─', 70));

            if (liste.Count == 0)
            {
                Console.WriteLine("  Uygun araç bulunamadı.");
            }
            else
            {
                foreach (var a in liste)
                    Console.WriteLine("  " + a.AracBilgileri());
            }
            Console.WriteLine(new string('═', 70));
        }

        public Arac? AracBul(int aracId)
            => VeriDepo.Araclar.Find(a => a.AracId == aracId);

        public bool TarihCakismasiVarMi(int aracId, DateTime yeniCikis, DateTime yeniTeslim)

        {
            foreach (var r in VeriDepo.Rezervasyonlar)
            {
                
                if (r.Durum == "Iptal" || r.Durum == "Bitti")
                    continue;

   
                if (r.Arac.AracId != aracId)
                    continue;

  
                bool cakismaVar =
                    yeniCikis < r.PlanlananTeslimTarihi &&
                    yeniTeslim > r.CikisTarihi;

                if (cakismaVar)
                    return true;
            }

            return false;
        }

        private bool RezervasyonKisAyinaDenkGeliyorMu(DateTime cikisTarihi, DateTime teslimTarihi)
        {
            DateTime tarih = cikisTarihi.Date;

            while (tarih < teslimTarihi.Date)
            {
                if (tarih.Month == 12 || tarih.Month == 1 || tarih.Month == 2)
                    return true;

                tarih = tarih.AddDays(1);
            }

            return false;
        }



        

      
        public void FiyatHesapla(int aracId, int gunSayisi, Musteri? musteri = null)
        {
            var arac = AracBul(aracId);
            if (arac == null) { Console.WriteLine("Araç bulunamadı."); return; }

            var sf = VeriDepo.SegmentFiyatiBul(arac.Segment);
            if (sf == null) { Console.WriteLine("Segment fiyatı bulunamadı."); return; }

            double hamToplam = sf.HamToplamHesapla(arac.Model.SanzimanTipi, gunSayisi);
            double maxIndirim = 0;
            ProtokolIndirimi? uygulananIndirim = null;

            if (musteri != null)
            {
                var indirimler = VeriDepo.MusteriIcinIndirimler(musteri);
                foreach (var ind in indirimler)
                {
                    if (ind.IndirimOrani > maxIndirim)
                    {
                        maxIndirim = ind.IndirimOrani;
                        uygulananIndirim = ind;
                    }
                }
            }

            Console.WriteLine("\n" + new string('═', 55));
            Console.WriteLine("  FİYAT HESAPLAMA");
            Console.WriteLine(new string('─', 55));
            Console.WriteLine($"  Araç         : {arac.Model.TamAdi} ({arac.Plaka})");
            Console.WriteLine($"  Segment      : {arac.Segment}");
            Console.WriteLine($"  Şanzıman     : {arac.Model.SanzimanTipi}");
            Console.WriteLine($"  Süre         : {gunSayisi} gün → {sf.TarifeAdi(gunSayisi)} tarife");
            Console.WriteLine($"  Baz Fiyat    : {sf.BazGunlukFiyat:N0} TL/gün");
            Console.WriteLine($"  Efektif/Gün  : {sf.EfektifGunlukFiyatHesapla(arac.Model.SanzimanTipi, gunSayisi):N2} TL");
            Console.WriteLine($"  Ham Toplam   : {hamToplam:N2} TL");

            if (uygulananIndirim != null)
            {
                Console.WriteLine($"  İndirim      : {uygulananIndirim.IndirimAciklamasi}");
                Console.WriteLine($"  İndirim Tutar: -{hamToplam * maxIndirim:N2} TL");
            }
            else
            {
                Console.WriteLine("  İndirim      : Yok");
            }

            double netTutar = Math.Round(hamToplam * (1 - maxIndirim), 2);
            Console.WriteLine($"  NET TUTAR    : {netTutar:N2} TL");
            Console.WriteLine(new string('═', 55));
        }

        

        public Rezervasyon? RezervasyonOlustur(int musteriId, int aracId,
                                               DateTime cikisTarihi, DateTime teslimTarihi,
                                               bool ekSigorta = false)
        {
            var musteri = MusteriBul(musteriId);
            if (musteri == null) { Console.WriteLine("❌ Müşteri bulunamadı."); return null; }


        

            var arac = AracBul(aracId);
            if (arac == null) { Console.WriteLine("❌ Araç bulunamadı."); return null; }

            if (!arac.Musait)
            {
                Console.WriteLine($"❌ Bu araç şu an müsait değil. Durum: {arac.Durum}");
                return null;
            }

            bool kisAyinaDenkGeliyor = RezervasyonKisAyinaDenkGeliyorMu(cikisTarihi, teslimTarihi);

            if (kisAyinaDenkGeliyor && !arac.KisLastigiTakiliMi)
            {
                Console.WriteLine("❌ Rezervasyon tarihi kış ayına denk geldiği için kış lastiği takılı olmayan araç kiralanamaz.");
                Log($"KIŞ LASTİĞİ ENGELİ | Araç: {arac.Plaka} | Tarih: {cikisTarihi:dd.MM.yyyy} - {teslimTarihi:dd.MM.yyyy}");
                return null;
            }

            if (teslimTarihi <= cikisTarihi)
            {
                Console.WriteLine("❌ Teslim tarihi çıkış tarihinden sonra olmalıdır.");
                return null;
            }

            if (TarihCakismasiVarMi(aracId, cikisTarihi, teslimTarihi))
            {
                Console.WriteLine("❌ Bu araç seçilen tarih aralığında zaten rezerve edilmiş.");
                return null;
            }

            if (!musteri.EhliyetGecerliMi)
            {
                Console.WriteLine("❌ Müşterinin ehliyeti geçerli değil. Rezervasyon yapılamaz.");
                return null;
            }

            if (musteri.EhliyetYasi < 2)
            {
                Console.WriteLine("❌ Ehliyet süresi 2 yıldan az olduğu için rezervasyon yapılamaz.");
                return null;
            }

            if (musteri is YabanciMusteri yabanci && !yabanci.UluslararasiEhliyetVarMi)
            {
                Console.WriteLine("❌ Yabancı uyruklu müşterinin uluslararası ehliyeti yok. Rezervasyon yapılamaz.");
                Log($"EHLİYET ENGELİ | Yabancı müşteri: {musteri.AdSoyad} | Araç ID: {aracId}");
                return null;
            }

            if (musteri.EhliyetSinifi != arac.Model.GerekenEhliyetSinifi)
            {
                Console.WriteLine($"❌ Bu araç için {arac.Model.GerekenEhliyetSinifi} sınıfı ehliyet gerekiyor. Müşterinin ehliyeti: {musteri.EhliyetSinifi}");
                Log($"EHLİYET SINIFI ENGELİ | Müşteri: {musteri.AdSoyad} | Ehliyet: {musteri.EhliyetSinifi} | Gerekli: {arac.Model.GerekenEhliyetSinifi} | Araç: {arac.Plaka}");
                return null;
            }

            var sf = VeriDepo.SegmentFiyatiBul(arac.Segment);
            if (sf == null) { Console.WriteLine("❌ Segment fiyatı bulunamadı."); return null; }

            var rez = new Rezervasyon(VeriDepo.YeniRezervasyonId(), musteri, arac,
                                      cikisTarihi, teslimTarihi, sf, ekSigorta);

         
            foreach (var ind in VeriDepo.MusteriIcinIndirimler(musteri))
                rez.IndirimEkle(ind);

           

            if (cikisTarihi.Date <= DateTime.Today && teslimTarihi.Date >= DateTime.Today)
            {
                arac.Durum = "Kirada";
            }

            VeriDepo.Rezervasyonlar.Add(rez);
            Log($"REZERVASYON OLUŞTU | ID: {rez.RezervasyonId} | Müşteri: {musteri.AdSoyad} | Araç: {arac.Plaka} | Tutar: {rez.ToplamTutarHesapla():N2} TL");

            Console.WriteLine($"\n✅ Rezervasyon #{rez.RezervasyonId} başarıyla oluşturuldu.");
            rez.OzetYazdir(true);
            return rez;
        }

        public void AracTeslimAl(int rezervasyonId, int gercekTeslimKm)
        {
            var rez = VeriDepo.Rezervasyonlar.Find(r => r.RezervasyonId == rezervasyonId);
            if (rez == null) { Console.WriteLine("❌ Rezervasyon bulunamadı."); return; }
            if (rez.Durum == "Bitti") { Console.WriteLine("⚠️ Bu rezervasyon zaten tamamlandı."); return; }
            if (gercekTeslimKm < rez.Arac.MevcutKm)
            {
                Console.WriteLine("❌ Teslim KM, mevcut KM'den düşük olamaz.");
                return;
            }
            if (rez.Durum == "Iptal")
            {
                Console.WriteLine("❌ İptal edilmiş rezervasyon teslim alınamaz.");
                return;
            }

            rez.GercekTeslimTarihi = DateTime.Now;
            rez.Durum = "Bitti";

        
            rez.Arac.MevcutKm = gercekTeslimKm;
            rez.Arac.Durum = "Kiralanabilir";

            double gecikmeUcreti = rez.GecikmeUcretiHesapla();

            Console.WriteLine($"\n✅ Araç teslim alındı. Rezervasyon #{rezervasyonId} tamamlandı.");

            if (gecikmeUcreti > 0)
                Console.WriteLine($"  ⚠️ GECİKME: {rez.GecikmeGunSayisi} gün | Ek Ücret: {gecikmeUcreti:N2} TL");

            Log($"ARAÇ TESLİM | Rezervasyon: {rezervasyonId} | Araç: {rez.Arac.Plaka} | KM: {gercekTeslimKm} | Gecikme: {gecikmeUcreti:N2} TL");
        }

        public void RezervasyonIptal(int rezervasyonId)
        {
            var rez = VeriDepo.Rezervasyonlar.Find(r => r.RezervasyonId == rezervasyonId);
            if (rez == null) { Console.WriteLine("❌ Rezervasyon bulunamadı."); return; }
            if (rez.Durum == "Bitti") { Console.WriteLine("❌ Tamamlanan rezervasyon iptal edilemez."); return; }

            rez.Durum = "Iptal";
            rez.Arac.Durum = "Kiralanabilir";

            Console.WriteLine($"✅ Rezervasyon #{rezervasyonId} iptal edildi.");
            Log($"REZERVASYON İPTAL | ID: {rezervasyonId} | Müşteri: {rez.Musteri.AdSoyad}");
        }

        public void RezervasyonlariListele()
        {
            Console.WriteLine("\n" + new string('═', 70));
            Console.WriteLine($"  REZERVASYONLAR  (Toplam: {VeriDepo.Rezervasyonlar.Count})");
            Console.WriteLine(new string('─', 70));

            if (VeriDepo.Rezervasyonlar.Count == 0)
            {
                Console.WriteLine("  Henüz rezervasyon yok.");
            }
            else
            {
                foreach (var r in VeriDepo.Rezervasyonlar)
                {
                    Console.WriteLine($"  #{r.RezervasyonId} | {r.Musteri.AdSoyad} | {r.Arac.Model.TamAdi} ({r.Arac.Plaka}) | " +
                                      $"{r.CikisTarihi:dd.MM.yyyy} → {r.PlanlananTeslimTarihi:dd.MM.yyyy} | " +
                                      $"{r.Durum} | {r.ToplamTutarHesapla():N2} TL");
                }
            }
            Console.WriteLine(new string('═', 70));
        }


        public void IstatistikleriGoster()
        {
            int toplamArac = VeriDepo.Araclar.Count;
            int musaitArac = VeriDepo.Araclar.FindAll(a => a.Musait).Count;
            int kiradaArac = VeriDepo.Araclar.FindAll(a => a.Durum == "Kirada").Count;
            int toplamMüsteri = VeriDepo.Musteriler.Count;
            int aktifRez = VeriDepo.Rezervasyonlar.FindAll(r => r.Durum == "Basladi").Count;

            double toplamCiro = 0;
            foreach (var r in VeriDepo.Rezervasyonlar)
                if (r.Durum == "Bitti")
                    toplamCiro += r.ToplamTutarHesapla();

            Console.WriteLine("\n" + new string('═', 50));
            Console.WriteLine($"  {sirketAdi} — İSTATİSTİKLER");
            Console.WriteLine(new string('─', 50));
            Console.WriteLine($"  Toplam Araç Sayısı    : {toplamArac}  (static: {Arac.ToplamAracSayisi})");
            Console.WriteLine($"  Müsait Araç           : {musaitArac}");
            Console.WriteLine($"  Kiradaki Araç         : {kiradaArac}");
            Console.WriteLine($"  Toplam Müşteri        : {toplamMüsteri}  (static: {Musteri.ToplamMusteriSayisi})");
            Console.WriteLine($"  Aktif Rezervasyon     : {aktifRez}");
            Console.WriteLine($"  Toplam Rezervasyon    : {Rezervasyon.ToplamRezervasyonSayisi} (static)");
            Console.WriteLine($"  Toplam Ciro (Bitti)   : {toplamCiro:N2} TL");
            Console.WriteLine(new string('═', 50));
        }
    }
}
