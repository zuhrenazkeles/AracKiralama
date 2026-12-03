namespace AracKiralama.Entities
{
    public class Arac
    {
        private string plaka;
        private int mevcutKm;
        private string durum; // Kiralanabilir / Kirada / Bakimda / Pasif
        private AracModeli model; 

        private static int toplamAracSayisi = 0;
        public static int ToplamAracSayisi => toplamAracSayisi;

       

public AracModeli Model
{
    get => model;
    set
    {
        if (value == null)
            throw new ArgumentException("Model boş olamaz.");
        model = value;
    }
}
        public int AracId { get; set; } 
        public string Plaka { get => plaka; set => plaka = value.ToUpper(); }
        public string Renk { get; set; } 
        public int MevcutKm { get => mevcutKm; set => mevcutKm = Math.Abs(value); } 
        public string Segment { get; set; } 
        public bool KisLastigiTakiliMi { get; set; } 
        public string Durum
        {
            get => durum;
            set
            {
                string[] gecerliDurumlar = { "Kiralanabilir", "Kirada", "Bakimda", "Pasif" };
                if (Array.Exists(gecerliDurumlar, d => d == value))
                    durum = value;
                else
                    throw new ArgumentException($"Geçersiz araç durumu: {value}");
            }
        }
        public bool Musait => Durum == "Kiralanabilir";

        public Arac()
        {
            toplamAracSayisi++;
            Durum = "Kiralanabilir";
        }

        public Arac(int aracId, string plaka, string renk, int mevcutKm,
                    string durum, string segment, AracModeli model,
                    bool kisLastigiTakiliMi = false) : this()
        {
            this.AracId = aracId;
            this.Plaka = plaka;
            this.Renk = renk;
            this.MevcutKm = mevcutKm;
            this.Durum = durum;
            this.Segment = segment;
            this.Model = model;
            this.KisLastigiTakiliMi = kisLastigiTakiliMi;
        }

        public string AracBilgileri()
        {
            string kisLastigi = KisLastigiTakiliMi ? "Takılı" : "Takılı değil";

            return $"[{AracId}] {Model.TamAdi} | Plaka: {plaka} | Renk: {Renk} | Segment: {Segment} | Durum: {Durum} | KM: {MevcutKm:N0} | Kış Lastiği: {kisLastigi}";
        }
    }
}
