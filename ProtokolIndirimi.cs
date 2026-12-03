namespace AracKiralama.Entities
{
  
    public class ProtokolIndirimi
    {

        public string KurumAdi { get; set; } 
        public string Unvan { get; set; }
        public string OzelAd { get; set; }
        public double IndirimOrani { get; set; }
        public string Aciklama { get; set; }

        public ProtokolIndirimi()
        {
            
        }

        public ProtokolIndirimi(string kurumAdi, string unvan, string ozelAd,
                                double indirimOrani, string aciklama)
        {
            this.KurumAdi = kurumAdi;
            this.Unvan = unvan;
            this.OzelAd = ozelAd;
            this.IndirimOrani = indirimOrani;
            this.Aciklama = aciklama;
        }

        public bool UygulanabilirMi(Musteri musteri)
        {
            bool kurumEslesti = KurumAdi == musteri.KurumAdi;
            bool unvanEslesti = Unvan == musteri.Unvan;
            bool adEslesti = OzelAd == null || OzelAd == musteri.Ad;
            return kurumEslesti && unvanEslesti && adEslesti;
        }

        public string IndirimAciklamasi => $"%{(int)(IndirimOrani * 100)} Protokol İndirimi — {Aciklama}";
    }
}
