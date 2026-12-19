namespace DijitalKitap_Yonetimi
{
    partial class frm_KitapEkleDuzenle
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
            grp_KitapBilgileri = new GroupBox();
            txt_Yayinevi = new TextBox();
            label5 = new Label();
            num_ToplamSayfa = new NumericUpDown();
            label4 = new Label();
            cmb_Kategori = new ComboBox();
            label3 = new Label();
            txt_Yazar = new TextBox();
            label2 = new Label();
            txt_KitapAdi = new TextBox();
            label1 = new Label();
            panel1 = new Panel();
            grp_KapakResmi = new GroupBox();
            btn_ResimSec = new Button();
            pic_KapakResmi = new PictureBox();
            panel2 = new Panel();
            btn_Kaydet = new Button();
            btn_Iptal = new Button();
            grp_KitapBilgileri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)num_ToplamSayfa).BeginInit();
            panel1.SuspendLayout();
            grp_KapakResmi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pic_KapakResmi).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // grp_KitapBilgileri
            // 
            grp_KitapBilgileri.BackColor = Color.White;
            grp_KitapBilgileri.Controls.Add(txt_Yayinevi);
            grp_KitapBilgileri.Controls.Add(label5);
            grp_KitapBilgileri.Controls.Add(num_ToplamSayfa);
            grp_KitapBilgileri.Controls.Add(label4);
            grp_KitapBilgileri.Controls.Add(cmb_Kategori);
            grp_KitapBilgileri.Controls.Add(label3);
            grp_KitapBilgileri.Controls.Add(txt_Yazar);
            grp_KitapBilgileri.Controls.Add(label2);
            grp_KitapBilgileri.Controls.Add(txt_KitapAdi);
            grp_KitapBilgileri.Controls.Add(label1);
            grp_KitapBilgileri.Location = new Point(18, 23);
            grp_KitapBilgileri.Name = "grp_KitapBilgileri";
            grp_KitapBilgileri.Size = new Size(377, 347);
            grp_KitapBilgileri.TabIndex = 0;
            grp_KitapBilgileri.TabStop = false;
            grp_KitapBilgileri.Text = "Kitap Bilgileri";
            grp_KitapBilgileri.Enter += grp_KitapBilgileri_Enter;
            // 
            // txt_Yayinevi
            // 
            txt_Yayinevi.Location = new Point(154, 254);
            txt_Yayinevi.Name = "txt_Yayinevi";
            txt_Yayinevi.Size = new Size(150, 27);
            txt_Yayinevi.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(59, 261);
            label5.Name = "label5";
            label5.Size = new Size(65, 20);
            label5.TabIndex = 8;
            label5.Text = "Yayınevi:";
            // 
            // num_ToplamSayfa
            // 
            num_ToplamSayfa.BackColor = SystemColors.Info;
            num_ToplamSayfa.Location = new Point(154, 212);
            num_ToplamSayfa.Name = "num_ToplamSayfa";
            num_ToplamSayfa.Size = new Size(150, 27);
            num_ToplamSayfa.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 214);
            label4.Name = "label4";
            label4.Size = new Size(102, 20);
            label4.TabIndex = 6;
            label4.Text = "Toplam Sayfa:";
            // 
            // cmb_Kategori
            // 
            cmb_Kategori.FormattingEnabled = true;
            cmb_Kategori.Location = new Point(154, 157);
            cmb_Kategori.Name = "cmb_Kategori";
            cmb_Kategori.Size = new Size(151, 28);
            cmb_Kategori.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(55, 160);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 4;
            label3.Text = "Kategori:";
            // 
            // txt_Yazar
            // 
            txt_Yazar.Location = new Point(157, 98);
            txt_Yazar.Name = "txt_Yazar";
            txt_Yazar.Size = new Size(148, 27);
            txt_Yazar.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(50, 101);
            label2.Name = "label2";
            label2.Size = new Size(74, 20);
            label2.TabIndex = 2;
            label2.Text = "Yazar Adı:";
            // 
            // txt_KitapAdi
            // 
            txt_KitapAdi.Location = new Point(157, 38);
            txt_KitapAdi.Name = "txt_KitapAdi";
            txt_KitapAdi.Size = new Size(148, 27);
            txt_KitapAdi.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(50, 41);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 0;
            label1.Text = "Kitap Adı:";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Controls.Add(grp_KapakResmi);
            panel1.Location = new Point(502, 29);
            panel1.Name = "panel1";
            panel1.Size = new Size(433, 551);
            panel1.TabIndex = 1;
            // 
            // grp_KapakResmi
            // 
            grp_KapakResmi.BackColor = Color.White;
            grp_KapakResmi.Controls.Add(btn_ResimSec);
            grp_KapakResmi.Controls.Add(pic_KapakResmi);
            grp_KapakResmi.Location = new Point(16, 14);
            grp_KapakResmi.Name = "grp_KapakResmi";
            grp_KapakResmi.Size = new Size(400, 519);
            grp_KapakResmi.TabIndex = 0;
            grp_KapakResmi.TabStop = false;
            grp_KapakResmi.Text = "Kitap Kapağı";
            // 
            // btn_ResimSec
            // 
            btn_ResimSec.Location = new Point(154, 473);
            btn_ResimSec.Name = "btn_ResimSec";
            btn_ResimSec.Size = new Size(94, 29);
            btn_ResimSec.TabIndex = 1;
            btn_ResimSec.Text = "Resim Seç";
            btn_ResimSec.UseVisualStyleBackColor = true;
            // 
            // pic_KapakResmi
            // 
            pic_KapakResmi.Location = new Point(18, 26);
            pic_KapakResmi.Name = "pic_KapakResmi";
            pic_KapakResmi.Size = new Size(364, 423);
            pic_KapakResmi.SizeMode = PictureBoxSizeMode.CenterImage;
            pic_KapakResmi.TabIndex = 0;
            pic_KapakResmi.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveCaption;
            panel2.Controls.Add(grp_KitapBilgileri);
            panel2.Location = new Point(34, 34);
            panel2.Name = "panel2";
            panel2.Size = new Size(422, 393);
            panel2.TabIndex = 2;
            panel2.Paint += panel2_Paint;
            // 
            // btn_Kaydet
            // 
            btn_Kaydet.Location = new Point(123, 533);
            btn_Kaydet.Name = "btn_Kaydet";
            btn_Kaydet.Size = new Size(94, 29);
            btn_Kaydet.TabIndex = 3;
            btn_Kaydet.Text = "Kaydet";
            btn_Kaydet.UseVisualStyleBackColor = true;
            // 
            // btn_Iptal
            // 
            btn_Iptal.Location = new Point(274, 533);
            btn_Iptal.Name = "btn_Iptal";
            btn_Iptal.Size = new Size(94, 29);
            btn_Iptal.TabIndex = 4;
            btn_Iptal.Text = "İptal";
            btn_Iptal.UseVisualStyleBackColor = true;
            // 
            // frm_KitapEkleDuzenle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1024, 696);
            Controls.Add(btn_Iptal);
            Controls.Add(btn_Kaydet);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "frm_KitapEkleDuzenle";
            Text = "Kitap Ekle & Düzenle";
            Load += frm_KitapEkleDuzenle_Load;
            grp_KitapBilgileri.ResumeLayout(false);
            grp_KitapBilgileri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)num_ToplamSayfa).EndInit();
            panel1.ResumeLayout(false);
            grp_KapakResmi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pic_KapakResmi).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grp_KitapBilgileri;
        private Label label1;
        private Label label4;
        private ComboBox cmb_Kategori;
        private Label label3;
        private TextBox txt_Yazar;
        private Label label2;
        private TextBox txt_KitapAdi;
        private Label label5;
        private NumericUpDown num_ToplamSayfa;
        private TextBox txt_Yayinevi;
        private Panel panel1;
        private GroupBox grp_KapakResmi;
        private PictureBox pic_KapakResmi;
        private Panel panel2;
        private Button button1;
        private Button btn_ResimSec;
        private Button btn_Kaydet;
        private Button btn_Iptal;
    }
}