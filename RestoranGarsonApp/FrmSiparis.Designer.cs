namespace RestoranGarsonApp
{
    partial class FrmSiparis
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSiparis));
            this.lblBaslik = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlSepet = new System.Windows.Forms.Panel();
            this.txtSiparisNotu = new System.Windows.Forms.TextBox();
            this.btnAdetArtir = new System.Windows.Forms.Button();
            this.btnAdetAzalt = new System.Windows.Forms.Button();
            this.btnUrunSil = new System.Windows.Forms.Button();
            this.btnSiparisGonder = new System.Windows.Forms.Button();
            this.lstSepet = new System.Windows.Forms.ListBox();
            this.lblToplam = new System.Windows.Forms.Label();
            this.lblSepetBaslik = new System.Windows.Forms.Label();
            this.flpKategoriler = new System.Windows.Forms.FlowLayoutPanel();
            this.flpUrunler = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1.SuspendLayout();
            this.pnlSepet.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Georgia", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(266, 23);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(291, 25);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "MAISON DORÉ - SİPARİŞ";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(43)))), ((int)(((byte)(49)))));
            this.panel1.Controls.Add(this.lblBaslik);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 75);
            this.panel1.TabIndex = 1;
            // 
            // pnlSepet
            // 
            this.pnlSepet.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSepet.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.pnlSepet.Controls.Add(this.txtSiparisNotu);
            this.pnlSepet.Controls.Add(this.btnAdetArtir);
            this.pnlSepet.Controls.Add(this.btnAdetAzalt);
            this.pnlSepet.Controls.Add(this.btnUrunSil);
            this.pnlSepet.Controls.Add(this.btnSiparisGonder);
            this.pnlSepet.Controls.Add(this.lstSepet);
            this.pnlSepet.Controls.Add(this.lblToplam);
            this.pnlSepet.Controls.Add(this.lblSepetBaslik);
            this.pnlSepet.Font = new System.Drawing.Font("Georgia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.pnlSepet.Location = new System.Drawing.Point(0, 329);
            this.pnlSepet.Name = "pnlSepet";
            this.pnlSepet.Size = new System.Drawing.Size(800, 240);
            this.pnlSepet.TabIndex = 3;
            // 
            // txtSiparisNotu
            // 
            this.txtSiparisNotu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSiparisNotu.Location = new System.Drawing.Point(466, 55);
            this.txtSiparisNotu.Multiline = true;
            this.txtSiparisNotu.Name = "txtSiparisNotu";
            this.txtSiparisNotu.Size = new System.Drawing.Size(300, 50);
            this.txtSiparisNotu.TabIndex = 7;
            this.txtSiparisNotu.Text = "\"Sipariş Notu ...\"";
            this.txtSiparisNotu.TextChanged += new System.EventHandler(this.txtSiparisNotu_TextChanged);
            // 
            // btnAdetArtir
            // 
            this.btnAdetArtir.BackColor = System.Drawing.Color.Red;
            this.btnAdetArtir.Font = new System.Drawing.Font("Georgia", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAdetArtir.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAdetArtir.Location = new System.Drawing.Point(354, 55);
            this.btnAdetArtir.Name = "btnAdetArtir";
            this.btnAdetArtir.Size = new System.Drawing.Size(42, 41);
            this.btnAdetArtir.TabIndex = 6;
            this.btnAdetArtir.Text = "+";
            this.btnAdetArtir.UseVisualStyleBackColor = false;
            this.btnAdetArtir.Click += new System.EventHandler(this.btnAdetArtir_Click);
            // 
            // btnAdetAzalt
            // 
            this.btnAdetAzalt.BackColor = System.Drawing.Color.Red;
            this.btnAdetAzalt.Font = new System.Drawing.Font("Georgia", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAdetAzalt.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAdetAzalt.Location = new System.Drawing.Point(297, 56);
            this.btnAdetAzalt.Name = "btnAdetAzalt";
            this.btnAdetAzalt.Size = new System.Drawing.Size(42, 40);
            this.btnAdetAzalt.TabIndex = 5;
            this.btnAdetAzalt.Text = "-";
            this.btnAdetAzalt.UseVisualStyleBackColor = false;
            this.btnAdetAzalt.Click += new System.EventHandler(this.btnAdetAzalt_Click);
            // 
            // btnUrunSil
            // 
            this.btnUrunSil.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.btnUrunSil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUrunSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnUrunSil.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUrunSil.ForeColor = System.Drawing.Color.White;
            this.btnUrunSil.Location = new System.Drawing.Point(284, 150);
            this.btnUrunSil.Name = "btnUrunSil";
            this.btnUrunSil.Size = new System.Drawing.Size(217, 41);
            this.btnUrunSil.TabIndex = 4;
            this.btnUrunSil.Text = "SEÇİLEN ÜRÜNÜ SİL";
            this.btnUrunSil.UseVisualStyleBackColor = false;
            this.btnUrunSil.Click += new System.EventHandler(this.btnUrunSil_Click);
            // 
            // btnSiparisGonder
            // 
            this.btnSiparisGonder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSiparisGonder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnSiparisGonder.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSiparisGonder.ForeColor = System.Drawing.Color.White;
            this.btnSiparisGonder.Location = new System.Drawing.Point(545, 150);
            this.btnSiparisGonder.Name = "btnSiparisGonder";
            this.btnSiparisGonder.Size = new System.Drawing.Size(227, 41);
            this.btnSiparisGonder.TabIndex = 3;
            this.btnSiparisGonder.Text = "Sipariş Oluştur";
            this.btnSiparisGonder.UseVisualStyleBackColor = false;
            this.btnSiparisGonder.Click += new System.EventHandler(this.btnSiparisGonder_Click_1);
            // 
            // lstSepet
            // 
            this.lstSepet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lstSepet.Font = new System.Drawing.Font("Georgia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstSepet.FormattingEnabled = true;
            this.lstSepet.ItemHeight = 16;
            this.lstSepet.Location = new System.Drawing.Point(33, 55);
            this.lstSepet.Name = "lstSepet";
            this.lstSepet.Size = new System.Drawing.Size(214, 100);
            this.lstSepet.TabIndex = 2;
            // 
            // lblToplam
            // 
            this.lblToplam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblToplam.AutoSize = true;
            this.lblToplam.Font = new System.Drawing.Font("Georgia", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplam.ForeColor = System.Drawing.Color.White;
            this.lblToplam.Location = new System.Drawing.Point(83, 175);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Size = new System.Drawing.Size(109, 16);
            this.lblToplam.TabIndex = 1;
            this.lblToplam.Text = "Toplam Tutar";
            // 
            // lblSepetBaslik
            // 
            this.lblSepetBaslik.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSepetBaslik.AutoSize = true;
            this.lblSepetBaslik.Font = new System.Drawing.Font("Georgia", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSepetBaslik.ForeColor = System.Drawing.Color.White;
            this.lblSepetBaslik.Location = new System.Drawing.Point(113, 23);
            this.lblSepetBaslik.Name = "lblSepetBaslik";
            this.lblSepetBaslik.Size = new System.Drawing.Size(46, 16);
            this.lblSepetBaslik.TabIndex = 0;
            this.lblSepetBaslik.Text = "Sepet";
            // 
            // flpKategoriler
            // 
            this.flpKategoriler.AutoScroll = true;
            this.flpKategoriler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(43)))), ((int)(((byte)(49)))));
            this.flpKategoriler.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.flpKategoriler.Font = new System.Drawing.Font("Georgia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.flpKategoriler.Location = new System.Drawing.Point(3, 72);
            this.flpKategoriler.Name = "flpKategoriler";
            this.flpKategoriler.Size = new System.Drawing.Size(294, 260);
            this.flpKategoriler.TabIndex = 4;
            // 
            // flpUrunler
            // 
            this.flpUrunler.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flpUrunler.AutoScroll = true;
            this.flpUrunler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(43)))), ((int)(((byte)(49)))));
            this.flpUrunler.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.flpUrunler.Font = new System.Drawing.Font("Georgia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.flpUrunler.Location = new System.Drawing.Point(297, 72);
            this.flpUrunler.Name = "flpUrunler";
            this.flpUrunler.Size = new System.Drawing.Size(503, 260);
            this.flpUrunler.TabIndex = 4;
            // 
            // FrmSiparis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(43)))), ((int)(((byte)(49)))));
            this.ClientSize = new System.Drawing.Size(800, 569);
            this.Controls.Add(this.flpUrunler);
            this.Controls.Add(this.flpKategoriler);
            this.Controls.Add(this.pnlSepet);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmSiparis";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sipariş Alma";
            this.Load += new System.EventHandler(this.FrmSiparis_Load_1);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlSepet.ResumeLayout(false);
            this.pnlSepet.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlSepet;
        private System.Windows.Forms.Button btnSiparisGonder;
        private System.Windows.Forms.ListBox lstSepet;
        private System.Windows.Forms.Label lblToplam;
        private System.Windows.Forms.Label lblSepetBaslik;
        private System.Windows.Forms.FlowLayoutPanel flpKategoriler;
        private System.Windows.Forms.FlowLayoutPanel flpUrunler;
        private System.Windows.Forms.Button btnUrunSil;
        private System.Windows.Forms.Button btnAdetArtir;
        private System.Windows.Forms.Button btnAdetAzalt;
        private System.Windows.Forms.TextBox txtSiparisNotu;
    }
}