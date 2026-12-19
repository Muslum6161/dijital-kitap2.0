using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.AcroForms;
using PdfSharp.Pdf.Annotations;
using System.Text;

namespace DijitalKitap_Yonetimi
{
    public static class PdfYardimcisi
    {
        public static void DuzenlenebilirKitapKartiOlustur(
            string dosyaYolu,
            string kitapAdi,
            string yazar,
            int toplamSayfa,
            int kaldigiSayfa,
            string alinanNotlar)
        {
            // Türkçe karakter desteği için encoding kaydı
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            PdfDocument belge = new PdfDocument();
            belge.Info.Title = $"{kitapAdi} - Kitap Bilgi ve Not Kartı";

            PdfPage sayfa = belge.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(sayfa);

            // AcroForm (Düzenlenebilir Form Altyapısı) aktif et
            if (belge.Internals.Catalog.Elements["/AcroForm"] == null)
            {
                belge.Internals.Catalog.Elements["/AcroForm"] = new PdfDictionary(belge);
            }
            var acroForm = belge.AcroForm;
            acroForm.Elements.SetBoolean("/NeedAppearances", true);

            // Yazı tipleri
            XFont baslikFont = new XFont("Arial", 18, XFontStyleEx.Bold);
            XFont altBaslikFont = new XFont("Arial", 12, XFontStyleEx.Bold);
            XFont normalFont = new XFont("Arial", 11, XFontStyleEx.Regular);

            // Üst Başlık
            gfx.DrawString("DİJİTAL KİTAP TAKİP VE NOT KARTI", baslikFont, XBrushes.DarkSlateBlue, new XPoint(40, 50));
            gfx.DrawLine(XPens.Gray, 40, 62, 550, 62);

            // Sabit Kitap Künyesi Bilgileri
            gfx.DrawString($"Kitap Adı: {kitapAdi}", altBaslikFont, XBrushes.Black, new XPoint(40, 95));
            gfx.DrawString($"Yazar: {yazar}", normalFont, XBrushes.Black, new XPoint(40, 120));
            gfx.DrawString($"Okuma Durumu: {kaldigiSayfa} / {toplamSayfa} Sayfa", normalFont, XBrushes.Black, new XPoint(40, 145));

            // 1. Düzenlenebilir Alan: Kişisel Değerlendirme / Puan Başlığı
            gfx.DrawString("Kişisel Değerlendirme & Puan (Düzenlenebilir Alan):", altBaslikFont, XBrushes.DarkRed, new XPoint(40, 190));
            gfx.DrawRectangle(XPens.Gray, 40, 200, 510, 35);
            EtkilesimliMetinKutusuEkle(belge, sayfa, "txt_Degerlendirme", "Buraya tıklayarak puanınızı veya kısa yorumunuzu yazabilirsiniz...", 42, 202, 506, 31, false);

            // 2. Düzenlenebilir Alan: Alınan Notlar (Çok Satırlı Interactive TextField)
            gfx.DrawString("Alınan Kitap Notları (PDF Üzerinden Tıklayıp Düzenleyebilirsiniz):", altBaslikFont, XBrushes.DarkRed, new XPoint(40, 265));
            gfx.DrawRectangle(XPens.Gray, 40, 275, 510, 480);
            EtkilesimliMetinKutusuEkle(belge, sayfa, "txt_KitapNotlari", alinanNotlar ?? "", 42, 277, 506, 476, true);

            belge.Save(dosyaYolu);
        }

        private static void EtkilesimliMetinKutusuEkle(
            PdfDocument belge,
            PdfPage sayfa,
            string alanAdi,
            string varsayilanDeger,
            double x,
            double y,
            double genislik,
            double yukseklik,
            bool cokSatirli)
        {
            // PDF koordinat sistemi sol alttan başlar, WinForms sol üstten başlar; dönüşüm yapıyoruz
            double pdfY = sayfa.Height.Point - y - yukseklik;
            PdfRectangle dikdortgen = new PdfRectangle(new XPoint(x, pdfY), new XPoint(x + genislik, pdfY + yukseklik));

            PdfDictionary alan = new PdfDictionary(belge);
            alan.Elements.SetName("/FT", "/Tx"); // Text Field (Metin Alanı)
            alan.Elements.SetString("/T", alanAdi);
            alan.Elements.SetString("/V", varsayilanDeger);
            alan.Elements.SetString("/DA", "/Helv 11 Tf 0 g");
            alan.Elements.SetName("/Subtype", "/Widget");
            alan.Elements.SetRectangle("/Rect", dikdortgen);
            alan.Elements.SetInteger("/F", 4); // Yazdırılabilir ve görünür

            if (cokSatirli)
            {
                alan.Elements.SetInteger("/Ff", 4096); // Multiline (Çok satırlı) bayrağı
            }

            belge.Internals.AddObject(alan);
            sayfa.Annotations.Elements.Add(alan.Reference);

            var acroForm = belge.AcroForm;
            PdfArray fields = acroForm.Elements.GetArray("/Fields");
            if (fields == null)
            {
                fields = new PdfArray(belge);
                acroForm.Elements["/Fields"] = fields;
            }
            fields.Elements.Add(alan.Reference);
        }
    }
}