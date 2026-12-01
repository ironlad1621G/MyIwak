using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MyMyIwak.Views.Customer
{
    public partial class DetailProduk : Form
    {
        private int stok = 10;
        private int jumlah = 1;
        private int harga = 0;   // <-- PERUBAHAN 1: tambah baris ini

        // Dibutuhkan agar Designer bisa membuka form ini
        public DetailProduk()
        {
            InitializeComponent();
        }

        public DetailProduk(string nama, int harga, string umur, int stok, string deskripsi, Image foto)
            : this()
        {
            this.stok = stok;
            this.harga = harga;  // <-- PERUBAHAN 2: tambah baris ini

            lblNama.Text = nama;
            lblHarga.Text = "Rp" + harga.ToString("N0", new System.Globalization.CultureInfo("id-ID"));
            lblUmur.Text = ": " + umur;
            lblStok.Text = ": " + stok;
            lblDesk.Text = ": " + deskripsi;

            if (foto != null)
            {
                pnlFoto.BackgroundImage = foto;
                pnlFoto.Controls.Clear(); // sembunyikan tulisan "Foto Ikan"
            }
        }

        private void lblKembali_Click(object sender, EventArgs e)
        {
            Close(); // kembali ke dashboard
        }

        private void btnMin_Click(object sender, EventArgs e)
        {
            if (jumlah > 1)
            {
                jumlah--;
                lblQty.Text = jumlah.ToString();
            }
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            if (jumlah < stok)
            {
                jumlah++;
                lblQty.Text = jumlah.ToString();
            }
            else
            {
                MessageBox.Show("Stok hanya tersedia " + stok);
            }
        }

        // PERUBAHAN 3: isi tombol ini diganti, sekarang membuka Checkout
        private void btnKeranjang_Click(object sender, EventArgs e)
        {
            var items = new List<ItemCheckout>
            {
                new ItemCheckout { Nama = lblNama.Text, Harga = harga, Jumlah = jumlah }
            };

            var checkout = new Checkout(items);
            checkout.ShowDialog(this);
        }
    }
}