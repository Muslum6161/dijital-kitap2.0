using Microsoft.Data.Sqlite;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DijitalKitap_Yonetimi
{
    public partial class frm_Giris : Form
    {
        public frm_Giris()
        {
            InitializeComponent();
        }

        private void frm_Giris_Load(object sender, EventArgs e)
        {
            lbl_Mesaj.Text = "";
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btn_GirisYap_Click(object sender, EventArgs e)
        {
            string kAdi = txt_KullaniciAdi.Text.Trim();
            string sifre = txt_Sifre.Text.Trim();

            if (string.IsNullOrEmpty(kAdi) || string.IsNullOrEmpty(sifre))
            {
                lbl_Mesaj.ForeColor = Color.DarkOrange;
                lbl_Mesaj.Text = "Lütfen kullanıcı adı ve şifre alanlarını doldurun.";
                return;
            }

            try
            {
                using (var baglanti = new SqliteConnection(Veritabani.BaglantiCumlesi))
                {
                    baglanti.Open();
                    string sorgu = "SELECT Id, AdSoyad, KullaniciAdi, Rol FROM Kullanicilar WHERE KullaniciAdi = @kadi AND Sifre = @sifre";

                    using (var komut = new SqliteCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@kadi", kAdi);
                        komut.Parameters.AddWithValue("@sifre", sifre);

                        using (var okuyucu = komut.ExecuteReader())
                        {
                            if (okuyucu.Read())
                            {
                                AktifOturum.MevcutKullanici = new Kullanici
                                {
                                    Id = okuyucu.GetInt32(0),
                                    AdSoyad = okuyucu.GetString(1),
                                    KullaniciAdi = okuyucu.GetString(2),
                                    Rol = okuyucu.GetString(3)
                                };

                                lbl_Mesaj.ForeColor = Color.Green;
                                lbl_Mesaj.Text = $"Hoş geldiniz, {AktifOturum.MevcutKullanici.AdSoyad}!";

                                frm_AnaSayfa anaSayfa = new frm_AnaSayfa();
                                anaSayfa.Show();
                                this.Hide();
                            }
                            else
                            {
                                lbl_Mesaj.ForeColor = Color.Red;
                                lbl_Mesaj.Text = "Kullanıcı adı veya şifre hatalı!";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Temizle_Click(object sender, EventArgs e)
        {
            txt_KullaniciAdi.Clear();
            txt_Sifre.Clear();
            lbl_Mesaj.Text = "";

            txt_KullaniciAdi.Focus();
        }
    }
}