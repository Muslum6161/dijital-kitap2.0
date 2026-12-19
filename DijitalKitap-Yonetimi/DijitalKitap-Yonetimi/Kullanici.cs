namespace DijitalKitap_Yonetimi
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string KullaniciAdi { get; set; }
        public string Rol { get; set; } // "Admin" veya "Okuyucu"
    }

    // Program açık olduğu sürece giriş yapan kullanıcıyı hafızada tutar
    public static class AktifOturum
    {
        public static Kullanici MevcutKullanici { get; set; }

        public static bool AdminMi()
        {
            return MevcutKullanici != null && MevcutKullanici.Rol == "Admin";
        }
    }
}