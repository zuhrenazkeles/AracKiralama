namespace AracKiralama.Entities
{
    
    public class SegmentFiyati
    {

        public string Segment { get; set; }
        public double BazGunlukFiyat { get; set; }
        public double HaftalikCarpan { get; set; }
        public double AylikCarpan { get; set; }
        public double OtomatikCarpan { get; set; }

        public SegmentFiyati()
        {
            
        }

        public SegmentFiyati(string segment, double bazGunlukFiyat,
                             double haftalikCarpan, double aylikCarpan, double otomatikCarpan)
        {
            this.Segment = segment;
            this.BazGunlukFiyat = bazGunlukFiyat;
            this.HaftalikCarpan = haftalikCarpan;
            this.AylikCarpan = aylikCarpan;
            this.OtomatikCarpan = otomatikCarpan;
        }

        
        public string TarifeAdi(int gunSayisi)
        {
            if (gunSayisi >= 28) return "Aylık";
            if (gunSayisi >= 7)  return "Haftalık";
            return "Günlük";
        }

        private double SanzimanMultiplier(string sanzimanTipi)
            => sanzimanTipi == "Otomatik" ? OtomatikCarpan : 1.0;

   
        public double EfektifGunlukFiyatHesapla(string sanzimanTipi, int gunSayisi)
        {
            double tarifeCarpani;
            if (gunSayisi >= 28)     tarifeCarpani = AylikCarpan;
            else if (gunSayisi >= 7) tarifeCarpani = HaftalikCarpan;
            else                     tarifeCarpani = 1.0;

            return BazGunlukFiyat * tarifeCarpani * SanzimanMultiplier(sanzimanTipi);
        }

   
        public double HamToplamHesapla(string sanzimanTipi, int gunSayisi)
            => Math.Round(EfektifGunlukFiyatHesapla(sanzimanTipi, gunSayisi) * gunSayisi, 2);
    }
}
