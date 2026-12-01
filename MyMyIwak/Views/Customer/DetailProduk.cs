using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Customer
{
    public partial class DetailProduk : Form
    {
        private int idIkan = 0;
        private int stok = 10;
        private int jumlah = 1;
        private int harga = 0;

        public DetailProduk()
        {
            InitializeComponent();
        }

        public DetailProduk(
            int idIkan, string nama, int harga,
            string umur, int stok,
            string deskripsi, Image? foto)
            : this()
        {
            this.idIkan = idIkan;
            this.stok = stok;
            this.harga = harga;

            lblNama.Text = nama;
            lblHarga.Text = "Rp" + harga.ToString("N0", new CultureInfo("id-ID"));
            lblUmur.Text = ": " + umur;
            lblStok.Text = ": " + stok;
            lblDesk.Text = ": " + deskripsi;

            if (foto != null)
            {
                pnlFoto.BackgroundImage = foto;
                pnlFoto.Controls.Clear();
            }
        }

        private void lblKembali_Click(object sender, EventArgs e) => Close();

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

        private void btnKeranjang_Click(object sender, EventArgs e)
        {
            var pilih = MessageBox.Show(
                "Yes = Tambah ke Keranjang\n" +
                "No = Langsung Checkout",
                "Pilih Aksi",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (pilih == DialogResult.Yes)
            {
                if (AppServices.Auth.AkunLogin is not Models.Customer cust)
                    return;
                try
                {
                    AppServices.Keranjang.TambahKeKeranjang(cust, idIkan, jumlah);
                    MessageBox.Show("Berhasil masuk keranjang!", "Berhasil");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Gagal");
                }
            }
            else if (pilih == DialogResult.No)
            {
                var items = new List<ItemCheckout>
                {
                    new ItemCheckout
                    {
                        IdIkan = idIkan,
                        Nama = lblNama.Text,
                        Harga = harga,
                        Jumlah = jumlah
                    }
                };
                using var co = new Checkout(items);
                co.ShowDialog(this);
            }
        }
    }
}