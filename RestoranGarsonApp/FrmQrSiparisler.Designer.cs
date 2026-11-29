namespace RestoranGarsonApp
{
    partial class FrmQrSiparisler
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmQrSiparisler));
            this.flpQrSiparisler = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // flpQrSiparisler
            // 
            this.flpQrSiparisler.AutoScroll = true;
            this.flpQrSiparisler.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.flpQrSiparisler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpQrSiparisler.Location = new System.Drawing.Point(0, 0);
            this.flpQrSiparisler.Name = "flpQrSiparisler";
            this.flpQrSiparisler.Padding = new System.Windows.Forms.Padding(20);
            this.flpQrSiparisler.Size = new System.Drawing.Size(800, 450);
            this.flpQrSiparisler.TabIndex = 0;
            // 
            // FrmQrSiparisler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.flpQrSiparisler);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmQrSiparisler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " QR Siparişleri";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpQrSiparisler;
    }
}