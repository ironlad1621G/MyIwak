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
        private int stok = 0;
        private int jumlah = 1;
        private long harga = 0;
        private readonly int halamanAsal = 0;
        private Button? btnBeliLangsung;
        private FlowLayoutPanel? pnlUlasan;

        public DetailProduk()
        {
            InitializeComponent();
            Text = "MyIwak - Detail Produk";
            StartPosition = FormStartPosition.CenterScreen;
        }

        public DetailProduk(
            int idIkan,
            string nama,
            long harga,
            string umur,
            int stok,
            string deskripsi,
            Image? foto,
            int halamanAsal = 0) : this()
        {
            this.idIkan = idIkan;
            this.harga = harga;
            this.halamanAsal = halamanAsal;

            var id = new CultureInfo("id-ID");
            lblNama.Text = nama;
            lblHarga.Text = "Rp " + harga.ToString("N0", id);
            lblUmur.Text = ": " + umur;
            lblDesk.Text = ": " + deskripsi;

            // buang gambar bawaan Designer, foto hanya dari Kelola Inventaris
            pnlFoto.Controls.Clear();
            pnlFoto.BackgroundImage = foto;                    // boleh null: bingkai kosong
            pnlFoto.BackgroundImageLayout = ImageLayout.Zoom;  // tidak gepeng
            _ = FotoCache.IsiAsync(pnlFoto, idIkan);           // sumber sama dengan dashboard dan keranjang

            btnKeranjang.Size = new Size(270, 50);
            btnBeliLangsung = new Button
            {
                Text = "Beli Langsung",
                BackColor = Color.FromArgb(21, 90, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(925, 545),
                Size = new Size(235, 50)
            };
            btnBeliLangsung.FlatAppearance.BorderSize = 0;
            btnBeliLangsung.Click += btnBeliLangsung_Click;
            Controls.Add(btnBeliLangsung);

            SiapkanPanelUlasan();
            SegarkanStok(stok);
            MuatUlasan();
        }

        private void SegarkanStok(int stokBaru)
        {
            stok = stokBaru;
            lblStok.Text = ": " + stok;

            if (stok <= 0)
            {
                jumlah = 0;
                lblQty.Text = "0";
                btnKeranjang.Enabled = false;
                btnKeranjang.Text = "Stok Habis";
                if (btnBeliLangsung != null)
                {
                    btnBeliLangsung.Enabled = false;
                    btnBeliLangsung.BackColor = Color.Gray;
                }
            }
            else
            {
                if (jumlah < 1) jumlah = 1;
                if (jumlah > stok) jumlah = stok;
                lblQty.Text = jumlah.ToString();
                btnKeranjang.Enabled = true;
                btnKeranjang.Text = "+ Keranjang";
                if (btnBeliLangsung != null)
                {
                    btnBeliLangsung.Enabled = true;
                    btnBeliLangsung.BackColor = Color.FromArgb(21, 90, 158);
                }
            }
        }

        private void SiapkanPanelUlasan()
        {
            var lblJudul = new Label
            {
                Text = "Ulasan Pembeli & Balasan Admin",
                UseMnemonic = false,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 55, 90),
                Location = new Point(100, 625),
                AutoSize = true
            };

            pnlUlasan = new FlowLayoutPanel
            {
                Location = new Point(100, 665),
                Size = new Size(1350, 320),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(12)
            };

            Controls.Add(lblJudul);
            Controls.Add(pnlUlasan);
        }

        private void MuatUlasan()
        {
            if (pnlUlasan == null || idIkan <= 0) return;
            pnlUlasan.Controls.Clear();

            var daftar = AppServices.Komentar.DaftarKomentar(idIkan);
            if (daftar.Count == 0)
            {
                pnlUlasan.Controls.Add(new Label
                {
                    Text = "Belum ada ulasan produk ini.",
                    Font = new Font("Segoe UI", 11F, FontStyle.Italic),
                    ForeColor = Color.DimGray,
                    AutoSize = true,
                    Margin = new Padding(8)
                });
                return;
            }

            var akunCache = new Dictionary<int, Akun?>();
            foreach (var k in daftar)
            {
                if (!akunCache.TryGetValue(k.Id_akun, out var akun))
                {
                    akun = AppServices.AkunRepo.AmbilById(k.Id_akun);
                    akunCache[k.Id_akun] = akun;
                }
                bool isAdmin = akun != null && akun.Role != Role.Customer;
                string nama = akun?.Nama_lengkap ?? "User";
                if (isAdmin) nama += " [Balasan Admin]";

                var kartu = new Panel
                {
                    Width = 1290,
                    Height = 72,
                    BackColor = isAdmin
                        ? Color.FromArgb(232, 244, 255)
                        : Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(4, 4, 4, 8)
                };

                string info = nama + "  •  "
                    + k.Waktu_komentar.ToString("dd/MM/yyyy HH:mm");

                var lblPenulis = new Label
                {
                    Text = info,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = isAdmin
                        ? Color.FromArgb(9, 85, 171)
                        : Color.FromArgb(40, 50, 65),
                    Location = new Point(12, 8),
                    AutoSize = true
                };

                var lblIsi = new Label
                {
                    Text = k.Isi,
                    Font = new Font("Segoe UI", 10.5F),
                    ForeColor = Color.FromArgb(50, 50, 50),
                    Location = new Point(12, 34),
                    Size = new Size(1260, 30)
                };

                kartu.Controls.Add(lblPenulis);
                kartu.Controls.Add(lblIsi);
                pnlUlasan.Controls.Add(kartu);
            }
        }

        private void lblKembali_Click(object sender, EventArgs e)
        {
            AppServices.GantiHalaman(new dashboardcustomer(halamanAsal));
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
            if (stok <= 0) return;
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
            if (stok <= 0 || jumlah <= 0) return;
            if (AppServices.Auth.AkunLogin is not Models.Customer cust) return;

            try
            {
                AppServices.Keranjang.TambahKeKeranjang(cust, idIkan, jumlah);
                MessageBox.Show("Ditambahkan ke keranjang!", "Berhasil");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal");
            }
        }

        private void btnBeliLangsung_Click(object? sender, EventArgs e)
        {
            if (stok <= 0 || jumlah <= 0) return;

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
            if (AppServices.BukaDialogPenuh(this, co) == DialogResult.OK)
            {
                var baru = AppServices.IkanRepo.AmbilById(idIkan);
                SegarkanStok(baru?.Stok ?? 0);
            }
        }
    }
}