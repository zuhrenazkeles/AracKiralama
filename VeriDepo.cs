using AracKiralama.Entities;

namespace AracKiralama.Data
{

    public static class VeriDepo
    {
        //Segment_Fiyatlari 
        public static List<SegmentFiyati> SegmentFiyatlari { get; } = new()
        {
            new SegmentFiyati("Ekonomi",  500.00,  0.85, 0.70, 1.10),
            new SegmentFiyati("Orta",     800.00,  0.85, 0.70, 1.10),
            new SegmentFiyati("Ust",     1200.00,  0.85, 0.70, 1.12),
            new SegmentFiyati("Luks",    2500.00,  0.82, 0.68, 1.00),
            new SegmentFiyati("SUV",     1500.00,  0.83, 0.69, 1.08),
            new SegmentFiyati("Minivan", 1100.00,  0.84, 0.70, 1.10),
            new SegmentFiyati("Ticari",   700.00,  0.86, 0.72, 1.05),
        };


        public static List<ProtokolIndirimi> ProtokolIndirimleri { get; } = new()
        {
            new ProtokolIndirimi("Gazi Üniversitesi", "Hoca", null, 0.10, "Gazi Üniversitesi Protokol İndirimi"),
            new ProtokolIndirimi("Gazi Üniversitesi", "Hoca", "Cihan", 0.50, "Cihan Hoca VIP İndirim"),
        };


        public static List<Arac> Araclar { get; } = new();
        public static List<Musteri> Musteriler { get; } = new();
        public static List<Rezervasyon> Rezervasyonlar { get; } = new();

        private static int sonAracId = 0;
        private static int sonMusteriId = 0;
        private static int sonRezervasyonId = 0;

        public static int YeniAracId() => ++sonAracId;
        public static int YeniMusteriId() => ++sonMusteriId;
        public static int YeniRezervasyonId() => ++sonRezervasyonId;

        public static SegmentFiyati? SegmentFiyatiBul(string segment)
            => SegmentFiyatlari.Find(sf => sf.Segment == segment);

        public static List<ProtokolIndirimi> MusteriIcinIndirimler(Musteri musteri)
        {
            var sonuc = new List<ProtokolIndirimi>();
            foreach (var indirim in ProtokolIndirimleri)
                if (indirim.UygulanabilirMi(musteri))
                    sonuc.Add(indirim);
            return sonuc;
        }

