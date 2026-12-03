namespace AracKiralama.Entities
{
    public class AracModeli
    {
        private string gerekenEhliyetSinifi;

        public string GerekenEhliyetSinifi
        {
            get => gerekenEhliyetSinifi;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Gereken ehliyet sınıfı boş olamaz.");

                string[] gecerliSiniflar = { "B", "C1" };

                if (Array.Exists(gecerliSiniflar, s => s == value))
                    gerekenEhliyetSinifi = value;
                else
                    throw new ArgumentException($"Geçersiz gereken ehliyet sınıfı: {value}");
            }
        }
        public int ModelId { get; set; }
        public string Marka { get; set; }
        public string ModelAdi { get; set; }
        public int ModelYili { get; set; }
        public string KasaTipi { get; set; }
        public int KoltukSayisi { get; set; }
        public string SanzimanTipi { get; set; }
        public string YakitTipi { get; set; }
        public double YakitTuketimi { get; set; }
        public string CekisTipi { get; set; }
        public string TamAdi => $"{Marka} {ModelAdi}"; 


      
        public AracModeli(int modelId, string marka, string modelAdi, int modelYili,
                          string kasaTipi, int koltukSayisi, string sanzimanTipi,
                          string yakitTipi, double yakitTuketimi, string cekisTipi,
                          string gerekenEhliyetSinifi)
        {
            this.ModelId = modelId;
            this.Marka = marka;
            this.ModelAdi = modelAdi;
            this.ModelYili = modelYili;
            this.KasaTipi = kasaTipi;
            this.KoltukSayisi = koltukSayisi;
            this.SanzimanTipi = sanzimanTipi;
            this.YakitTipi = yakitTipi;
            this.YakitTuketimi = yakitTuketimi;
            this.CekisTipi = cekisTipi;
            this.GerekenEhliyetSinifi = gerekenEhliyetSinifi;
        }
    }
}
