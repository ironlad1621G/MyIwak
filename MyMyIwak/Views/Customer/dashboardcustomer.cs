using System;
using System.Drawing;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Customer
{
    public partial class dashboardcustomer : Form
    {
        public dashboardcustomer()
        {
            InitializeComponent();
            PasangKlikIkan();
        }

        private void PasangKlikIkan()
        {
            var katalog = AppServices.Ikan.Katalog();
            Panel[] panels = { panel4, panel5, panel6 };
            Label[] labels = { label1, label3, label2 };

            for (int i = 0; i < panels.Length; i++)
            {
                if (i < katalog.Count)
                {
                    Ikan ikan = katalog[i];
                    Image? foto = panels[i].BackgroundImage;
                    labels[i].Text = ikan.Jenis;

                    SiapkanKlik(
                        new Control[] { panels[i], labels[i] },
                        () => BukaDetail(ikan, foto));
                }
                else
                {
                    panels[i].Visible = false;
                    labels[i].Visible = false;
                }
            }
        }

        private void SiapkanKlik(Control[] kontrol, Action aksi)
        {
            foreach (var c in kontrol)
            {
                c.Cursor = Cursors.Hand;
                c.Click += (s, e) => aksi();
            }
        }

        private void BukaDetail(Ikan ikan, Image? foto)
        {
            var detail = new DetailProduk(
                ikan.Id_ikan,
                ikan.Jenis,
                (int)ikan.Harga,
                ikan.Umur_bulan + " bulan",
                ikan.Stok,
                ikan.Deskripsi,
                foto);
            detail.FormClosed += (s, e) => this.Show();
            detail.Show();
            this.Hide();
        }
    }
}