using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace MyMyIwak.Views.Customer
{
    // Data satu barang yang dibeli
    public class ItemCheckout
    {
        public string Nama { get; set; } = "";
        public int Harga { get; set; }
        public int Jumlah { get; set; }
    }

    public partial class Checkout : Form
    {
        private const int Ongkir = 15000;
        private static readonly CultureInfo Id = new CultureInfo("id-ID");

        private List<ItemCheckout> items = new List<ItemCheckout>();
        private int subtotal = 0;

        // Dibutuhkan agar Designer bisa membuka form ini
        public Checkout()
        {
            InitializeComponent();
        }

        public Checkout(List<ItemCheckout> items) : this()
        {
            this.items = items;
            IsiPesanan();
        }

        private string Rp(int nilai)
        {
            return "Rp " + nilai.ToString("N0", Id);
        }

        private void IsiPesanan()
        {
            dgvItem.Rows.Clear();
            subtotal = 0;

            foreach (var it in items)
            {
                int sub = it.Harga * it.Jumlah;
                subtotal += sub;
                dgvItem.Rows.Add(it.Nama, Rp(it.Harga), it.Jumlah, Rp(sub));
            }

            lblSub.Text = Rp(subtotal);
            lblOng.Text = Rp(Ongkir);
            lblTotal.Text = Rp(subtotal + Ongkir);
        }

        private void lblKembali_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cmbMetode_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbMetode.SelectedIndex)
            {
                case 0:
                    lblInfoBayar.Text = "Transfer ke BCA 1234567890 a.n. MyMyIwak.";
                    break;
                case 1:
                    lblInfoBayar.Text = "Transfer ke BRI 0987654321 a.n. MyMyIwak.";
                    break;
                case 2:
                    lblInfoBayar.Text = "Scan kode QRIS setelah menekan Bayar Sekarang.";
                    break;
                case 3:
                    lblInfoBayar.Text = "Bayar tunai ke kurir saat pesanan sampai.";
                    break;
            }
        }

        private void btnBayar_Click(object sender, EventArgs e)
        {
            if (items.Count == 0)
            {
                MessageBox.Show("Tidak ada barang yang dibeli.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("Nama penerima wajib diisi.");
                txtNama.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtHp.Text))
            {
                MessageBox.Show("No. HP wajib diisi.");
                txtHp.Focus();
                return;
            }
            foreach (char c in txtHp.Text.Trim())
            {
                if (!char.IsDigit(c) && c != '+')
                {
                    MessageBox.Show("No. HP hanya boleh berisi angka.");
                    txtHp.Focus();
                    return;
                }
            }
            if (string.IsNullOrWhiteSpace(txtAlamat.Text))
            {
                MessageBox.Show("Alamat pengiriman wajib diisi.");
                txtAlamat.Focus();
                return;
            }
            if (cmbMetode.SelectedIndex < 0)
            {
                MessageBox.Show("Pilih metode pembayaran terlebih dahulu.");
                cmbMetode.Focus();
                return;
            }

            var konfirmasi = MessageBox.Show(
                "Total pembayaran " + Rp(subtotal + Ongkir) + " via " + cmbMetode.Text + ".\nLanjutkan?",
                "Konfirmasi Pembayaran",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi != DialogResult.Yes) return;

            // TODO: simpan transaksi ke database
            // (ID transaksi, customer, tanggal, items, alamat, metode, total, status "Menunggu")

            MessageBox.Show("Pesanan berhasil dibuat. Silakan selesaikan pembayaran.",
                "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}