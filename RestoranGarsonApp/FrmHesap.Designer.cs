namespace RestoranGarsonApp
{
    partial class FrmHesap
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">
        /// true if managed resources should be disposed; otherwise, false.
        /// </param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmHesap));
            this.flpHesaplar = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // flpHesaplar
            // 
            this.flpHesaplar.AutoScroll = true;
            this.flpHesaplar.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.flpHesaplar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpHesaplar.Location = new System.Drawing.Point(0, 0);
            this.flpHesaplar.Name = "flpHesaplar";
            this.flpHesaplar.Padding = new System.Windows.Forms.Padding(20);
            this.flpHesaplar.Size = new System.Drawing.Size(800, 450);
            this.flpHesaplar.TabIndex = 0;
            // 
            // FrmHesap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.flpHesaplar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmHesap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hesap ";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel
            flpHesaplar;
    }
}