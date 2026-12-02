using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Customer
{
    public partial class Keranjang : Form
    {
        private readonly CultureInfo id = new CultureInfo("id-ID");
        private readonly ComponentResourceManager resDash = new ComponentResourceManager(typeof(dashboardcustomer));
        private readonly HashSet<int> tidakDipilih = new();
        private List<Models.Keranjang> daftar = new();
        private List<Layananpengiriman> layanan = new();
        private FlowLayoutPanel pnlDinamis = null!;

        public Keranjang()
        {
            InitializeComponent();
            Text = "MyIwak - Keranjang";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);

            panel1.Visible = false;
            panel2.Visible = false;

            pnlDinamis = new FlowLayoutPanel
            {
                Location = new Point(569, 165),
                Size = new Size(1305, 470),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent
            };
            Controls.Add(pnlDinamis);
            pnlRingkasan.Location = new Point(569, 655);

            btnCheckout.Enabled = true;
            btnCheckout.BackColor = Color.FromArgb(196, 66, 12);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.Click += btnCheckout_Click;

            Activated += (s, e) => MuatKeranjang();
            MuatLayanan();
            MuatKeranjang();
        }

        private Image? AmbilFotoIkan(int idIkan)
        {
            int mod = ((idIkan - 1) % 3) + 1;
            string key = mod == 2
                ? "panel5.BackgroundImage"
                : mod == 3
                    ? "panel6.BackgroundImage"
                    : "panel4.BackgroundImage";
            return resDash.GetObject(key) as Image;
        }

        private void MuatLayanan()
        {
            layanan = AppServices.Keranjang.DaftarLayananKirim();
            cmbLayananPengiriman.Items.Clear();
            foreach (var l in layanan)
            {
                string teks = l.NamaLayanan
                    + " - Rp "
                    + l.Ongkir.ToString("N0", id)
                    + " (" + l.Estimasi + ")";
                cmbLayananPengiriman.Items.Add(teks);
            }
            if (cmbLayananPengiriman.Items.Count > 0)
                cmbLayananPengiriman.SelectedIndex = 0;
        }

        private void MuatKeranjang()
        {
            pnlDinamis.Controls.Clear();
            if (AppServices.Auth.AkunLogin is not Models.Customer cust)
            {
                lblNilaiTotal.Text = "Rp 0";
                return;
            }

            daftar = AppServices.Keranjang.IsiKeranjang(cust);
            if (daftar.Count == 0)
            {
                pnlDinamis.Controls.Add(new Label
                {
                    Text = "Keranjang masih kosong. "
                        + "Yuk pilih ikan di Dashboard!",
                    Font = new Font("Segoe UI", 14F, FontStyle.Italic),
                    ForeColor = Color.DimGray,
                    AutoSize = true,
                    Margin = new Padding(12, 24, 12, 12)
                });
                HitungTotal();
                return;
            }

            foreach (var item in daftar)
            {
                var ikan = AppServices.IkanRepo.AmbilById(item.Id_ikan);
                if (ikan == null || !ikan.Is_active)
                    continue;
                pnlDinamis.Controls.Add(BuatKartu(cust, item, ikan));
            }

            HitungTotal();
        }

        private Panel BuatKartu(
            Models.Customer cust,
            Models.Keranjang item,
            Ikan ikan)
        {
            var kartu = new Panel
            {
                Size = new Size(1270, 115),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 12)
            };

            bool pilih = !tidakDipilih.Contains(item.Id_keranjang);
            var chk = new CheckBox
            {
                Appearance = Appearance.Button,
                Size = new Size(34, 34),
                Location = new Point(28, 40),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Checked = pilih
            };
            chk.FlatAppearance.BorderSize = 0;

            void SegarkanChk()
            {
                var biru = Color.FromArgb(21, 90, 158);
                chk.Text = chk.Checked ? "✓" : "";
                chk.BackColor = chk.Checked ? biru : Color.Gainsboro;
                chk.FlatAppearance.CheckedBackColor = biru;
            }

            SegarkanChk();
            chk.CheckedChanged += (s, e) =>
            {
                if (chk.Checked)
                    tidakDipilih.Remove(item.Id_keranjang);
                else
                    tidakDipilih.Add(item.Id_keranjang);
                SegarkanChk();
                HitungTotal();
            };

            var pic = new Panel
            {
                Location = new Point(90, 14),
                Size = new Size(120, 86),
                BackgroundImage = AmbilFotoIkan(ikan.Id_ikan),
                BackgroundImageLayout = ImageLayout.Stretch,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblNama = new Label
            {
                Text = ikan.Jenis,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Location = new Point(235, 16),
                AutoSize = true
            };

            var lblHrg = new Label
            {
                Text = "Rp "
                    + ikan.Harga.ToString("N0", id)
                    + "   (Stok: " + ikan.Stok + ")",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.DarkOrange,
                Location = new Point(238, 60),
                AutoSize = true
            };

            var pnlQty = new Panel
            {
                Location = new Point(930, 24),
                Size = new Size(175, 64),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            var btnMin = new Button
            {
                Text = "-",
                Location = new Point(12, 13),
                Size = new Size(44, 36),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            var lblJml = new Label
            {
                Text = item.Jumlah.ToString(),
                Location = new Point(62, 18),
                Size = new Size(50, 28),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold)
            };
            var btnPlus = new Button
            {
                Text = "+",
                Location = new Point(118, 13),
                Size = new Size(44, 36),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnMin.Click += (s, e) => UbahQtyItem(cust, item, -1);
            btnPlus.Click += (s, e) => UbahQtyItem(cust, item, 1);
            pnlQty.Controls.AddRange(new Control[] { btnMin, lblJml, btnPlus });

            var btnHapus = new Button
            {
                Text = "Hapus",
                Location = new Point(1125, 34),
                Size = new Size(115, 44),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnHapus.FlatAppearance.BorderSize = 0;
            btnHapus.Click += (s, e) =>
            {
                AppServices.Keranjang.HapusDariKeranjang(cust, item.Id_keranjang);
                tidakDipilih.Remove(item.Id_keranjang);
                MuatKeranjang();
            };

            kartu.Controls.AddRange(new Control[]
            {
                chk, pic, lblNama, lblHrg, pnlQty, btnHapus
            });
            return kartu;
        }

        private void UbahQtyItem(
            Models.Customer cust,
            Models.Keranjang item,
            int delta)
        {
            int baru = item.Jumlah + delta;
            try
            {
                if (baru <= 0)
                {
                    AppServices.Keranjang.HapusDariKeranjang(cust, item.Id_keranjang);
                    tidakDipilih.Remove(item.Id_keranjang);
                }
                else
                {
                    AppServices.Keranjang.UbahJumlah(cust, item.Id_keranjang, baru);
                }
                MuatKeranjang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Info Stok");
            }
        }

        private void HitungTotal()
        {
            long sub = 0;
            foreach (var k in daftar)
            {
                if (tidakDipilih.Contains(k.Id_keranjang))
                    continue;
                var ikan = AppServices.IkanRepo.AmbilById(k.Id_ikan);
                if (ikan == null || !ikan.Is_active)
                    continue;
                sub += ikan.Harga * k.Jumlah;
            }

            long ongkir = 0;
            int sel = cmbLayananPengiriman.SelectedIndex;
            if (sub > 0 && sel >= 0 && sel < layanan.Count)
                ongkir = layanan[sel].Ongkir;

            lblNilaiTotal.Text = "Rp "
                + (sub + ongkir).ToString("N0", id);
        }

        private void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (AppServices.Auth.AkunLogin is not Models.Customer cust) return;

            var items = new List<ItemCheckout>();
            var terbeli = new List<Models.Keranjang>();

            foreach (var k in daftar)
            {
                if (tidakDipilih.Contains(k.Id_keranjang))
                    continue;
                var ikan = AppServices.IkanRepo.AmbilById(k.Id_ikan);
                if (ikan == null || !ikan.Is_active)
                    continue;

                if (ikan.Stok < k.Jumlah)
                {
                    MessageBox.Show("Stok " + ikan.Jenis + " sisa " + ikan.Stok);
                    return;
                }

                items.Add(new ItemCheckout
                {
                    IdIkan = ikan.Id_ikan,
                    Nama = ikan.Jenis,
                    Harga = ikan.Harga,
                    Jumlah = k.Jumlah
                });
                terbeli.Add(k);
            }

            if (items.Count == 0)
            {
                MessageBox.Show("Pilih minimal 1 ikan.");
                return;
            }

            int sel = cmbLayananPengiriman.SelectedIndex;
            bool valid = sel >= 0 && sel < layanan.Count;
            long ongkirPilih = valid ? layanan[sel].Ongkir : 20000;
            int idLay = valid ? layanan[sel].IdLayanan : 1;

            using var co = new Checkout(items, ongkirPilih, idLay);
            if (AppServices.BukaDialogPenuh(this, co) == DialogResult.OK)
            {
                foreach (var k in terbeli)
                {
                    AppServices.Keranjang.HapusDariKeranjang(cust, k.Id_keranjang);
                    tidakDipilih.Remove(k.Id_keranjang);
                }
                MuatKeranjang();
            }
        }

        private void chkPilih1_CheckedChanged(object sender, EventArgs e) { }
        private void cmbLayananPengiriman_SelectedIndexChanged(object sender, EventArgs e) =>
            HitungTotal();
        private void label1_Click(object sender, EventArgs e) { }
        private void lblNamaIkan1_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void lblJumlah1_Click(object sender, EventArgs e) { }
        private void btnKurang1_Click(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void lblNilaiTotal_Click(object sender, EventArgs e) { }
    }
}