        public static void SeedAraclar()
        {
            if (Araclar.Count > 0) return;
            // Ekonomi
            var clio = new AracModeli(1, "Renault", "Clio", 2021, "Hatchback", 5, "Manuel", "Benzin", 5.5, "OnCekis", "B");
            var egea = new AracModeli(2, "Fiat", "Egea", 2022, "Sedan", 5, "Manuel", "Benzin", 5.8, "OnCekis", "B");
            var corsa = new AracModeli(3, "Opel", "Corsa", 2020, "Hatchback", 5, "Otomatik", "Benzin", 5.2, "OnCekis", "B");

            Araclar.Add(new Arac(YeniAracId(), "06 ABC 001", "Beyaz", 45200, "Kiralanabilir", "Ekonomi", clio, true));
            Araclar.Add(new Arac(YeniAracId(), "06 ABD 003", "Siyah", 38900, "Kiralanabilir", "Ekonomi", egea, true));
            Araclar.Add(new Arac(YeniAracId(), "06 ABE 005", "Mavi", 29000, "Kiralanabilir", "Ekonomi", corsa, false));

            // Orta
            var corolla = new AracModeli(5, "Toyota", "Corolla", 2022, "Sedan", 5, "Otomatik", "Hibrit", 3.8, "OnCekis", "B");
            var golf = new AracModeli(6, "Volkswagen", "Golf", 2021, "Hatchback", 5, "Otomatik", "Dizel", 4.5, "OnCekis", "B");

            Araclar.Add(new Arac(YeniAracId(), "06 JKL 021", "Gri", 38400, "Kiralanabilir", "Orta", corolla, true));
            Araclar.Add(new Arac(YeniAracId(), "06 JKM 023", "Siyah", 43700, "Kiralanabilir", "Orta", golf, false));

            // Üst
            var bmw3 = new AracModeli(10, "BMW", "3 Serisi", 2022, "Sedan", 5, "Otomatik", "Benzin", 7.2, "ArkaCekis", "B");
            var a4 = new AracModeli(11, "Audi", "A4", 2022, "Sedan", 5, "Otomatik", "Benzin", 6.8, "DortCekis", "B");

            Araclar.Add(new Arac(YeniAracId(), "34 UVW 041", "Siyah", 32600, "Kiralanabilir", "Ust", bmw3, true));
            Araclar.Add(new Arac(YeniAracId(), "34 UVW 042", "Gri", 48100, "Kiralanabilir", "Ust", a4, false));

            // Lüks
            var bmw5 = new AracModeli(15, "BMW", "5 Serisi", 2023, "Sedan", 5, "Otomatik", "Benzin", 8.5, "ArkaCekis", "B");
            var eSeri = new AracModeli(16, "Mercedes", "E Serisi", 2023, "Sedan", 5, "Otomatik", "Dizel", 6.2, "ArkaCekis", "B");

            Araclar.Add(new Arac(YeniAracId(), "34 ABC 056", "Siyah", 28400, "Kiralanabilir", "Luks", bmw5, true));
            Araclar.Add(new Arac(YeniAracId(), "34 ABC 057", "Lacivert", 41700, "Kiralanabilir", "Luks", eSeri, false));

            // SUV
            var rav4 = new AracModeli(19, "Toyota", "RAV4", 2022, "SUV", 5, "Otomatik", "Hibrit", 4.8, "DortCekis", "B");
            var tucson = new AracModeli(20, "Hyundai", "Tucson", 2021, "SUV", 5, "Otomatik", "Dizel", 5.2, "DortCekis", "B");

            Araclar.Add(new Arac(YeniAracId(), "34 EFG 068", "Beyaz", 45300, "Kiralanabilir", "SUV", rav4, true));
            Araclar.Add(new Arac(YeniAracId(), "34 EFG 069", "Gri", 62100, "Kiralanabilir", "SUV", tucson, false));

            // Minivan
            var scenic = new AracModeli(24, "Renault", "Scenic", 2021, "Minivan", 7, "Manuel", "Dizel", 5.8, "OnCekis", "B");
            Araclar.Add(new Arac(YeniAracId(), "34 JKL 086", "Beyaz", 52400, "Kiralanabilir", "Minivan", scenic, true));

            // Ticari
            var transit = new AracModeli(28, "Ford", "Transit", 2022, "Panelvan", 3, "Manuel", "Dizel", 9.5, "ArkaCekis", "C1");
            Araclar.Add(new Arac(YeniAracId(), "34 NOP 096", "Beyaz", 89300, "Kiralanabilir", "Ticari", transit, true));
        }

        public static void SeedMusteriler()
        {
            if (Musteriler.Count > 0) return;

            Musteriler.Add(new YerliMusteri(YeniMusteriId(), "Ali", "Yılmaz", "12345678901", "05301234567", "ali@mail.com", "B"));

            Musteriler.Add(new YerliMusteri(YeniMusteriId(), "Ayşe", "Kaya", "23456789012", "05312345678", "ayse@mail.com", "B"));

            Musteriler.Add(new YerliMusteri(YeniMusteriId(), "Mehmet", "Demir", "34567890123", "05323456789", "mehmet@mail.com", "B"));

            
            var gazi = new YerliMusteri(YeniMusteriId(), "Mahmut", "Kasap", "45678901234", "05334567890", "ahmet@gazi.edu.tr", "B");

            gazi.KurumAdi = "Gazi Üniversitesi";
            gazi.Unvan = "Hoca";
            Musteriler.Add(gazi);

           
            var cihan = new YerliMusteri(YeniMusteriId(), "Cihan", "Yetişken", "56789012345", "05345678901", "cihan@gazi.edu.tr", "B");

            cihan.KurumAdi = "Gazi Üniversitesi";
            cihan.Unvan = "Hoca";
            Musteriler.Add(cihan);

        
            Musteriler.Add(new YabanciMusteri(YeniMusteriId(), "John", "Steinbeck", "05301112233", "john@mail.com", "AB1234567", true, "B"));
        }
    }
}
