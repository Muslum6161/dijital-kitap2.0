using Microsoft.Data.Sqlite;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DijitalKitap_Yonetimi
{
    public partial class frm_AnaSayfa : Form
    {
        // Çıkış butonuyla mı kapatıldı, yoksa pencerenin X'i ile mi? (X ile kapanırsa program tamamen kapanır)
        private bool cikisYapildi = false;

        public frm_AnaSayfa()
        {
            InitializeComponent();

            // Tasarımda tıklama olayı bağlanmamış butonları burada bağlıyoruz
            btn_Kutuphane.Click += btn_Kutuphane_Click;
            btn_KitapEkle.Click += btn_KitapEkle_Click;
            this.FormClosed += frm_AnaSayfa_FormClosed;
            this.Activated += (s, e) => IstatistikleriYukle(); // Diğer formlardan dönünce sayaçlar tazelensin
        }

        private void frm_AnaSayfa_Load(object sender, EventArgs e)
        {
            // Oturum yoksa (güvenlik için) giriş ekranına dön
            if (AktifOturum.MevcutKullanici == null)
            {
                MessageBox.Show("Oturum bulunamadı. Lütfen tekrar giriş yapın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CikisYap();
                return;
            }

            // 1) Hoş geldin & rol bilgisi
            lbl_Karsilama.Text = $"Hoş geldiniz, {AktifOturum.MevcutKullanici.AdSoyad}";
            lbl_RolBilgi.Text = $"Rol: {AktifOturum.MevcutKullanici.Rol}";

            // 2) Dinamik yetkilendirme: Admin değilse "Kitap Ekle / Yönet" butonu gizlenir
            btn_KitapEkle.Visible = AktifOturum.AdminMi();

            // 3) Canlı istatistik sayaçları
            IstatistikleriYukle();
        }

        private void IstatistikleriYukle()
        {
            if (AktifOturum.MevcutKullanici == null) return;

            try
            {
                using (var baglanti = new SqliteConnection(Veritabani.BaglantiCumlesi))
                {
                    baglanti.Open();
                    int uid = AktifOturum.MevcutKullanici.Id;

                    int toplamKitap = SayiGetir(baglanti, "SELECT COUNT(*) FROM Kitaplar", uid);
                    int okunanKitap = SayiGetir(baglanti,
                        "SELECT COUNT(*) FROM KullaniciKitap WHERE KullaniciId = @uid AND Durum = 'Okunuyor'", uid);
                    int tamamlananKitap = SayiGetir(baglanti,
                        "SELECT COUNT(*) FROM KullaniciKitap WHERE KullaniciId = @uid AND Durum = 'Tamamlandı'", uid);

                    lbl_ToplamKitap.Text = $"Kütüphanedeki Toplam Kitap: {toplamKitap}";
                    lbl_OkunanKitap.Text = $"Okuduğum (Tamamlanan) Kitaplar: {tamamlananKitap}";
                    lbl_DevamEdenKitap.Text = $"Devam Eden Okumalar: {okunanKitap}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İstatistikler yüklenirken hata oluştu: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static int SayiGetir(SqliteConnection baglanti, string sorgu, int uid)
        {
            using (var komut = new SqliteCommand(sorgu, baglanti))
            {
                komut.Parameters.AddWithValue("@uid", uid);
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        // 4) Menü geçişleri
        private void btn_Kutuphane_Click(object sender, EventArgs e)
        {
            frm_Kutuphane kutuphane = new frm_Kutuphane();
            kutuphane.Show();
        }

        private void btn_KitapEkle_Click(object sender, EventArgs e)
        {
            if (!AktifOturum.AdminMi())
            {
                MessageBox.Show("Bu işlem için yetkiniz yok.", "Yetkisiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frm_KitapEkleDuzenle kitapEkle = new frm_KitapEkleDuzenle();
            kitapEkle.Show();
        }

        private void btn_OkumaTakip_Click(object sender, EventArgs e)
        {
            // Okuma durumları (Okunuyor / Tamamlandı, kaldığı sayfa) kütüphane listesinde görünür
            frm_Kutuphane kutuphane = new frm_Kutuphane();
            kutuphane.Show();
        }

        private void btn_CikisYap_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Çıkış yapmak istediğinize emin misiniz?", "Çıkış",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
                CikisYap();
        }

        private void CikisYap()
        {
            AktifOturum.MevcutKullanici = null;
            cikisYapildi = true;

            // Ana sayfadan açılmış diğer pencereleri kapat
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                Form f = Application.OpenForms[i];
                if (f != this && !(f is frm_Giris)) f.Close();
            }

            // Gizlenmiş giriş ekranını tekrar göster (yoksa yenisini aç)
            Form giris = null;
            foreach (Form f in Application.OpenForms)
                if (f is frm_Giris) { giris = f; break; }
            if (giris == null) giris = new frm_Giris();
            giris.Show();

            this.Close();
        }

        private void frm_AnaSayfa_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Pencere X ile kapatıldıysa gizli giriş formu yüzünden program arkada açık kalmasın
            if (!cikisYapildi)
                Application.Exit();
        }
    }
}
