namespace AracKiralama.Entities
{
    public class YerliMusteri : Musteri
    {
        private string tcNo;

        public string TcNo
        {
            get => tcNo;
            set
            {
                if (!string.IsNullOrWhiteSpace(value) &&
                    (value.Length != 11 || !value.All(char.IsDigit)))
                {
                    Log($"{DateTime.Now} | UYARI: Geçersiz TC No girildi: '{value}' | Müşteri: {Ad} {Soyad}");
                    throw new ArgumentException("TC No 11 haneli ve sadece rakamlardan oluşmalıdır.");
                }

                tcNo = value;
            }
        }

        public YerliMusteri()
        {
        }

        public YerliMusteri(int musteriId, string ad, string soyad, string tcNo, string telefon, string email,
                            string ehliyetSinifi = "B") : base(musteriId, ad, soyad, telefon, email, ehliyetSinifi)
        {
            this.TcNo = tcNo;
        }

        public override string KimlikBilgisi()
        {
            return $"TC: {TcNo}";
        }
    }
}