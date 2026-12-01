using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Customer
{
    public partial class Keranjang : Form
    {
        private readonly CultureInfo id = new CultureInfo("id-ID");
        private List<Models.Keranjang> daftar = new();
        private List<Layananpengiriman> layanan = new();

        public Keranjang()
        {
            InitializeComponent();
            btnTambah1.Click += (s, e) => UbahQty(0, 1);
            btnKurang1.Click += (s, e) => UbahQty(0, -1);
            btnTambah2.Click += (s, e) => UbahQty(1, 1);
            btnKurang2.Click += (s, e) => UbahQty(1, -1);
            chkPilih2.CheckedChanged += (s, e) => HitungTotal();
            btnCheckout.Enabled = true;
            btnCheckout.Click += btnCheckout_Click;

            MuatLayanan();
            MuatKeranjang();
        }

        private void MuatLayanan()
        {
            layanan = AppServices.Keranjang.DaftarLayananKirim();
            cmbLayananPengiriman.Items.Clear();
            foreach (var l in layanan)
            {
                cmbLayananPengiriman.Items.Add(
                    l.NamaLayanan + " (Rp " + l.Ongkir.ToString("N0", id) + ")");
            }
            if (cmbLayananPengiriman.Items.Count > 0)
                cmbLayananPengiriman.SelectedIndex = 0;
        }

        private void MuatKeranjang()
        {
            if (AppServices.Auth.AkunLogin is not Models.Customer cust)
                return;

            daftar = AppServices.Keranjang.IsiKeranjang(cust);

            TampilItem(0, panel1, chkPilih1, lblNamaIkan1, lblHarga1, lblJumlah1);
            TampilItem(1, panel2, chkPilih2, lblNamaIkan2, lblHarga2, lblJumlah2);

            HitungTotal();
        }

        private void TampilItem(
            int idx, Panel pnl, CheckBox chk,
            Label lblNama, Label lblHrg, Label lblJml)
        {
            if (idx >= daftar.Count)
            {
                pnl.Visible = false;
                chk.Checked = false;
                return;
            }

            pnl.Visible = true;
            var item = daftar[idx];
            var ikan = AppServices.IkanRepo.AmbilById(item.Id_ikan);
            lblNama.Text = ikan?.Jenis ?? "Ikan";
            lblHrg.Text = "Rp " + (ikan?.Harga ?? 0).ToString("N0", id);
            lblJml.Text = item.Jumlah.ToString();
            chk.Checked = true;
        }

        private void UbahQty(int idx, int delta)
        {
            if (idx >= daftar.Count)
                return;
            if (AppServices.Auth.AkunLogin is not Models.Customer cust)
                return;

            var item = daftar[idx];
            int baru = item.Jumlah + delta;
            try
            {
                if (baru <= 0)
                    AppServices.Keranjang.HapusDariKeranjang(cust, item.Id_keranjang);
                else
                    AppServices.Keranjang.UbahJumlah(cust, item.Id_keranjang, baru);
                MuatKeranjang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Info");
            }
        }

        private void HitungTotal()
        {
            long sub = 0;
            CheckBox[] chks = { chkPilih1, chkPilih2 };

            for (int i = 0; i < daftar.Count && i < 2; i++)
            {
                if (!chks[i].Checked)
                    continue;
                sub += AppServices.Keranjang.HitungSubtotal(daftar[i]);
            }

            long ongkir = 0;
            int sel = cmbLayananPengiriman.SelectedIndex;
            if (sub > 0 && sel >= 0 && sel < layanan.Count)
                ongkir = layanan[sel].Ongkir;

            lblNilaiTotal.Text = "Rp " + (sub + ongkir).ToString("N0", id);
        }

        private void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (AppServices.Auth.AkunLogin is not Models.Customer cust)
                return;

            var items = new List<ItemCheckout>();
            var terbeli = new List<Models.Keranjang>();
            CheckBox[] chks = { chkPilih1, chkPilih2 };

            for (int i = 0; i < daftar.Count && i < 2; i++)
            {
                if (!chks[i].Checked)
                    continue;
                var k = daftar[i];
                var ikan = AppServices.IkanRepo.AmbilById(k.Id_ikan);
                if (ikan == null) continue;

                items.Add(new ItemCheckout
                {
                    IdIkan = ikan.Id_ikan,
                    Nama = ikan.Jenis,
                    Harga = (int)ikan.Harga,
                    Jumlah = k.Jumlah
                });
                terbeli.Add(k);
            }

            if (items.Count == 0)
            {
                MessageBox.Show("Pilih minimal 1 ikan dulu.");
                return;
            }

            int sel = cmbLayananPengiriman.SelectedIndex;
            int ongkirPilih = (sel >= 0 && sel < layanan.Count) ? (int)layanan[sel].Ongkir : 20000;
            int idLay = (sel >= 0 && sel < layanan.Count) ? layanan[sel].IdLayanan : 1;

            using var co = new Checkout(items, ongkirPilih, idLay);
            if (co.ShowDialog(this) == DialogResult.OK)
            {
                foreach (var k in terbeli)
                    AppServices.Keranjang.HapusDariKeranjang(cust, k.Id_keranjang);
                MuatKeranjang();
            }
        }

        private void chkPilih1_CheckedChanged(object sender, EventArgs e) => HitungTotal();
        private void cmbLayananPengiriman_SelectedIndexChanged(object sender, EventArgs e) => HitungTotal();
        private void label1_Click(object sender, EventArgs e) { }
        private void lblNamaIkan1_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void lblJumlah1_Click(object sender, EventArgs e) { }
        private void btnKurang1_Click(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void lblNilaiTotal_Click(object sender, EventArgs e) { }
    }
}