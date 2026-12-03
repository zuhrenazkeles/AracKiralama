using System.IO;

namespace AracKiralama.Entities
{
    public class Musteri
    {
        private string ehliyetSinifi;

        private static int toplamMusteriSayisi = 0;
        public static int ToplamMusteriSayisi => toplamMusteriSayisi;

        public int MusteriId { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }

        public string KurumAdi { get; set; }
        public string Unvan { get; set; }


        public DateTime EhliyetAlmaTarihi { get; set; }
        public DateTime EhliyetGecerlilikTarihi { get; set; }

        public bool EhliyetGecerliMi => EhliyetGecerlilikTarihi >= DateTime.Today;

        public int EhliyetYasi
        {
            get
            {
                int yil = DateTime.Today.Year - EhliyetAlmaTarihi.Year;

                if (EhliyetAlmaTarihi.Date > DateTime.Today.AddYears(-yil))
                    yil--;

                return yil;
            }
        }

        public string EhliyetSinifi
        {
            get => ehliyetSinifi;
            set
            {
                string[] gecerliSiniflar = { "B", "C1" };

                if (Array.Exists(gecerliSiniflar, s => s == value))
                    ehliyetSinifi = value;
                else
                    throw new ArgumentException($"Geçersiz ehliyet sınıfı: {value}");
            }
        }

        public string AdSoyad => $"{Ad} {Soyad}";

        public Musteri()
        {
            toplamMusteriSayisi++;
        }

        public Musteri(int musteriId, string ad, string soyad,
                       string telefon, string email,
                       string ehliyetSinifi = "B") : this()
        {
            this.MusteriId = musteriId;
            this.Ad = ad;
            this.Soyad = soyad;
            this.Telefon = telefon;
            this.Email = email;
            this.EhliyetSinifi = ehliyetSinifi;

            this.EhliyetAlmaTarihi = DateTime.Today.AddYears(-5);
            this.EhliyetGecerlilikTarihi = this.EhliyetAlmaTarihi.AddYears(10);
        }

        protected void Log(string mesaj)
        {
            try
            {
                string logDosyasi = AppContext.BaseDirectory + "musteri_log.txt";
                FileStream fs = new FileStream(logDosyasi, FileMode.Append);
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine(mesaj);
                fs.Flush();
                sw.Close();
                fs.Close();
            }
            catch
            {
           
            }
        }

        public virtual string KimlikBilgisi()
        {
            return "Kimlik bilgisi yok";
        }

        public virtual string MusteriBilgileri()
        {
            string protokol = !string.IsNullOrWhiteSpace(KurumAdi)? $" | Kurum: {KurumAdi}" + (!string.IsNullOrWhiteSpace(Unvan)
            ? $" ({Unvan})" : "") : "";
            return $"[{MusteriId}] {AdSoyad} | {KimlikBilgisi()} | Ehliyet Sınıfı: {EhliyetSinifi} | Tel: {Telefon}{protokol}";
        }
    }
}