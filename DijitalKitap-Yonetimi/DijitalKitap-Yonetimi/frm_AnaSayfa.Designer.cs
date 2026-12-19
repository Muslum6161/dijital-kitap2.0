namespace DijitalKitap_Yonetimi
{
    partial class frm_AnaSayfa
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
            pnl_SolMenu = new Panel();
            groupBox1 = new GroupBox();
            btn_CikisYap = new Button();
            btn_OkumaTakip = new Button();
            btn_KitapEkle = new Button();
            btn_Kutuphane = new Button();
            pnl_UstBar = new Panel();
            lbl_RolBilgi = new Label();
            lbl_Karsilama = new Label();
            lbl_ToplamKitap = new GroupBox();
            lbl_OkunanKitap = new GroupBox();
            lbl_DevamEdenKitap = new GroupBox();
            pnl_SolMenu.SuspendLayout();
            groupBox1.SuspendLayout();
            pnl_UstBar.SuspendLayout();
            SuspendLayout();
            // 
            // pnl_SolMenu
            // 
            pnl_SolMenu.BackColor = Color.FromArgb(192, 192, 0);
            pnl_SolMenu.Controls.Add(groupBox1);
            pnl_SolMenu.Location = new Point(31, 118);
            pnl_SolMenu.Name = "pnl_SolMenu";
            pnl_SolMenu.Size = new Size(283, 292);
            pnl_SolMenu.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(btn_CikisYap);
            groupBox1.Controls.Add(btn_OkumaTakip);
            groupBox1.Controls.Add(btn_KitapEkle);
            groupBox1.Controls.Add(btn_Kutuphane);
            groupBox1.Location = new Point(15, 18);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 260);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "İşlemler";
            // 
            // btn_CikisYap
            // 
            btn_CikisYap.Location = new Point(80, 203);
            btn_CikisYap.Name = "btn_CikisYap";
            btn_CikisYap.Size = new Size(94, 29);
            btn_CikisYap.TabIndex = 4;
            btn_CikisYap.Text = "Çıkış Yap";
            btn_CikisYap.UseVisualStyleBackColor = true;
            btn_CikisYap.Click += btn_CikisYap_Click;
            // 
            // btn_OkumaTakip
            // 
            btn_OkumaTakip.Location = new Point(32, 155);
            btn_OkumaTakip.Name = "btn_OkumaTakip";
            btn_OkumaTakip.Size = new Size(177, 29);
            btn_OkumaTakip.TabIndex = 2;
            btn_OkumaTakip.Text = "📖 Okuma Takibim";
            btn_OkumaTakip.UseVisualStyleBackColor = true;
            btn_OkumaTakip.Click += btn_OkumaTakip_Click;
            // 
            // btn_KitapEkle
            // 
            btn_KitapEkle.Location = new Point(32, 99);
            btn_KitapEkle.Name = "btn_KitapEkle";
            btn_KitapEkle.Size = new Size(177, 29);
            btn_KitapEkle.TabIndex = 1;
            btn_KitapEkle.Text = "➕ Kitap Ekle (Admin)";
            btn_KitapEkle.UseVisualStyleBackColor = true;
            // 
            // btn_Kutuphane
            // 
            btn_Kutuphane.Location = new Point(32, 50);
            btn_Kutuphane.Name = "btn_Kutuphane";
            btn_Kutuphane.Size = new Size(177, 29);
            btn_Kutuphane.TabIndex = 0;
            btn_Kutuphane.Text = "📚 Kitaplık";
            btn_Kutuphane.UseVisualStyleBackColor = true;
            // 
            // pnl_UstBar
            // 
            pnl_UstBar.Controls.Add(lbl_RolBilgi);
            pnl_UstBar.Controls.Add(lbl_Karsilama);
            pnl_UstBar.Location = new Point(34, 38);
            pnl_UstBar.Name = "pnl_UstBar";
            pnl_UstBar.Size = new Size(950, 50);
            pnl_UstBar.TabIndex = 1;
            // 
            // lbl_RolBilgi
            // 
            lbl_RolBilgi.AutoSize = true;
            lbl_RolBilgi.Location = new Point(462, 17);
            lbl_RolBilgi.Name = "lbl_RolBilgi";
            lbl_RolBilgi.Size = new Size(233, 20);
            lbl_RolBilgi.TabIndex = 1;
            lbl_RolBilgi.Text = "Rol: Admin\" (veya \"Rol: Okuyucu\")";
            // 
            // lbl_Karsilama
            // 
            lbl_Karsilama.AutoSize = true;
            lbl_Karsilama.Location = new Point(44, 17);
            lbl_Karsilama.Name = "lbl_Karsilama";
            lbl_Karsilama.Size = new Size(173, 20);
            lbl_Karsilama.TabIndex = 0;
            lbl_Karsilama.Text = "Hoş geldiniz, [Ad Soyad]";
            // 
            // lbl_ToplamKitap
            // 
            lbl_ToplamKitap.Location = new Point(352, 186);
            lbl_ToplamKitap.Name = "lbl_ToplamKitap";
            lbl_ToplamKitap.Size = new Size(181, 158);
            lbl_ToplamKitap.TabIndex = 2;
            lbl_ToplamKitap.TabStop = false;
            lbl_ToplamKitap.Text = "Kütüphanedeki Toplam Kitap: 0";
            // 
            // lbl_OkunanKitap
            // 
            lbl_OkunanKitap.Location = new Point(569, 186);
            lbl_OkunanKitap.Name = "lbl_OkunanKitap";
            lbl_OkunanKitap.Size = new Size(181, 158);
            lbl_OkunanKitap.TabIndex = 3;
            lbl_OkunanKitap.TabStop = false;
            lbl_OkunanKitap.Text = "Okuduğum Kitaplar: 0";
            // 
            // lbl_DevamEdenKitap
            // 
            lbl_DevamEdenKitap.Location = new Point(803, 186);
            lbl_DevamEdenKitap.Name = "lbl_DevamEdenKitap";
            lbl_DevamEdenKitap.Size = new Size(215, 158);
            lbl_DevamEdenKitap.TabIndex = 4;
            lbl_DevamEdenKitap.TabStop = false;
            lbl_DevamEdenKitap.Text = "Devam Eden Okumalar: 0";
            // 
            // frm_AnaSayfa
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1159, 683);
            Controls.Add(lbl_DevamEdenKitap);
            Controls.Add(lbl_OkunanKitap);
            Controls.Add(lbl_ToplamKitap);
            Controls.Add(pnl_UstBar);
            Controls.Add(pnl_SolMenu);
            Name = "frm_AnaSayfa";
            Text = "Anasayfa";
            Load += frm_AnaSayfa_Load;
            pnl_SolMenu.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            pnl_UstBar.ResumeLayout(false);
            pnl_UstBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl_SolMenu;
        private GroupBox groupBox1;
        private Button btn_OkumaTakip;
        private Button btn_KitapEkle;
        private Button btn_Kutuphane;
        private Button btn_CikisYap;
        private Panel pnl_UstBar;
        private Label lbl_RolBilgi;
        private Label lbl_Karsilama;
        private GroupBox lbl_ToplamKitap;
        private GroupBox lbl_OkunanKitap;
        private GroupBox lbl_DevamEdenKitap;
    }
}