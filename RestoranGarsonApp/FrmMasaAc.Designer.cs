namespace RestoranGarsonApp
{
    partial class FrmMasaAc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMasaAc));
            this.lblMasa = new System.Windows.Forms.Label();
            this.lblMusteri = new System.Windows.Forms.Label();
            this.nudMusteri = new System.Windows.Forms.NumericUpDown();
            this.btnOnayla = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudMusteri)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMasa
            // 
            this.lblMasa.AutoSize = true;
            this.lblMasa.Font = new System.Drawing.Font("Georgia", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMasa.ForeColor = System.Drawing.Color.White;
            this.lblMasa.Location = new System.Drawing.Point(114, 43);
            this.lblMasa.Name = "lblMasa";
            this.lblMasa.Size = new System.Drawing.Size(108, 25);
            this.lblMasa.TabIndex = 0;
            this.lblMasa.Text = "Masa No";
            // 
            // lblMusteri
            // 
            this.lblMusteri.AutoSize = true;
            this.lblMusteri.Font = new System.Drawing.Font("Georgia", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMusteri.ForeColor = System.Drawing.Color.White;
            this.lblMusteri.Location = new System.Drawing.Point(84, 75);
            this.lblMusteri.Name = "lblMusteri";
            this.lblMusteri.Size = new System.Drawing.Size(173, 25);
            this.lblMusteri.TabIndex = 0;
            this.lblMusteri.Text = "Müşteri Sayısı";
            // 
            // nudMusteri
            // 
            this.nudMusteri.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nudMusteri.Location = new System.Drawing.Point(80, 130);
            this.nudMusteri.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nudMusteri.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudMusteri.Name = "nudMusteri";
            this.nudMusteri.Size = new System.Drawing.Size(177, 28);
            this.nudMusteri.TabIndex = 1;
            this.nudMusteri.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudMusteri.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnOnayla
            // 
            this.btnOnayla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnOnayla.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOnayla.ForeColor = System.Drawing.Color.White;
            this.btnOnayla.Location = new System.Drawing.Point(50, 192);
            this.btnOnayla.Name = "btnOnayla";
            this.btnOnayla.Size = new System.Drawing.Size(114, 46);
            this.btnOnayla.TabIndex = 2;
            this.btnOnayla.Text = "MASAYI AÇ";
            this.btnOnayla.UseVisualStyleBackColor = false;
            // 
            // btnIptal
            // 
            this.btnIptal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnIptal.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIptal.ForeColor = System.Drawing.Color.White;
            this.btnIptal.Location = new System.Drawing.Point(170, 192);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(115, 46);
            this.btnIptal.TabIndex = 3;
            this.btnIptal.Text = "İPTAL";
            this.btnIptal.UseVisualStyleBackColor = false;
            // 
            // FrmMasaAc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(43)))), ((int)(((byte)(49)))));
            this.ClientSize = new System.Drawing.Size(332, 284);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnOnayla);
            this.Controls.Add(this.nudMusteri);
            this.Controls.Add(this.lblMusteri);
            this.Controls.Add(this.lblMasa);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmMasaAc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Masa Açma";
            this.Load += new System.EventHandler(this.FrmMasaAc_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudMusteri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMasa;
        private System.Windows.Forms.Label lblMusteri;
        private System.Windows.Forms.NumericUpDown nudMusteri;
        private System.Windows.Forms.Button btnOnayla;
        private System.Windows.Forms.Button btnIptal;
    }
}