namespace RestoranGarsonApp
{
    partial class FrmAktifSiparisler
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAktifSiparisler));
            this.flpAktifSiparisler = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // flpAktifSiparisler
            // 
            this.flpAktifSiparisler.AutoScroll = true;
            this.flpAktifSiparisler.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.flpAktifSiparisler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpAktifSiparisler.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpAktifSiparisler.Location = new System.Drawing.Point(0, 0);
            this.flpAktifSiparisler.Name = "flpAktifSiparisler";
            this.flpAktifSiparisler.Padding = new System.Windows.Forms.Padding(20);
            this.flpAktifSiparisler.Size = new System.Drawing.Size(1000, 600);
            this.flpAktifSiparisler.TabIndex = 0;
            this.flpAktifSiparisler.WrapContents = false;
            // 
            // FrmAktifSiparisler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.flpAktifSiparisler);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmAktifSiparisler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Aktif Siparişler";
            this.Load += new System.EventHandler(this.FrmAktifSiparisler_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel
            flpAktifSiparisler;
    }
}