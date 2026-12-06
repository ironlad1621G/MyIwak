using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using MyMyIwak.Database;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Customer
{
    public partial class dashboardcustomer : Form
    {
        private readonly CultureInfo id = new CultureInfo("id-ID");
        private readonly Ikan?[] slotIkan = new Ikan?[3];
        private int halaman = 0;
        private Button btnPrev = null!;
        private Button btnNext = null!;
        private Label lblHal = null!;

        public dashboardcustomer()
        {
            InitializeComponent();
            Text = "MyIwak - Dashboard Customer";
            StartPosition = FormStartPosition.CenterScreen;

            // supaya foto tidak gepeng
            foreach (var p in new[] { panelFotoIkan, panelFotoIkan2, panelFotoIkan3 })
                p.BackgroundImageLayout = ImageLayout.Zoom;

            PasangEventSekali();
            BuatNavigasiHalaman();
            Activated += (s, e) => MuatKatalog();
            MuatKatalog();
        }

        private void BuatNavigasiHalaman()
        {
            btnPrev = new Button
            {
                Text = "< Sebelumnya",
                Location = new Point(1460, 440),
                Size = new Size(145, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            lblHal = new Label
            {
                Text = "1 / 1",
                Location = new Point(1612, 448),
                Size = new Size(65, 25),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold)
            };
            btnNext = new Button
            {
                Text = "Berikutnya >",
                Location = new Point(1682, 440),
                Size = new Size(145, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnPrev.Click += (s, e) =>
            {
                if (halaman > 0)
                {
                    halaman--;
                    MuatKatalog();
                }
            };
            btnNext.Click += (s, e) =>
            {
                halaman++;
                MuatKatalog();
            };

            Controls.AddRange(new Control[] { btnPrev, lblHal, btnNext });
        }

        private void PasangEventSekali()
        {
            Panel[] fotoPnl = { panelFotoIkan, panelFotoIkan2, panelFotoIkan3 };
            Label[] namaLbl = { label1, label3, label2 };
            Button[] btnKrg =
            {
                btnTambahKeranjang1,
                btnTambahKeranjang2,
                btnTambahKeranjang3
            };
            Button[] btnDet = { btnDetail1, btnDetail2, btnDetail3 };

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                btnDet[idx].Click += (s, e) =>
                {
                    if (slotIkan[idx] != null)
                        BukaDetail(slotIkan[idx]!);
                };
                btnKrg[idx].Click += (s, e) =>
                {
                    if (slotIkan[idx] != null)
                        TambahKeranjang(slotIkan[idx]!);
                };
                foreach (var c in new Control[] { fotoPnl[idx], namaLbl[idx] })
                {
                    c.Cursor = Cursors.Hand;
                    c.Click += (s, e) =>
                    {
                        if (slotIkan[idx] != null)
                            BukaDetail(slotIkan[idx]!);
                    };
                }
            }
        }

        private void MuatKatalog()
        {
            List<Ikan> katalog = AppServices.Ikan.Katalog();
            int totalHal = Math.Max(1, (int)Math.Ceiling(katalog.Count / 3.0));
            if (halaman >= totalHal)
                halaman = totalHal - 1;

            bool paging = katalog.Count > 3;
            btnPrev.Visible = paging;
            btnNext.Visible = paging;
            lblHal.Visible = paging;
            btnPrev.Enabled = halaman > 0;
            btnNext.Enabled = halaman < totalHal - 1;
            lblHal.Text = (halaman + 1) + " / " + totalHal;

            Panel[] kartu = { panel1, panel2, panel3 };
            Panel[] fotoPnl = { panelFotoIkan, panelFotoIkan2, panelFotoIkan3 };
            Label[] namaLbl = { label1, label3, label2 };
            Label[] hargaLbl = { label4, label5, label6 };
            Button[] btnKrg =
            {
                btnTambahKeranjang1,
                btnTambahKeranjang2,
                btnTambahKeranjang3
            };
            Button[] btnDet = { btnDetail1, btnDetail2, btnDetail3 };

            int mulai = halaman * 3;
            for (int i = 0; i < 3; i++)
            {
                int kIdx = mulai + i;
                if (kIdx < katalog.Count)
                {
                    Ikan ikan = katalog[kIdx];
                    slotIkan[i] = ikan;
                    kartu[i].Visible = true;

                    int slot = i;
                    int idIkan = ikan.Id_ikan;
                    _ = FotoCache.IsiAsync(
                        fotoPnl[slot],
                        idIkan,
                        () => slotIkan[slot]?.Id_ikan == idIkan);

                    namaLbl[i].Text = ikan.Jenis;
                    hargaLbl[i].Text = "Rp "
                        + ikan.Harga.ToString("N0", id)
                        + "  •  Stok: " + ikan.Stok;

                    btnDet[i].Enabled = true;
                    if (ikan.Stok > 0)
                    {
                        btnKrg[i].Enabled = true;
                        btnKrg[i].Text = "Tambah ke Keranjang";
                    }
                    else
                    {
                        btnKrg[i].Enabled = false;
                        btnKrg[i].Text = "Stok Habis";
                    }
                }
                else
                {
                    slotIkan[i] = null;
                    kartu[i].Visible = false;
                }
            }
        }

        private void TambahKeranjang(Ikan ikan)
        {
            if (AppServices.Auth.AkunLogin is not Models.Customer cust) return;
            try
            {
                AppServices.Keranjang.TambahKeKeranjang(cust, ikan.Id_ikan, 1);
                MessageBox.Show(ikan.Jenis + " masuk ke keranjang!", "Berhasil");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal");
            }
        }

        private async void BukaDetail(Ikan ikan)
        {
            // pastikan foto dari Kelola Inventaris sudah dimuat sebelum dialog dibuka
            Image? foto = await FotoCache.AmbilAsync(ikan.Id_ikan);

            using var detail = new DetailProduk(
                ikan.Id_ikan,
                ikan.Jenis,
                (int)ikan.Harga,
                ikan.Umur_bulan + " bulan",
                ikan.Stok,
                ikan.Deskripsi,
                foto);
            detail.ShowDialog(this);
            MuatKatalog();
        }

        private void panelFotoIkan_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelFotoIkan2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelFotoIkan3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}