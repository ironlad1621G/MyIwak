using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Customer
{
    public partial class dashboardcustomer : Form
    {
        private readonly CultureInfo id = new CultureInfo("id-ID");

        public dashboardcustomer()
        {
            InitializeComponent();
            PasangKlikIkan();
        }

        private void PasangKlikIkan()
        {
            var katalog = AppServices.Ikan.Katalog();
            Panel[] kartu = { panel1, panel2, panel3 };
            Panel[] fotoPnl = { panel4, panel5, panel6 };
            Label[] namaLbl = { label1, label3, label2 };
            Label[] hargaLbl = { label4, label5, label6 };
            Button[] btnKrg =
            {
                btnTambahKeranjang1,
                btnTambahKeranjang2,
                btnTambahKeranjang3
            };
            Button[] btnDet =
            {
                btnDetail1,
                btnDetail2,
                btnDetail3
            };

            for (int i = 0; i < kartu.Length; i++)
            {
                if (i < katalog.Count)
                {
                    Ikan ikan = katalog[i];
                    Image? foto = fotoPnl[i].BackgroundImage;

                    kartu[i].Visible = true;
                    namaLbl[i].Text = ikan.Jenis;
                    hargaLbl[i].Text = "Rp. " + ikan.Harga.ToString("N0", id);

                    btnDet[i].Enabled = true;
                    btnDet[i].Click += (s, e) => BukaDetail(ikan, foto);

                    btnKrg[i].Enabled = true;
                    btnKrg[i].Click += (s, e) => TambahKeranjang(ikan);

                    SiapkanKlik(
                        new Control[] { fotoPnl[i], namaLbl[i] },
                        () => BukaDetail(ikan, foto));
                }
                else
                {
                    kartu[i].Visible = false;
                }
            }
        }

        private void TambahKeranjang(Ikan ikan)
        {
            if (AppServices.Auth.AkunLogin is not Models.Customer cust)
                return;

            try
            {
                AppServices.Keranjang.TambahKeKeranjang(cust, ikan.Id_ikan, 1);
                MessageBox.Show(
                    ikan.Jenis + " ditambahkan ke keranjang!",
                    "Berhasil");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal");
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
            using var detail = new DetailProduk(
                ikan.Id_ikan,
                ikan.Jenis,
                (int)ikan.Harga,
                ikan.Umur_bulan + " bulan",
                ikan.Stok,
                ikan.Deskripsi,
                foto);
            detail.ShowDialog(this);
        }
    }
}