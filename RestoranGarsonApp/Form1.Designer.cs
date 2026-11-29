namespace RestoranGarsonApp
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Kullaniciadilbl = new System.Windows.Forms.Label();
            this.Sifrelbl = new System.Windows.Forms.Label();
            this.KullaniciAdiTxt = new System.Windows.Forms.TextBox();
            this.SifreTxt = new System.Windows.Forms.TextBox();
            this.GirisBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(55)))), ((int)(((byte)(61)))));
            this.label1.Font = new System.Drawing.Font("Georgia", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.label1.Location = new System.Drawing.Point(118, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "MAISON DORÉ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(101, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(212, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = " GARSON UYGULAMASI ";
            // 
            // Kullaniciadilbl
            // 
            this.Kullaniciadilbl.AutoSize = true;
            this.Kullaniciadilbl.Font = new System.Drawing.Font("Georgia", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Kullaniciadilbl.ForeColor = System.Drawing.Color.White;
            this.Kullaniciadilbl.Location = new System.Drawing.Point(59, 145);
            this.Kullaniciadilbl.Name = "Kullaniciadilbl";
            this.Kullaniciadilbl.Size = new System.Drawing.Size(129, 18);
            this.Kullaniciadilbl.TabIndex = 2;
            this.Kullaniciadilbl.Text = "Kullanıcı Adı :";
            // 
            // Sifrelbl
            // 
            this.Sifrelbl.AutoSize = true;
            this.Sifrelbl.Font = new System.Drawing.Font("Georgia", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Sifrelbl.ForeColor = System.Drawing.Color.White;
            this.Sifrelbl.Location = new System.Drawing.Point(130, 193);
            this.Sifrelbl.Name = "Sifrelbl";
            this.Sifrelbl.Size = new System.Drawing.Size(58, 18);
            this.Sifrelbl.TabIndex = 3;
            this.Sifrelbl.Text = "Şifre :";
            // 
            // KullaniciAdiTxt
            // 
            this.KullaniciAdiTxt.Font = new System.Drawing.Font("Georgia", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.KullaniciAdiTxt.Location = new System.Drawing.Point(204, 141);
            this.KullaniciAdiTxt.Name = "KullaniciAdiTxt";
            this.KullaniciAdiTxt.Size = new System.Drawing.Size(179, 22);
            this.KullaniciAdiTxt.TabIndex = 1;
            // 
            // SifreTxt
            // 
            this.SifreTxt.Font = new System.Drawing.Font("Georgia", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.SifreTxt.Location = new System.Drawing.Point(204, 189);
            this.SifreTxt.Name = "SifreTxt";
            this.SifreTxt.PasswordChar = '*';
            this.SifreTxt.Size = new System.Drawing.Size(179, 22);
            this.SifreTxt.TabIndex = 2;
            this.SifreTxt.Tag = "";
            // 
            // GirisBtn
            // 
            this.GirisBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.GirisBtn.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.GirisBtn.ForeColor = System.Drawing.Color.White;
            this.GirisBtn.Location = new System.Drawing.Point(143, 240);
            this.GirisBtn.Margin = new System.Windows.Forms.Padding(2);
            this.GirisBtn.Name = "GirisBtn";
            this.GirisBtn.Size = new System.Drawing.Size(125, 40);
            this.GirisBtn.TabIndex = 4;
            this.GirisBtn.Text = "Giriş Yap";
            this.GirisBtn.UseVisualStyleBackColor = false;
            this.GirisBtn.Click += new System.EventHandler(this.GirisBtn_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(43)))), ((int)(((byte)(49)))));
            this.ClientSize = new System.Drawing.Size(416, 326);
            this.Controls.Add(this.GirisBtn);
            this.Controls.Add(this.SifreTxt);
            this.Controls.Add(this.KullaniciAdiTxt);
            this.Controls.Add(this.Sifrelbl);
            this.Controls.Add(this.Kullaniciadilbl);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Adimn Giriş";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label Kullaniciadilbl;
        private System.Windows.Forms.Label Sifrelbl;
        private System.Windows.Forms.TextBox KullaniciAdiTxt;
        private System.Windows.Forms.TextBox SifreTxt;
        private System.Windows.Forms.Button GirisBtn;
    }
}

