namespace RestoranGarsonApp
{
    partial class DashboardFrm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardFrm));
            this.kryptonContextMenu1 = new Krypton.Toolkit.KryptonContextMenu();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnCikis = new System.Windows.Forms.Button();
            this.lblGarson = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnUrunYonetimi = new System.Windows.Forms.Button();
            this.btnPersonelYonetimi = new System.Windows.Forms.Button();
            this.btnSifremiDegistir = new System.Windows.Forms.Button();
            this.lblQrBaslik = new System.Windows.Forms.Label();
            this.lblAktifBaslik = new System.Windows.Forms.Label();
            this.lblBosBaslik = new System.Windows.Forms.Label();
            this.lblHazirBaslik = new System.Windows.Forms.Label();
            this.lblQrSayi = new System.Windows.Forms.Label();
            this.lblAktifSayi = new System.Windows.Forms.Label();
            this.lblBosSayi = new System.Windows.Forms.Label();
            this.lblHazirSayi = new System.Windows.Forms.Label();
            this.btnMasalar = new System.Windows.Forms.Button();
            this.btnSiparisler = new System.Windows.Forms.Button();
            this.btnQrSiparisler = new System.Windows.Forms.Button();
            this.btnHesap = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Gainsboro;
            this.groupBox1.Controls.Add(this.btnCikis);
            this.groupBox1.Controls.Add(this.lblGarson);
            this.groupBox1.Controls.Add(this.lblBaslik);
            this.groupBox1.Controls.Add(this.btnSifremiDegistir);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(975, 69);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // btnCikis
            // 
            this.btnCikis.Font = new System.Drawing.Font("Georgia", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.Location = new System.Drawing.Point(631, 12);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(151, 46);
            this.btnCikis.TabIndex = 1;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // lblGarson
            // 
            this.lblGarson.AutoSize = true;
            this.lblGarson.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGarson.Location = new System.Drawing.Point(487, 33);
            this.lblGarson.Name = "lblGarson";
            this.lblGarson.Size = new System.Drawing.Size(101, 18);
            this.lblGarson.TabIndex = 0;
            this.lblGarson.Text = "Garson Ad:";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Goudy Stout", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaslik.Location = new System.Drawing.Point(27, 25);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(215, 22);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "MAISON DORÉ";
            // 
            // btnUrunYonetimi
            // 
            this.btnUrunYonetimi.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUrunYonetimi.Location = new System.Drawing.Point(657, 237);
            this.btnUrunYonetimi.Name = "btnUrunYonetimi";
            this.btnUrunYonetimi.Size = new System.Drawing.Size(183, 63);
            this.btnUrunYonetimi.TabIndex = 2;
            this.btnUrunYonetimi.Text = "Ürün Yönetimi";
            this.btnUrunYonetimi.UseVisualStyleBackColor = true;
            this.btnUrunYonetimi.Click += new System.EventHandler(this.btnUrunYonetimi_Click);
            // 
            // btnPersonelYonetimi
            // 
            this.btnPersonelYonetimi.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPersonelYonetimi.Location = new System.Drawing.Point(657, 365);
            this.btnPersonelYonetimi.Name = "btnPersonelYonetimi";
            this.btnPersonelYonetimi.Size = new System.Drawing.Size(183, 63);
            this.btnPersonelYonetimi.TabIndex = 3;
            this.btnPersonelYonetimi.Text = "Personel Yönetimi";
            this.btnPersonelYonetimi.UseVisualStyleBackColor = true;
            this.btnPersonelYonetimi.Click += new System.EventHandler(this.btnPersonelYonetimi_Click);
            // 
            // btnSifremiDegistir
            // 
            this.btnSifremiDegistir.Font = new System.Drawing.Font("Georgia", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSifremiDegistir.Location = new System.Drawing.Point(813, 18);
            this.btnSifremiDegistir.Name = "btnSifremiDegistir";
            this.btnSifremiDegistir.Size = new System.Drawing.Size(126, 40);
            this.btnSifremiDegistir.TabIndex = 4;
            this.btnSifremiDegistir.Text = "Şifre değiştir";
            this.btnSifremiDegistir.UseVisualStyleBackColor = true;
            this.btnSifremiDegistir.Click += new System.EventHandler(this.btnSifremiDegistir_Click);
            // 
            // lblQrBaslik
            // 
            this.lblQrBaslik.AutoSize = true;
            this.lblQrBaslik.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblQrBaslik.ForeColor = System.Drawing.Color.White;
            this.lblQrBaslik.Location = new System.Drawing.Point(55, 107);
            this.lblQrBaslik.Name = "lblQrBaslik";
            this.lblQrBaslik.Size = new System.Drawing.Size(111, 18);
            this.lblQrBaslik.TabIndex = 0;
            this.lblQrBaslik.Text = "Bekleyen QR";
            this.lblQrBaslik.Click += new System.EventHandler(this.lblQrBaslik_Click);
            // 
            // lblAktifBaslik
            // 
            this.lblAktifBaslik.AutoSize = true;
            this.lblAktifBaslik.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAktifBaslik.ForeColor = System.Drawing.Color.White;
            this.lblAktifBaslik.Location = new System.Drawing.Point(314, 107);
            this.lblAktifBaslik.Name = "lblAktifBaslik";
            this.lblAktifBaslik.Size = new System.Drawing.Size(96, 18);
            this.lblAktifBaslik.TabIndex = 0;
            this.lblAktifBaslik.Text = "Aktif Masa";
            // 
            // lblBosBaslik
            // 
            this.lblBosBaslik.AutoSize = true;
            this.lblBosBaslik.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBosBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBosBaslik.Location = new System.Drawing.Point(539, 107);
            this.lblBosBaslik.Name = "lblBosBaslik";
            this.lblBosBaslik.Size = new System.Drawing.Size(84, 18);
            this.lblBosBaslik.TabIndex = 0;
            this.lblBosBaslik.Text = "Boş Masa";
            // 
            // lblHazirBaslik
            // 
            this.lblHazirBaslik.AutoSize = true;
            this.lblHazirBaslik.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHazirBaslik.ForeColor = System.Drawing.Color.White;
            this.lblHazirBaslik.Location = new System.Drawing.Point(697, 107);
            this.lblHazirBaslik.Name = "lblHazirBaslik";
            this.lblHazirBaslik.Size = new System.Drawing.Size(118, 18);
            this.lblHazirBaslik.TabIndex = 0;
            this.lblHazirBaslik.Text = "Hazır Sipariş";
            // 
            // lblQrSayi
            // 
            this.lblQrSayi.AutoSize = true;
            this.lblQrSayi.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblQrSayi.ForeColor = System.Drawing.Color.White;
            this.lblQrSayi.Location = new System.Drawing.Point(96, 147);
            this.lblQrSayi.Name = "lblQrSayi";
            this.lblQrSayi.Size = new System.Drawing.Size(17, 18);
            this.lblQrSayi.TabIndex = 0;
            this.lblQrSayi.Text = "1";
            // 
            // lblAktifSayi
            // 
            this.lblAktifSayi.AutoSize = true;
            this.lblAktifSayi.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAktifSayi.ForeColor = System.Drawing.Color.White;
            this.lblAktifSayi.Location = new System.Drawing.Point(351, 147);
            this.lblAktifSayi.Name = "lblAktifSayi";
            this.lblAktifSayi.Size = new System.Drawing.Size(18, 18);
            this.lblAktifSayi.TabIndex = 0;
            this.lblAktifSayi.Text = "2";
            this.lblAktifSayi.Click += new System.EventHandler(this.lblAktifSayi_Click);
            // 
            // lblBosSayi
            // 
            this.lblBosSayi.AutoSize = true;
            this.lblBosSayi.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBosSayi.ForeColor = System.Drawing.Color.White;
            this.lblBosSayi.Location = new System.Drawing.Point(570, 147);
            this.lblBosSayi.Name = "lblBosSayi";
            this.lblBosSayi.Size = new System.Drawing.Size(18, 18);
            this.lblBosSayi.TabIndex = 0;
            this.lblBosSayi.Text = "3";
            // 
            // lblHazirSayi
            // 
            this.lblHazirSayi.AutoSize = true;
            this.lblHazirSayi.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHazirSayi.ForeColor = System.Drawing.Color.White;
            this.lblHazirSayi.Location = new System.Drawing.Point(740, 147);
            this.lblHazirSayi.Name = "lblHazirSayi";
            this.lblHazirSayi.Size = new System.Drawing.Size(18, 18);
            this.lblHazirSayi.TabIndex = 0;
            this.lblHazirSayi.Text = "4";
            this.lblHazirSayi.Click += new System.EventHandler(this.lblHazirSayi_Click);
            // 
            // btnMasalar
            // 
            this.btnMasalar.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMasalar.Location = new System.Drawing.Point(151, 237);
            this.btnMasalar.Name = "btnMasalar";
            this.btnMasalar.Size = new System.Drawing.Size(185, 70);
            this.btnMasalar.TabIndex = 1;
            this.btnMasalar.Text = "MASALAR";
            this.btnMasalar.UseVisualStyleBackColor = true;
            this.btnMasalar.Click += new System.EventHandler(this.btnMasalar_Click);
            // 
            // btnSiparisler
            // 
            this.btnSiparisler.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSiparisler.Location = new System.Drawing.Point(151, 365);
            this.btnSiparisler.Name = "btnSiparisler";
            this.btnSiparisler.Size = new System.Drawing.Size(185, 70);
            this.btnSiparisler.TabIndex = 1;
            this.btnSiparisler.Text = "SİPARİŞLER";
            this.btnSiparisler.UseVisualStyleBackColor = true;
            this.btnSiparisler.Click += new System.EventHandler(this.btnSiparisler_Click);
            // 
            // btnQrSiparisler
            // 
            this.btnQrSiparisler.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnQrSiparisler.Location = new System.Drawing.Point(403, 237);
            this.btnQrSiparisler.Name = "btnQrSiparisler";
            this.btnQrSiparisler.Size = new System.Drawing.Size(185, 70);
            this.btnQrSiparisler.TabIndex = 1;
            this.btnQrSiparisler.Text = "QR SİPARİŞLER";
            this.btnQrSiparisler.UseVisualStyleBackColor = true;
            this.btnQrSiparisler.Click += new System.EventHandler(this.btnQrSiparisler_Click);
            // 
            // btnHesap
            // 
            this.btnHesap.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHesap.Location = new System.Drawing.Point(403, 365);
            this.btnHesap.Name = "btnHesap";
            this.btnHesap.Size = new System.Drawing.Size(185, 70);
            this.btnHesap.TabIndex = 1;
            this.btnHesap.Text = "HESAP";
            this.btnHesap.UseVisualStyleBackColor = true;
            this.btnHesap.Click += new System.EventHandler(this.btnHesap_Click);
            // 
            // DashboardFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(43)))), ((int)(((byte)(49)))));
            this.ClientSize = new System.Drawing.Size(975, 524);
            this.Controls.Add(this.btnHesap);
            this.Controls.Add(this.btnUrunYonetimi);
            this.Controls.Add(this.btnPersonelYonetimi);
            this.Controls.Add(this.btnQrSiparisler);
            this.Controls.Add(this.btnSiparisler);
            this.Controls.Add(this.btnMasalar);
            this.Controls.Add(this.lblHazirSayi);
            this.Controls.Add(this.lblHazirBaslik);
            this.Controls.Add(this.lblBosSayi);
            this.Controls.Add(this.lblBosBaslik);
            this.Controls.Add(this.lblAktifSayi);
            this.Controls.Add(this.lblAktifBaslik);
            this.Controls.Add(this.lblQrSayi);
            this.Controls.Add(this.lblQrBaslik);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DashboardFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ana Sayfa";
            this.Load += new System.EventHandler(this.DashboardFrm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Toolkit.KryptonContextMenu kryptonContextMenu1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnUrunYonetimi;
        private System.Windows.Forms.Button btnPersonelYonetimi;
        private System.Windows.Forms.Button btnSifremiDegistir;
        private System.Windows.Forms.Label lblGarson;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblQrBaslik;
        private System.Windows.Forms.Label lblAktifBaslik;
        private System.Windows.Forms.Label lblBosBaslik;
        private System.Windows.Forms.Label lblHazirBaslik;
        private System.Windows.Forms.Label lblQrSayi;
        private System.Windows.Forms.Label lblAktifSayi;
        private System.Windows.Forms.Label lblBosSayi;
        private System.Windows.Forms.Label lblHazirSayi;
        private System.Windows.Forms.Button btnMasalar;
        private System.Windows.Forms.Button btnSiparisler;
        private System.Windows.Forms.Button btnQrSiparisler;
        private System.Windows.Forms.Button btnHesap;
    }
}