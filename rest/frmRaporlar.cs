using DevExpress.DataProcessing.InMemoryDataProcessor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace rest
{
    public partial class frmRaporlar : Form
    {
        public frmRaporlar()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Çıkmak İstediğinize Emin Misiniz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            frmMenu frm = new frmMenu();
            this.Close();
            frm.Show();
        }

        private void btnAnaYemekler_Click(object sender, EventArgs e)
        {
            İstatistik("Ana Yemekler Grafiği", 1, Color.Red);
        }

        private void BtnIcecekler_Click(object sender, EventArgs e)
        {
            İstatistik("İçecekeler Grafiği", 7, Color.Orange);
        }
        private void İstatistik(string gfName, int KatId, Color renk)
        {
            chRapor.Palette = ChartColorPalette.None;
            chRapor.Series[0].EmptyPointStyle.Color = Color.Transparent;
            chRapor.Series[0].Color = renk;
            cUrunler u = new cUrunler();
            lvİstatistik.Items.Clear();
            u.urunleriListeleIstatistiklereGoreUrunId(lvİstatistik, dtBaslangic, dtBitis, KatId);
            gbİstatistik.Text = gfName;
            if (lvİstatistik.Items.Count > 0)
            {
                chRapor.Series["Satislar"].Points.Clear();
                for (int i = 0; i < lvİstatistik.Items.Count; i++)
                {
                    chRapor.Series["Satislar"].Points.AddXY(lvİstatistik.Items[i].SubItems[0].Text, lvİstatistik.Items[i].SubItems[1].Text);

                }
            }
            else
            {
                MessageBox.Show("Gösterilecek İstatistik Yok, Başka Bir Zaman Dilimi Seçiniz.");
            }
        }

        private void btnTatlilar_Click(object sender, EventArgs e)
        {
            İstatistik("Tatlılar Grafiği", 6, Color.Brown);
        }

        private void btnSalata_Click(object sender, EventArgs e)
        {
            İstatistik("Salatalar Grafiği", 5, Color.Green);
        }

        private void btnFastFood_Click(object sender, EventArgs e)
        {
            İstatistik("FastFoodlar Grafiği", 8, Color.Gray);
        }

        private void btnCorba_Click(object sender, EventArgs e)
        {
            İstatistik("Çorbalar Grafiği", 2, Color.Blue);
        }

        private void btnMakarna_Click(object sender, EventArgs e)
        {
            İstatistik("Makarnalar Grafiği", 4, Color.Yellow);
        }

        private void btnAraSicak_Click(object sender, EventArgs e)
        {
            İstatistik("Ara Sıcaklar Grafiği", 3, Color.DarkOrchid);
        }

        private void btnZraporu_Click(object sender, EventArgs e)
        {
            chRapor.Palette = ChartColorPalette.None;
            chRapor.Series[0].EmptyPointStyle.Color = Color.Transparent;
            chRapor.Series[0].Color = Color.Violet;
            cUrunler u = new cUrunler();
            lvİstatistik.Items.Clear();
            u.urunleriListeleIstatistiklereGore(lvİstatistik, dtBaslangic, dtBitis);
            gbİstatistik.Text = "TÜM ÜRÜNLER";
            if (lvİstatistik.Items.Count > 0)
            {
                chRapor.Series["Satislar"].Points.Clear();
                for (int i = 0; i < lvİstatistik.Items.Count; i++)
                {
                    chRapor.Series["Satislar"].Points.AddXY(lvİstatistik.Items[i].SubItems[0].Text, lvİstatistik.Items[i].SubItems[1].Text);

                }
            }
            else
            {
                MessageBox.Show("Gösterilecek İstatistik Yok, Başka Bir Zaman Dilimi Seçiniz.");
            }
        }
    }
}
