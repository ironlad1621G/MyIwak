using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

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
            // Ikan 1: Cupang Biru
            SiapkanKlik(new Control[] { panel4, label1 }, () =>
                BukaDetail("Ikan Cupang Biru", 25000, "3 bulan", 10,
                           "Nanti dah isi deskripsinya", panel4.BackgroundImage));

            // Ikan 2: Cupang Hijau
            SiapkanKlik(new Control[] { panel5, label3 }, () =>
                BukaDetail("Ikan Cupang Hijau", 35000, "3 bulan", 8,
                           "Nanti dah isi deskripsinya", panel5.BackgroundImage));

            // Ikan 3: Cupang Orange
            SiapkanKlik(new Control[] { panel6, label2 }, () =>
                BukaDetail("Ikan Cupang Orange", 45000, "4 bulan", 5,
                           "Nanti dah isi deskripsinya", panel6.BackgroundImage));
        }

        private void SiapkanKlik(Control[] kontrol, Action aksi)
        {
            foreach (var c in kontrol)
            {
                c.Cursor = Cursors.Hand;
                c.Click += (s, e) => aksi();
            }
        }

        private void BukaDetail(string nama, int harga, string umur, int stok, string deskripsi, Image foto)
        {
            var detail = new DetailProduk(nama, harga, umur, stok, deskripsi, foto);
            detail.FormClosed += (s, e) => this.Show(); // dashboard muncul lagi saat detail ditutup
            detail.Show();
            this.Hide();
        }
    }
}