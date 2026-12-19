using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace DijitalKitap_Yonetimi
{
    public static class Veritabani
    {
        // Veritabanı dosyası doğrudan projenin çalıştığı klasörde oluşur (exe yanında)
        private static readonly string dbYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "kitaplar.db");
        public static readonly string BaglantiCumlesi = $"Data Source={dbYolu}";

        public static void VeritabaniHazirla()
        {
            using (var baglanti = new SqliteConnection(BaglantiCumlesi))
            {
                baglanti.Open();

                string tabloSorgulari = @"
                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        AdSoyad TEXT NOT NULL,
                        KullaniciAdi TEXT NOT NULL UNIQUE,
                        Sifre TEXT NOT NULL,
                        Rol TEXT NOT NULL -- 'Admin' veya 'Okuyucu'
                    );

                    CREATE TABLE IF NOT EXISTS Kitaplar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KitapAdi TEXT NOT NULL,
                        YazarAdi TEXT NOT NULL,
                        Kategori TEXT,
                        ToplamSayfa INTEGER NOT NULL,
                        Yayinevi TEXT,
                        KapakResmiYolu TEXT
                    );

                    CREATE TABLE IF NOT EXISTS KullaniciKitap (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciId INTEGER NOT NULL,
                        KitapId INTEGER NOT NULL,
                        KaldigiSayfa INTEGER DEFAULT 0,
                        Durum TEXT DEFAULT 'Okunacak', -- 'Okunacak', 'Okunuyor', 'Tamamlandı'
                        Notlar TEXT,
                        FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id),
                        FOREIGN KEY (KitapId) REFERENCES Kitaplar(Id)
                    );

                    -- Test için varsayılan Admin ve Okuyucu hesabı (yoksa ekler)
                    INSERT OR IGNORE INTO Kullanicilar (Id, AdSoyad, KullaniciAdi, Sifre, Rol)
                    VALUES 
                    (1, 'Müslüm Sezgin', 'admin', '1234', 'Admin'),
                    (2, 'Test Okuyucu', 'okuyucu', '1234', 'Okuyucu');
                ";

                using (var komut = new SqliteCommand(tabloSorgulari, baglanti))
                {
                    komut.ExecuteNonQuery();
                }
            }
        }
    }
}