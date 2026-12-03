namespace AracKiralama.Entities
{
   
    public class Rezervasyon
    {
        private DateTime planlananTeslimTarihi;
        private string durum; // Basladi / Bitti / Iptal

        private static int toplamRezervasyonSayisi = 0;
        public static int ToplamRezervasyonSayisi => toplamRezervasyonSayisi;

        // Fiyatlandırma için gerekli referanslar
        public SegmentFiyati SegmentFiyati { get; set; }
        public List<ProtokolIndirimi> UygulanabilirIndirimler { get; private set; } = new();

        public int RezervasyonId { get; set; }
        public Musteri Musteri { get; set; }
        public Arac Arac { get; set; }
        public DateTime CikisTarihi { get; set; }
        public bool EkSigortaVarMi { get; set; }
        public DateTime? GercekTeslimTarihi { get; set; }

        
        public DateTime PlanlananTeslimTarihi
        {
            get => planlananTeslimTarihi;
            set
            {
                if (value <= CikisTarihi)
                    throw new ArgumentException("Teslim tarihi çıkış tarihinden sonra olmalıdır.");
                planlananTeslimTarihi = value;
            }
        }

        public string Durum
        {
            get => durum;
            set
            {
                string[] gecerliDurumlar = { "Planlandı", "Basladi", "Bitti", "Iptal" };
                if (Array.Exists(gecerliDurumlar, d => d == value))
                    durum = value;
                else
                    throw new ArgumentException($"Geçersiz durum: {value}");
            }
        }

        public int GunSayisi => (int)(PlanlananTeslimTarihi - CikisTarihi).TotalDays;

        public int GecikmeGunSayisi
        {
            get
            {
                if (GercekTeslimTarihi == null) return 0;
                int fark = (int)(GercekTeslimTarihi.Value - PlanlananTeslimTarihi).TotalDays;
                return fark > 0 ? fark : 0;
            }
        }

        public Rezervasyon()
        {
            toplamRezervasyonSayisi++;
            CikisTarihi = DateTime.Now;
        }

        public Rezervasyon(int rezervasyonId, Musteri musteri, Arac arac,
                           DateTime cikisTarihi, DateTime planlananTeslimTarihi,
                           SegmentFiyati segmentFiyati,
                           bool ekSigortaVarMi = false) : this()
        {
            this.RezervasyonId = rezervasyonId;
            this.Musteri = musteri;
            this.Arac = arac;
            this.CikisTarihi = cikisTarihi;
            this.PlanlananTeslimTarihi = planlananTeslimTarihi; 
            this.SegmentFiyati = segmentFiyati;
            this.EkSigortaVarMi = ekSigortaVarMi;

            if (cikisTarihi.Date <= DateTime.Today && planlananTeslimTarihi.Date >= DateTime.Today)
            {
                this.Durum = "Basladi";
            }
            else
            {
                this.Durum = "Planlandı";
            }
        }

        public double ToplamTutarHesapla()
        {
            if (SegmentFiyati == null) throw new InvalidOperationException("Segment fiyatı atanmamış.");

            double hamToplam = SegmentFiyati.HamToplamHesapla(Arac.Model.SanzimanTipi, GunSayisi);

            
            double maxIndirim = 0;
            foreach (var indirim in UygulanabilirIndirimler)
            {
                if (indirim.UygulanabilirMi(Musteri) && indirim.IndirimOrani > maxIndirim)
                    maxIndirim = indirim.IndirimOrani;
            }

            double netTutar = Math.Round(hamToplam * (1 - maxIndirim), 2);

            if (EkSigortaVarMi)
                netTutar += GunSayisi * 150;

            return netTutar;
        }

        public double GecikmeUcretiHesapla()
        {
            if (GecikmeGunSayisi == 0) return 0;
            double gunlukUcret = SegmentFiyati.EfektifGunlukFiyatHesapla(Arac.Model.SanzimanTipi, GunSayisi);
            return Math.Round(GecikmeGunSayisi * gunlukUcret * 1.5, 2); 
        }

        public void IndirimEkle(ProtokolIndirimi indirim)
            => UygulanabilirIndirimler.Add(indirim);

    
        public void OzetYazdir() => OzetYazdir(false);

        public void OzetYazdir(bool detayli)
        {
            double hamToplam = SegmentFiyati?.HamToplamHesapla(Arac?.Model?.SanzimanTipi ?? "Manuel", GunSayisi) ?? 0;
            double maxIndirim = 0;
            ProtokolIndirimi? uygulananIndirim = null;

            foreach (var ind in UygulanabilirIndirimler)
            {
                if (ind.UygulanabilirMi(Musteri) && ind.IndirimOrani > maxIndirim)
                {
                    maxIndirim = ind.IndirimOrani;
                    uygulananIndirim = ind;
                }
            }

            Console.WriteLine("\n" + new string('═', 55));
            Console.WriteLine($"  REZERVASYON #{RezervasyonId} ÖZETİ");
            Console.WriteLine(new string('─', 55));
            Console.WriteLine($"  Müşteri   : {Musteri?.AdSoyad}");
            Console.WriteLine($"  Araç      : {Arac?.Model?.TamAdi} ({Arac?.Plaka})");
            Console.WriteLine($"  Segment   : {Arac?.Segment}");
            Console.WriteLine($"  Çıkış     : {CikisTarihi:dd.MM.yyyy}");
            Console.WriteLine($"  Teslim    : {PlanlananTeslimTarihi:dd.MM.yyyy}");
            Console.WriteLine($"  Süre      : {GunSayisi} gün ({SegmentFiyati?.TarifeAdi(GunSayisi)})");
            Console.WriteLine(new string('─', 55));

            if (detayli)
            {
                Console.WriteLine($"  Baz Fiyat : {SegmentFiyati?.BazGunlukFiyat:N0} TL/gün");
                Console.WriteLine($"  Efektif   : {SegmentFiyati?.EfektifGunlukFiyatHesapla(Arac?.Model?.SanzimanTipi ?? "Manuel", GunSayisi):N2} TL/gün");
                Console.WriteLine($"  Ham Toplam: {hamToplam:N2} TL");
                if (uygulananIndirim != null)
                {
                    Console.WriteLine($"  İndirim   : {uygulananIndirim.IndirimAciklamasi}");
                    Console.WriteLine($"  İndirim   : -{hamToplam * maxIndirim:N2} TL");
                }
                if (EkSigortaVarMi)
                    Console.WriteLine($"  Ek Sigorta: +{GunSayisi * 150:N2} TL");
            }

            string indirimYazisi = uygulananIndirim != null
                ? $"  İndirim   : {uygulananIndirim.IndirimAciklamasi}\n"
                : "";
            Console.Write(indirimYazisi);
            Console.WriteLine($"  NET TUTAR : {ToplamTutarHesapla():N2} TL");
            Console.WriteLine(new string('═', 55));
        }
    }
}
