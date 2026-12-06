using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Customer
{
    public class ItemCheckout
    {
        public int IdIkan { get; set; }
        public string Nama { get; set; } = "";
        public long Harga { get; set; }
        public int Jumlah { get; set; }
    }

    public partial class Checkout : Form
    {
        private long ongkir = 20000;
        private int idLayanan = 1;
        private static readonly CultureInfo Id = new CultureInfo("id-ID");

        private List<ItemCheckout> items = new();
        private List<Layananpengiriman> daftarLay = new();
        private ComboBox? cmbKurir;
        private long subtotal = 0;

        public Checkout()
        {
            InitializeComponent();
            Text = "MyIwak - Checkout";
            StartPosition = FormStartPosition.CenterScreen;
        }

        public Checkout(
            List<ItemCheckout> items,
            long ongkir = 20000,
            int idLayanan = 1) : this()
        {
            this.items = items;
            this.ongkir = ongkir;
            this.idLayanan = idLayanan;
            dgvItem.AllowUserToAddRows = false;
            dgvItem.AllowUserToDeleteRows = false;
            dgvItem.ReadOnly = true;

            BuatPilihanKurir();
            IsiDataProfil();
            IsiPesanan();
        }

        private void BuatPilihanKurir()
        {
            daftarLay = AppServices.Keranjang.DaftarLayananKirim();
            if (daftarLay.Count == 0)
                return;

            var lblKurir = new Label
            {
                Text = "Layanan Pengiriman",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(1180, 565),
                AutoSize = true
            };

            cmbKurir = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 12F),
                Location = new Point(1180, 598),
                Size = new Size(560, 30)
            };

            int pilihIdx = 0;
            for (int i = 0; i < daftarLay.Count; i++)
            {
                var l = daftarLay[i];
                string teks = l.NamaLayanan
                    + " - Rp " + l.Ongkir.ToString("N0", Id)
                    + " (" + l.Estimasi + ")";
                cmbKurir.Items.Add(teks);
                if (l.IdLayanan == idLayanan)
                    pilihIdx = i;
            }

            cmbKurir.SelectedIndex = pilihIdx;
            cmbKurir.SelectedIndexChanged += (s, e) =>
            {
                int idx = cmbKurir.SelectedIndex;
                if (idx >= 0 && idx < daftarLay.Count)
                {
                    idLayanan = daftarLay[idx].IdLayanan;
                    ongkir = daftarLay[idx].Ongkir;
                    lblOng.Text = Rp(ongkir);
                    lblTotal.Text = Rp(subtotal + ongkir);
                }
            };

            Controls.Add(lblKurir);
            Controls.Add(cmbKurir);
        }

        private void IsiDataProfil()
        {
            var akun = AppServices.Auth.AkunLogin;
            if (akun != null)
            {
                txtNama.Text = akun.Nama_lengkap;
                txtHp.Text = akun.No_telepon;
                txtAlamat.Text = akun.Alamat;
            }
            if (cmbMetode.Items.Count > 0)
                cmbMetode.SelectedIndex = 0;
        }

        private string Rp(long nilai) => "Rp " + nilai.ToString("N0", Id);

        private void IsiPesanan()
        {
            dgvItem.Rows.Clear();
            subtotal = 0;

            foreach (var it in items)
            {
                long sub = it.Harga * it.Jumlah;
                subtotal += sub;
                dgvItem.Rows.Add(
                    it.Nama,
                    Rp(it.Harga),
                    it.Jumlah,
                    Rp(sub));
            }

            lblSub.Text = Rp(subtotal);
            lblOng.Text = Rp(ongkir);
            lblTotal.Text = Rp(subtotal + ongkir);
        }

        private void lblKembali_Click(object sender, EventArgs e) => Close();

        private void cmbMetode_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbMetode.SelectedIndex)
            {
                case 0:
                    lblInfoBayar.Text = "Transfer BCA 1234567890 a.n. MyMyIwak.";
                    break;
                case 1:
                    lblInfoBayar.Text = "Transfer BRI 0987654321 a.n. MyMyIwak.";
                    break;
                case 2:
                    lblInfoBayar.Text = "Scan QRIS MyMyIwak pada jendela pembayaran.";
                    break;
                case 3:
                    lblInfoBayar.Text = "Bayar tunai ke kurir saat sampai (COD).";
                    break;
            }
        }

        private bool TampilkanPopupBayar(out string? buktiBayar)
        {
            buktiBayar = null;
            bool isCod = cmbMetode.SelectedIndex == 3;
            using var f = new Form
            {
                Text = "Konfirmasi Pembayaran",
                ClientSize = new Size(460, 340),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };

            var lblJudul = new Label
            {
                Text = "Total Tagihan: " + Rp(subtotal + ongkir),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(196, 66, 12),
                Location = new Point(24, 20),
                AutoSize = true
            };

            var lblTujuan = new Label
            {
                Text = "Metode: " + cmbMetode.Text + "\n" + lblInfoBayar.Text,
                Location = new Point(24, 62),
                Size = new Size(410, 56)
            };

            var lblBukti = new Label
            {
                Text = isCod
                    ? "Catatan kurir (opsional):"
                    : "No. Ref / File Bukti Transfer:",
                Location = new Point(24, 130),
                AutoSize = true
            };

            var txtBukti = new TextBox
            {
                Location = new Point(24, 158),
                Size = new Size(305, 28)
            };

            var btnFile = new Button
            {
                Text = "Pilih File",
                Location = new Point(338, 156),
                Size = new Size(96, 30),
                Visible = !isCod
            };
            btnFile.Click += (s, e) =>
            {
                using var ofd = new OpenFileDialog
                {
                    Filter = "Gambar|*.jpg;*.jpeg;*.png"
                };
                if (ofd.ShowDialog(f) == DialogResult.OK)
                    txtBukti.Text = ofd.SafeFileName;
            };

            var lblInfo = new Label
            {
                Text = "Setelah konfirmasi, pesanan masuk ke Admin untuk divalidasi.",
                ForeColor = Color.DimGray,
                Location = new Point(24, 200),
                Size = new Size(410, 40)
            };

            var btnSudah = new Button
            {
                Text = isCod
                    ? "Konfirmasi COD"
                    : "Saya Sudah Bayar",
                BackColor = Color.FromArgb(21, 90, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(24, 260),
                Size = new Size(270, 42)
            };
            btnSudah.Click += (s, e) =>
            {
                if (!isCod && string.IsNullOrWhiteSpace(txtBukti.Text))
                {
                    MessageBox.Show(
                        f,
                        "Isi bukti transfer dulu.",
                        "Bukti Wajib");
                    return;
                }
                f.DialogResult = DialogResult.OK;
                f.Close();
            };

            var btnBatal = new Button
            {
                Text = "Batal",
                DialogResult = DialogResult.Cancel,
                Location = new Point(306, 260),
                Size = new Size(128, 42)
            };

            f.Controls.AddRange(new Control[]
            {
                lblJudul, lblTujuan, lblBukti,
                txtBukti, btnFile, lblInfo,
                btnSudah, btnBatal
            });
            if (f.ShowDialog(this) != DialogResult.OK)
                return false;

            buktiBayar = string.IsNullOrWhiteSpace(txtBukti.Text)
                ? (isCod ? "COD" : null)
                : txtBukti.Text.Trim();
            return true;
        }

        private void btnBayar_Click(object sender, EventArgs e)
        {
            if (AppServices.Auth.AkunLogin is not Models.Customer cust)
            {
                MessageBox.Show("Login Customer dulu.");
                return;
            }
            if (items.Count == 0)
            {
                MessageBox.Show("Tidak ada barang.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("Nama wajib diisi.");
                txtNama.Focus();
                return;
            }

            string hp = txtHp.Text.Trim();
            if (hp.Length < 9)
            {
                MessageBox.Show("No. HP min 9 digit.");
                txtHp.Focus();
                return;
            }
            for (int i = 0; i < hp.Length; i++)
            {
                char c = hp[i];
                if (!char.IsDigit(c) && !(i == 0 && c == '+'))
                {
                    MessageBox.Show("No. HP hanya boleh angka.");
                    txtHp.Focus();
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(txtAlamat.Text))
            {
                MessageBox.Show("Alamat wajib diisi.");
                txtAlamat.Focus();
                return;
            }
            if (cmbMetode.SelectedIndex < 0)
            {
                MessageBox.Show("Pilih metode pembayaran.");
                return;
            }

            foreach (var it in items)
            {
                var cek = AppServices.IkanRepo.AmbilById(it.IdIkan);
                if (cek == null || !cek.Is_active)
                {
                    MessageBox.Show(it.Nama + " tidak tersedia.");
                    return;
                }
                if (cek.Stok < it.Jumlah)
                {
                    MessageBox.Show("Stok " + it.Nama + " sisa " + cek.Stok);
                    return;
                }
            }

            if (!TampilkanPopupBayar(out string? buktiBayar))
                return;

            try
            {
                int idTrx = AppServices.TransaksiRepo.IdBerikutnya();

                var metode = cmbMetode.SelectedIndex switch
                {
                    0 or 1 => MetodePembayaran.TransferBank,
                    2 => MetodePembayaran.Qris,
                    3 => MetodePembayaran.COD,
                    _ => throw new InvalidOperationException("Metode pembayaran tidak dikenal.")
                };

                var trx = new Models.Transaksi(
                    idTrx,
                    cust.Id_akun,
                    DateTime.Now,
                    metode,
                    StatusPembayaran.Menunggu,
                    subtotal + ongkir,
                    false,
                    buktiBayar);

                foreach (var it in items)
                {
                    trx.TambahDetail(new Detailtransaksi(
                        0,
                        idTrx,
                        it.IdIkan,
                        it.Jumlah,
                        it.Harga));
                }

                var kirim = new Models.Pengiriman(
                    AppServices.PengirimanRepo.IdBerikutnya(),
                    idTrx,
                    idLayanan,
                    txtNama.Text.Trim(),
                    hp,
                    txtAlamat.Text.Trim(),
                    ongkir,
                    StatusPengiriman.Menunggu);

                // Transaksi, detail, pengiriman, dan pengurangan stok disimpan atomik di PostgreSQL.
                AppServices.Transaksi.BuatPesanan(Role.Customer, trx, kirim);

                MessageBox.Show(
                    "Pesanan berhasil dibuat! Menunggu validasi pembayaran oleh Admin.",
                    "Berhasil");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Checkout Gagal");
            }
        }
    }
}
