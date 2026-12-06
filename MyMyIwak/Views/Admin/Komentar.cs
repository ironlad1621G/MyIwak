using System;
using System.Drawing;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Admin
{
    public partial class Komentar : Form
    {
        public Komentar()
        {
            InitializeComponent();
            Text = "MyIwak - Kelola Komentar";
            StartPosition = FormStartPosition.CenterScreen;

            AturTabel();
            IsiData();
        }

        private void pnlHeader_Paint(object? sender, PaintEventArgs e) { }

        private void AturTabel()
        {
            dgvKomentar.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvKomentar.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvKomentar.RowTemplate.MinimumHeight = 48;
            dgvKomentar.DefaultCellStyle.Padding = new Padding(8);

            colBalas.DefaultCellStyle.ForeColor = Color.White;
            colBalas.UseColumnTextForButtonValue = false;
        }

        private void IsiData()
        {
            dgvKomentar.Rows.Clear();
            int no = 1;
            int jmlCustomer = 0;

            Color merah = Color.FromArgb(180, 35, 24);
            Color hijau = Color.FromArgb(0, 112, 82);
            Color abu = Color.FromArgb(220, 226, 232);

            var akunCache = new Dictionary<int, Akun?>();
            foreach (var ikan in AppServices.Ikan.Katalog())
            {
                var list = AppServices.Komentar.DaftarKomentar(ikan.Id_ikan);
                foreach (var k in list)
                {
                    if (!akunCache.TryGetValue(k.Id_akun, out var penulis))
                    {
                        penulis = AppServices.AkunRepo.AmbilById(k.Id_akun);
                        akunCache[k.Id_akun] = penulis;
                    }
                    bool isAdmin = penulis != null && penulis.Role != Role.Customer;

                    if (!isAdmin)
                        jmlCustomer++;

                    string nama = penulis?.Nama_lengkap ?? "-";
                    if (isAdmin)
                        nama += " [Balasan Admin]";

                    string teks = "[" + ikan.Jenis + "] " + k.Isi;
                    string aksiBalas = isAdmin ? "-" : "Balas";

                    int idx = dgvKomentar.Rows.Add(
                        no++,
                        nama,
                        teks,
                        "Hapus",
                        aksiBalas);

                    var row = dgvKomentar.Rows[idx];
                    row.Tag = k;

                    var cHapus = row.Cells["colHapus"];
                    cHapus.Style.BackColor = merah;
                    cHapus.Style.ForeColor = Color.White;
                    cHapus.Style.SelectionBackColor = merah;
                    cHapus.Style.SelectionForeColor = Color.White;

                    var cBalas = row.Cells["colBalas"];
                    cBalas.Style.BackColor = isAdmin ? abu : hijau;
                    cBalas.Style.ForeColor = isAdmin ? Color.DimGray : Color.White;
                    cBalas.Style.SelectionBackColor = isAdmin ? abu : hijau;
                    cBalas.Style.SelectionForeColor = isAdmin ? Color.DimGray : Color.White;
                }
            }

            label2.Text = jmlCustomer.ToString();
            dgvKomentar.ClearSelection();
        }

        private void dgvKomentar_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridViewRow baris = dgvKomentar.Rows[e.RowIndex];
            string nama = Convert.ToString(baris.Cells["colNama"].Value) ?? "";
            string isiKomentar = Convert.ToString(baris.Cells["colKomentar"].Value) ?? "";
            string namaKolom = dgvKomentar.Columns[e.ColumnIndex].Name;

            if (namaKolom == "colHapus")
            {
                HapusKomentar(baris, nama);
            }
            else if (namaKolom == "colBalas")
            {
                string lblBtn = Convert.ToString(baris.Cells["colBalas"].Value) ?? "";
                if (lblBtn == "-")
                {
                    MessageBox.Show("Ini adalah balasan Admin.");
                    return;
                }
                BukaPopupBalasan(baris, nama, isiKomentar);
            }
        }

        private void HapusKomentar(DataGridViewRow baris, string nama)
        {
            if (AppServices.Auth.AkunLogin is not Models.Admin admin)
                return;
            if (baris.Tag is not Models.Komentar km)
                return;

            var hasil = MessageBox.Show(
                this,
                "Hapus komentar dari " + nama + "?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (hasil != DialogResult.Yes)
                return;

            try
            {
                AppServices.Komentar.HapusKomentar(admin, km.Id_komentar);
                IsiData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal");
            }
        }

        private void BukaPopupBalasan(
            DataGridViewRow baris,
            string nama,
            string isiKomentar)
        {
            Color biru = Color.FromArgb(9, 85, 171);
            Color warnaTeks = Color.FromArgb(40, 50, 65);
            var km = baris.Tag as Models.Komentar;

            using Form popup = new Form
            {
                Text = "Balas Komentar",
                ClientSize = new Size(560, 490),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                AutoScaleMode = AutoScaleMode.Font
            };

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 66,
                BackColor = biru
            };

            Label lblJudulPopup = new Label
            {
                Text = "Balas Komentar",
                AutoSize = true,
                Location = new Point(24, 19),
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White
            };
            header.Controls.Add(lblJudulPopup);

            Label lblNamaCustomer = new Label
            {
                Text = "Dari: " + nama,
                Location = new Point(24, 86),
                Size = new Size(512, 28),
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = warnaTeks
            };

            Label lblKomentarAsli = new Label
            {
                Text = "Komentar customer",
                AutoSize = true,
                Location = new Point(24, 125),
                ForeColor = warnaTeks
            };

            TextBox tbKomentarAsli = new TextBox
            {
                Text = isiKomentar,
                Location = new Point(24, 152),
                Size = new Size(512, 88),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(243, 246, 250),
                ForeColor = warnaTeks,
                BorderStyle = BorderStyle.FixedSingle,
                TabStop = false
            };

            Label lblBalasan = new Label
            {
                Text = "Balasan admin",
                AutoSize = true,
                Location = new Point(24, 259),
                ForeColor = warnaTeks
            };

            TextBox tbBalasan = new TextBox
            {
                PlaceholderText = "Tulis balasan untuk customer...",
                Location = new Point(24, 286),
                Size = new Size(512, 112),
                Multiline = true,
                AcceptsReturn = true,
                ScrollBars = ScrollBars.Vertical,
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = warnaTeks,
                MaxLength = 2000,
                TabIndex = 0
            };

            Button btnBatal = new Button
            {
                Text = "Batal",
                Location = new Point(274, 426),
                Size = new Size(100, 40),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(70, 80, 90),
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand,
                TabIndex = 1
            };
            btnBatal.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 223);

            Button btnKirim = new Button
            {
                Text = "Kirim Balasan",
                Location = new Point(386, 426),
                Size = new Size(150, 40),
                BackColor = biru,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TabIndex = 2
            };
            btnKirim.FlatAppearance.BorderSize = 0;

            btnKirim.Click += (sender, e) =>
            {
                string balasan = tbBalasan.Text.Trim();
                if (string.IsNullOrWhiteSpace(balasan))
                {
                    MessageBox.Show(
                        popup,
                        "Isi balasan terlebih dahulu.",
                        "Balasan Kosong",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    tbBalasan.Focus();
                    return;
                }

                if (AppServices.Auth.AkunLogin is not Models.Admin admin
                    || km == null)
                    return;

                try
                {
                    AppServices.Komentar.BalasKomentar(admin, km.Id_komentar, balasan);
                    MessageBox.Show(
                        popup,
                        "Balasan berhasil dikirim.",
                        "Berhasil");
                    popup.DialogResult = DialogResult.OK;
                    IsiData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Gagal");
                }
            };

            popup.Controls.AddRange(new Control[]
            {
                header,
                lblNamaCustomer,
                lblKomentarAsli,
                tbKomentarAsli,
                lblBalasan,
                tbBalasan,
                btnBatal,
                btnKirim
            });

            popup.CancelButton = btnBatal;
            popup.Shown += (s, e) => tbBalasan.Focus();
            popup.ShowDialog(this);
        }
    }
}