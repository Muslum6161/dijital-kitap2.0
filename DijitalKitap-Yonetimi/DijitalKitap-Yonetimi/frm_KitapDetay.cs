using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace DijitalKitap_Yonetimi
{
    public partial class frm_KitapDetay : Form
    {
        private int _kitapId;
        private string _kitapAdi = "";
        private string _yazar = "";
        private int _toplamSayfa = 1;

        public frm_KitapDetay() : this(1)
        {
        }

        public frm_KitapDetay(int kitapId)
        {
            InitializeComponent();
            _kitapId = kitapId;

            // Tasarımda henüz olayı tanımlanmamış butonları bağlıyoruz
            btn_IlerlemeKaydet.Click += btn_IlerlemeKaydet_Click;
            btn_NotKaydet.Click += btn_NotKaydet_Click;
            btn_PdfAktar.Click += btn_PdfAktar_Click;
        }

        private void frm_KitapDetay_Load(object sender, EventArgs e)
        {
            KitapBilgileriniYukle();
        }

        private void KitapBilgileriniYukle()
        {
            int kullaniciId = AktifOturum.MevcutKullanici != null ? AktifOturum.MevcutKullanici.Id : 1;

            try
            {
                using (var baglanti = new SqliteConnection(Veritabani.BaglantiCumlesi))
                {
                    baglanti.Open();

                    // Kitap bilgilerini veritabanından çek
                    string kitapSorgu = "SELECT KitapAdi, YazarAdi, ToplamSayfa, KapakResmiYolu FROM Kitaplar WHERE Id = @id";
                    using (var komut = new SqliteCommand(kitapSorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@id", _kitapId);
                        using (var okuyucu = komut.ExecuteReader())
                        {
                            if (okuyucu.Read())
                            {
                                _kitapAdi = okuyucu.GetString(0);
                                _yazar = okuyucu.GetString(1);
                                _toplamSayfa = okuyucu.GetInt32(2);
                                string kapakYolu = okuyucu.IsDBNull(3) ? "" : okuyucu.GetString(3);

                                lbl_KitapAdi.Text = $"Kitap Adı: {_kitapAdi}";
                                lbl_Yazar.Text = $"Yazar: {_yazar}";
                                lbl_ToplamSayfa.Text = $"Toplam Sayfa Sayısı: {_toplamSayfa}";

                                num_KaldigiSayfa.Minimum = 0;
                                num_KaldigiSayfa.Maximum = _toplamSayfa > 0 ? _toplamSayfa : 10000;

                                if (!string.IsNullOrEmpty(kapakYolu) && File.Exists(kapakYolu))
                                {
                                    pb_KitapKapak.Image = Image.FromFile(kapakYolu);
                                    pb_KitapKapak.SizeMode = PictureBoxSizeMode.Zoom;
                                }
                            }
                        }
                    }

                    // Kullanıcının bu kitaptaki ilerleme ve notlarını çek
                    string detaySorgu = "SELECT KaldigiSayfa, Notlar FROM KullaniciKitap WHERE KullaniciId = @uid AND KitapId = @kid";
                    using (var komut = new SqliteCommand(detaySorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@uid", kullaniciId);
                        komut.Parameters.AddWithValue("@kid", _kitapId);

                        using (var okuyucu = komut.ExecuteReader())
                        {
                            if (okuyucu.Read())
                            {
                                int kaldigiSayfa = okuyucu.GetInt32(0);
                                string notlar = okuyucu.IsDBNull(1) ? "" : okuyucu.GetString(1);

                                num_KaldigiSayfa.Value = Math.Min(kaldigiSayfa, num_KaldigiSayfa.Maximum);
                                rtxt_Notlar.Text = notlar;
                                IlerlemeCubugunuGuncelle(kaldigiSayfa);
                            }
                            else
                            {
                                // Kullanıcı-kitap kaydı henüz yoksa oluştur
                                string ekleSorgu = "INSERT INTO KullaniciKitap (KullaniciId, KitapId, KaldigiSayfa, Durum, Notlar) VALUES (@uid, @kid, 0, 'Okunuyor', '')";
                                using (var ekleKomut = new SqliteCommand(ekleSorgu, baglanti))
                                {
                                    ekleKomut.Parameters.AddWithValue("@uid", kullaniciId);
                                    ekleKomut.Parameters.AddWithValue("@kid", _kitapId);
                                    ekleKomut.ExecuteNonQuery();
                                }
                                IlerlemeCubugunuGuncelle(0);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap detayları yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void IlerlemeCubugunuGuncelle(int kaldigiSayfa)
        {
            if (_toplamSayfa <= 0) _toplamSayfa = 1;
            int yuzde = (int)Math.Round((double)kaldigiSayfa / _toplamSayfa * 100);
            if (yuzde > 100) yuzde = 100;
            if (yuzde < 0) yuzde = 0;

            prg_OkumaIlerleme.Value = yuzde;
            lbl_OkumaYuzdesi.Text = $"%{yuzde} Tamamlandı";
        }

        private void btn_IlerlemeKaydet_Click(object sender, EventArgs e)
        {
            int kullaniciId = AktifOturum.MevcutKullanici != null ? AktifOturum.MevcutKullanici.Id : 1;
            int yeniSayfa = (int)num_KaldigiSayfa.Value;
            string yeniDurum = yeniSayfa >= _toplamSayfa ? "Tamamlandı" : "Okunuyor";

            try
            {
                using (var baglanti = new SqliteConnection(Veritabani.BaglantiCumlesi))
                {
                    baglanti.Open();
                    string sorgu = "UPDATE KullaniciKitap SET KaldigiSayfa = @sayfa, Durum = @durum WHERE KullaniciId = @uid AND KitapId = @kid";
                    using (var komut = new SqliteCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@sayfa", yeniSayfa);
                        komut.Parameters.AddWithValue("@durum", yeniDurum);
                        komut.Parameters.AddWithValue("@uid", kullaniciId);
                        komut.Parameters.AddWithValue("@kid", _kitapId);
                        komut.ExecuteNonQuery();
                    }
                }

                IlerlemeCubugunuGuncelle(yeniSayfa);
                MessageBox.Show("Okuma ilerlemeniz güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlerleme kaydedilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_NotKaydet_Click(object sender, EventArgs e)
        {
            int kullaniciId = AktifOturum.MevcutKullanici != null ? AktifOturum.MevcutKullanici.Id : 1;

            try
            {
                using (var baglanti = new SqliteConnection(Veritabani.BaglantiCumlesi))
                {
                    baglanti.Open();
                    string sorgu = "UPDATE KullaniciKitap SET Notlar = @notlar WHERE KullaniciId = @uid AND KitapId = @kid";
                    using (var komut = new SqliteCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@notlar", rtxt_Notlar.Text);
                        komut.Parameters.AddWithValue("@uid", kullaniciId);
                        komut.Parameters.AddWithValue("@kid", _kitapId);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Notlarınız veritabanına kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Not kaydedilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_KitabiOku_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Okumak İstediğiniz Kitap PDF Dosyasını Seçin";
                ofd.Filter = "PDF Dosyaları (*.pdf)|*.pdf";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Process.Start(new ProcessStartInfo(ofd.FileName) { UseShellExecute = true });
                }
            }
        }

        private void btn_PdfAktar_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Düzenlenebilir PDF Olarak Kaydet";
                sfd.Filter = "PDF Dosyası (*.pdf)|*.pdf";
                sfd.FileName = $"{(string.IsNullOrEmpty(_kitapAdi) ? "Kitap" : _kitapAdi)}_Duzenlenebilir_Notlar.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        PdfYardimcisi.DuzenlenebilirKitapKartiOlustur(
                            sfd.FileName,
                            string.IsNullOrEmpty(_kitapAdi) ? "Örnek Kitap" : _kitapAdi,
                            string.IsNullOrEmpty(_yazar) ? "Bilinmeyen Yazar" : _yazar,
                            _toplamSayfa,
                            (int)num_KaldigiSayfa.Value,
                            rtxt_Notlar.Text
                        );

                        DialogResult acilsinMi = MessageBox.Show(
                            "Düzenlenebilir PDF (AcroForm) başarıyla oluşturuldu!\nŞimdi açıp düzenlemeyi test etmek ister misiniz?",
                            "PDF Hazır",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information);

                        if (acilsinMi == DialogResult.Yes)
                        {
                            Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("PDF oluşturulurken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }
    }
}