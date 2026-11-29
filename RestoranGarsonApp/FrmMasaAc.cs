using System;
using System.Windows.Forms;

namespace RestoranGarsonApp
{
    public partial class FrmMasaAc : Form
    {
        private int masaId;
        private string masaNo;

        public int MusteriSayisi { get; private set; }

        public FrmMasaAc(int masaId, string masaNo)
        {
            InitializeComponent();

            this.masaId = masaId;
            this.masaNo = masaNo;

            // Eventleri koddan bağlıyoruz.
            btnOnayla.Click += BtnOnayla_Click;
            btnIptal.Click += BtnIptal_Click;

            this.Load += FrmMasaAc_Load;
        }

        private void FrmMasaAc_Load(object sender, EventArgs e)
        {
            lblMasa.Text = "MASA " + masaNo;
            lblMusteri.Text = "MÜŞTERİ SAYISI";

            nudMusteri.Minimum = 1;
            nudMusteri.Maximum = 20;
            nudMusteri.Value = 2;
        }

        private void BtnOnayla_Click(object sender, EventArgs e)
        {
            MusteriSayisi =
                Convert.ToInt32(nudMusteri.Value);

            DialogResult = DialogResult.OK;

            Close();
        }

        private void BtnIptal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;

            Close();
        }
    }
}