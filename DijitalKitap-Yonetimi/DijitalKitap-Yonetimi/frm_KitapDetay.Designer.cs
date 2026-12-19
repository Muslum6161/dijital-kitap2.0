namespace DijitalKitap_Yonetimi
{
    partial class frm_KitapDetay
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            grp_KitapDetay = new GroupBox();
            pb_KitapKapak = new PictureBox();
            panel2 = new Panel();
            groupBox1 = new GroupBox();
            lbl_ToplamSayfa = new Label();
            lbl_Yazar = new Label();
            lbl_KitapAdi = new Label();
            panel3 = new Panel();
            groupBox2 = new GroupBox();
            btn_NotKaydet = new Button();
            rtxt_Notlar = new RichTextBox();
            prg_OkumaIlerleme = new ProgressBar();
            lbl_OkumaYuzdesi = new Label();
            btn_IlerlemeKaydet = new Button();
            btn_KitabiOku = new Button();
            panel4 = new Panel();
            groupBox3 = new GroupBox();
            num_KaldigiSayfa = new NumericUpDown();
            label1 = new Label();
            btn_PdfAktar = new Button();
            panel1.SuspendLayout();
            grp_KitapDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pb_KitapKapak).BeginInit();
            panel2.SuspendLayout();
            groupBox1.SuspendLayout();
            panel3.SuspendLayout();
            groupBox2.SuspendLayout();
            panel4.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)num_KaldigiSayfa).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLightLight;
            panel1.Controls.Add(grp_KitapDetay);
            panel1.Location = new Point(379, 89);
            panel1.Name = "panel1";
            panel1.Size = new Size(364, 473);
            panel1.TabIndex = 0;
            // 
            // grp_KitapDetay
            // 
            grp_KitapDetay.Controls.Add(pb_KitapKapak);
            grp_KitapDetay.Location = new Point(19, 13);
            grp_KitapDetay.Name = "grp_KitapDetay";
            grp_KitapDetay.Size = new Size(323, 428);
            grp_KitapDetay.TabIndex = 0;
            grp_KitapDetay.TabStop = false;
            grp_KitapDetay.Text = "Seçili Kitap";
            // 
            // pb_KitapKapak
            // 
            pb_KitapKapak.Location = new Point(16, 33);
            pb_KitapKapak.Name = "pb_KitapKapak";
            pb_KitapKapak.Size = new Size(289, 371);
            pb_KitapKapak.TabIndex = 0;
            pb_KitapKapak.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.GradientActiveCaption;
            panel2.Controls.Add(groupBox1);
            panel2.Location = new Point(37, 93);
            panel2.Name = "panel2";
            panel2.Size = new Size(298, 469);
            panel2.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(lbl_ToplamSayfa);
            groupBox1.Controls.Add(lbl_Yazar);
            groupBox1.Controls.Add(lbl_KitapAdi);
            groupBox1.Location = new Point(23, 18);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(252, 427);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kitap Bilgileri";
            // 
            // lbl_ToplamSayfa
            // 
            lbl_ToplamSayfa.AutoSize = true;
            lbl_ToplamSayfa.Location = new Point(20, 136);
            lbl_ToplamSayfa.Name = "lbl_ToplamSayfa";
            lbl_ToplamSayfa.Size = new Size(193, 20);
            lbl_ToplamSayfa.TabIndex = 2;
            lbl_ToplamSayfa.Text = "Toplam Sayfa Sayısı: [Sayfa]";
            // 
            // lbl_Yazar
            // 
            lbl_Yazar.AutoSize = true;
            lbl_Yazar.Location = new Point(20, 91);
            lbl_Yazar.Name = "lbl_Yazar";
            lbl_Yazar.Size = new Size(123, 20);
            lbl_Yazar.TabIndex = 1;
            lbl_Yazar.Text = "Yazar: [Yazar Adı]";
            // 
            // lbl_KitapAdi
            // 
            lbl_KitapAdi.AutoSize = true;
            lbl_KitapAdi.BackColor = SystemColors.Control;
            lbl_KitapAdi.Location = new Point(20, 42);
            lbl_KitapAdi.Name = "lbl_KitapAdi";
            lbl_KitapAdi.Size = new Size(174, 20);
            lbl_KitapAdi.TabIndex = 0;
            lbl_KitapAdi.Text = "Kitap Adı: [Seçilen Kitap]";
            // 
            // panel3
            // 
            panel3.BackColor = Color.IndianRed;
            panel3.Controls.Add(groupBox2);
            panel3.Location = new Point(783, 89);
            panel3.Name = "panel3";
            panel3.Size = new Size(313, 467);
            panel3.TabIndex = 2;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.White;
            groupBox2.Controls.Add(btn_NotKaydet);
            groupBox2.Controls.Add(rtxt_Notlar);
            groupBox2.Location = new Point(20, 16);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(275, 433);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Alınan Notlar";
            // 
            // btn_NotKaydet
            // 
            btn_NotKaydet.Location = new Point(84, 390);
            btn_NotKaydet.Name = "btn_NotKaydet";
            btn_NotKaydet.Size = new Size(94, 29);
            btn_NotKaydet.TabIndex = 1;
            btn_NotKaydet.Text = "Kaydet";
            btn_NotKaydet.UseVisualStyleBackColor = true;
            // 
            // rtxt_Notlar
            // 
            rtxt_Notlar.Location = new Point(6, 26);
            rtxt_Notlar.Name = "rtxt_Notlar";
            rtxt_Notlar.Size = new Size(252, 347);
            rtxt_Notlar.TabIndex = 0;
            rtxt_Notlar.Text = "";
            // 
            // prg_OkumaIlerleme
            // 
            prg_OkumaIlerleme.Location = new Point(334, 21);
            prg_OkumaIlerleme.Name = "prg_OkumaIlerleme";
            prg_OkumaIlerleme.Size = new Size(387, 29);
            prg_OkumaIlerleme.TabIndex = 3;
            // 
            // lbl_OkumaYuzdesi
            // 
            lbl_OkumaYuzdesi.AutoSize = true;
            lbl_OkumaYuzdesi.Location = new Point(177, 21);
            lbl_OkumaYuzdesi.Name = "lbl_OkumaYuzdesi";
            lbl_OkumaYuzdesi.Size = new Size(114, 20);
            lbl_OkumaYuzdesi.TabIndex = 4;
            lbl_OkumaYuzdesi.Text = "%0 Tamamlandı";
            // 
            // btn_IlerlemeKaydet
            // 
            btn_IlerlemeKaydet.Location = new Point(36, 366);
            btn_IlerlemeKaydet.Name = "btn_IlerlemeKaydet";
            btn_IlerlemeKaydet.Size = new Size(150, 29);
            btn_IlerlemeKaydet.TabIndex = 5;
            btn_IlerlemeKaydet.Text = "İlerlemeyi Güncelle";
            btn_IlerlemeKaydet.UseVisualStyleBackColor = true;
            // 
            // btn_KitabiOku
            // 
            btn_KitabiOku.Location = new Point(603, 600);
            btn_KitabiOku.Name = "btn_KitabiOku";
            btn_KitabiOku.Size = new Size(205, 29);
            btn_KitabiOku.TabIndex = 6;
            btn_KitabiOku.Text = "Kitabı Oku (PDF Aç)";
            btn_KitabiOku.UseVisualStyleBackColor = true;
            btn_KitabiOku.Click += btn_KitabiOku_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(255, 255, 192);
            panel4.Controls.Add(groupBox3);
            panel4.Location = new Point(1119, 93);
            panel4.Name = "panel4";
            panel4.Size = new Size(298, 469);
            panel4.TabIndex = 7;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.White;
            groupBox3.Controls.Add(num_KaldigiSayfa);
            groupBox3.Controls.Add(label1);
            groupBox3.Controls.Add(btn_IlerlemeKaydet);
            groupBox3.Location = new Point(23, 18);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(252, 427);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Sayfa Güncelle";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // num_KaldigiSayfa
            // 
            num_KaldigiSayfa.Location = new Point(36, 91);
            num_KaldigiSayfa.Name = "num_KaldigiSayfa";
            num_KaldigiSayfa.Size = new Size(150, 27);
            num_KaldigiSayfa.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 44);
            label1.Name = "label1";
            label1.Size = new Size(112, 20);
            label1.TabIndex = 6;
            label1.Text = "Kaldığım Sayfa:";
            // 
            // btn_PdfAktar
            // 
            btn_PdfAktar.Location = new Point(603, 661);
            btn_PdfAktar.Name = "btn_PdfAktar";
            btn_PdfAktar.Size = new Size(212, 29);
            btn_PdfAktar.TabIndex = 8;
            btn_PdfAktar.Text = "Düzenlenebilir PDF İndir";
            btn_PdfAktar.UseVisualStyleBackColor = true;
            // 
            // frm_KitapDetay
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1440, 705);
            Controls.Add(btn_PdfAktar);
            Controls.Add(panel4);
            Controls.Add(btn_KitabiOku);
            Controls.Add(lbl_OkumaYuzdesi);
            Controls.Add(prg_OkumaIlerleme);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "frm_KitapDetay";
            Text = "Kitap Detayları";
            Load += frm_KitapDetay_Load;
            panel1.ResumeLayout(false);
            grp_KitapDetay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pb_KitapKapak).EndInit();
            panel2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel3.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)num_KaldigiSayfa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private GroupBox grp_KitapDetay;
        private PictureBox pb_KitapKapak;
        private Panel panel2;
        private GroupBox groupBox1;
        private Label lbl_Yazar;
        private Label lbl_KitapAdi;
        private Label lbl_ToplamSayfa;
        private Panel panel3;
        private GroupBox groupBox2;
        private Button btn_NotKaydet;
        private RichTextBox rtxt_Notlar;
        private ProgressBar prg_OkumaIlerleme;
        private Label lbl_OkumaYuzdesi;
        private Button btn_IlerlemeKaydet;
        private Button btn_KitabiOku;
        private Panel panel4;
        private GroupBox groupBox3;
        private Label label1;
        private NumericUpDown num_KaldigiSayfa;
        private Button btn_PdfAktar;
    }
}