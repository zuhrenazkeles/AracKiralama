namespace AracKiralama.Entities
{
    public class YabanciMusteri : Musteri
    {
        public string PasaportNo { get; set; }
        public bool UluslararasiEhliyetVarMi { get; set; }

        public YabanciMusteri()
        {
        }

        public YabanciMusteri(int musteriId, string ad, string soyad,
                              string telefon, string email,
                              string pasaportNo,
                              bool uluslararasiEhliyetVarMi,
                              string ehliyetSinifi = "B")
            : base(musteriId, ad, soyad, telefon, email, ehliyetSinifi)
        {
            this.PasaportNo = pasaportNo;
            this.UluslararasiEhliyetVarMi = uluslararasiEhliyetVarMi;
        }

        public override string KimlikBilgisi()
        {
            return $"Pasaport: {PasaportNo} | Uluslararası Ehliyet: {(UluslararasiEhliyetVarMi ? "Var" : "Yok")}";
        }
    }
}