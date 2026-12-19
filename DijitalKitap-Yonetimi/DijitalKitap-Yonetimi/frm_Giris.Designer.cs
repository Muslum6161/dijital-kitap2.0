namespace DijitalKitap_Yonetimi
{
    partial class frm_Giris
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbl_Baslik = new Label();
            panel1 = new Panel();
            groupBox1 = new GroupBox();
            lbl_Mesaj = new Label();
            btn_Temizle = new Button();
            btn_GirisYap = new Button();
            txt_Sifre = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txt_KullaniciAdi = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lbl_Baslik
            // 
            lbl_Baslik.AutoSize = true;
            lbl_Baslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lbl_Baslik.Location = new Point(204, 85);
            lbl_Baslik.Name = "lbl_Baslik";
            lbl_Baslik.Size = new Size(412, 28);
            lbl_Baslik.TabIndex = 0;
            lbl_Baslik.Text = "Dijital Kitap Yönetim Sistemi - Giriş Ekranı\r\n";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(238, 142);
            panel1.Name = "panel1";
            panel1.Size = new Size(378, 346);
            panel1.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ButtonHighlight;
            groupBox1.Controls.Add(lbl_Mesaj);
            groupBox1.Controls.Add(btn_Temizle);
            groupBox1.Controls.Add(btn_GirisYap);
            groupBox1.Controls.Add(txt_Sifre);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txt_KullaniciAdi);
            groupBox1.Location = new Point(20, 17);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(337, 310);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kullanıcı Giriş";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // lbl_Mesaj
            // 
            lbl_Mesaj.AutoSize = true;
            lbl_Mesaj.BackColor = Color.Red;
            lbl_Mesaj.Location = new Point(120, 146);
            lbl_Mesaj.Name = "lbl_Mesaj";
            lbl_Mesaj.Size = new Size(0, 20);
            lbl_Mesaj.TabIndex = 8;
            // 
            // btn_Temizle
            // 
            btn_Temizle.Location = new Point(120, 235);
            btn_Temizle.Name = "btn_Temizle";
            btn_Temizle.Size = new Size(94, 29);
            btn_Temizle.TabIndex = 7;
            btn_Temizle.Text = "Temizle";
            btn_Temizle.UseVisualStyleBackColor = true;
            btn_Temizle.Click += btn_Temizle_Click;
            // 
            // btn_GirisYap
            // 
            btn_GirisYap.Location = new Point(120, 180);
            btn_GirisYap.Name = "btn_GirisYap";
            btn_GirisYap.Size = new Size(94, 29);
            btn_GirisYap.TabIndex = 6;
            btn_GirisYap.Text = "Giriş Yap";
            btn_GirisYap.UseVisualStyleBackColor = true;
            btn_GirisYap.Click += btn_GirisYap_Click;
            // 
            // txt_Sifre
            // 
            txt_Sifre.Location = new Point(139, 93);
            txt_Sifre.Name = "txt_Sifre";
            txt_Sifre.PasswordChar = '*';
            txt_Sifre.Size = new Size(160, 27);
            txt_Sifre.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 49);
            label1.Name = "label1";
            label1.Size = new Size(95, 20);
            label1.TabIndex = 4;
            label1.Text = "Kullanıcı Adı:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(63, 100);
            label2.Name = "label2";
            label2.Size = new Size(42, 20);
            label2.TabIndex = 2;
            label2.Text = "Şifre:";
            // 
            // txt_KullaniciAdi
            // 
            txt_KullaniciAdi.Location = new Point(139, 42);
            txt_KullaniciAdi.Name = "txt_KullaniciAdi";
            txt_KullaniciAdi.Size = new Size(160, 27);
            txt_KullaniciAdi.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 41);
            label3.Name = "label3";
            label3.Size = new Size(108, 20);
            label3.TabIndex = 2;
            label3.Text = "Admin Bilgileri";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(35, 106);
            label4.Name = "label4";
            label4.Size = new Size(78, 20);
            label4.TabIndex = 3;
            label4.Text = "Şifre: 1234";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(35, 74);
            label5.Name = "label5";
            label5.Size = new Size(141, 20);
            label5.TabIndex = 3;
            label5.Text = "Kullanıcı Adı: admin";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(35, 159);
            label6.Name = "label6";
            label6.Size = new Size(120, 20);
            label6.TabIndex = 4;
            label6.Text = "Okuyucu bilgileri";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(35, 208);
            label7.Name = "label7";
            label7.Size = new Size(153, 20);
            label7.TabIndex = 5;
            label7.Text = "Kullanıcı Adı: okuyucu";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(35, 240);
            label8.Name = "label8";
            label8.Size = new Size(78, 20);
            label8.TabIndex = 6;
            label8.Text = "Şifre: 1234";
            // 
            // frm_Giris
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(887, 596);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(panel1);
            Controls.Add(lbl_Baslik);
            Name = "frm_Giris";
            Text = "Kullanıcı Giriş";
            Load += frm_Giris_Load;
            panel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_Baslik;
        private Panel panel1;
        private GroupBox groupBox1;
        private Label label2;
        private TextBox txt_KullaniciAdi;
        private TextBox txt_Sifre;
        private Label label1;
        private Label lbl_Mesaj;
        private Button btn_Temizle;
        private Button btn_GirisYap;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
    }
}
