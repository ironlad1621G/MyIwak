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
            AturTabel();
            IsiData();
        }
        private void pnlHeader_Paint(object? sender, PaintEventArgs e)
        {
        }
        private void AturTabel()
        {
            // Komentar panjang otomatis turun ke baris berikutnya.
            dgvKomentar.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dgvKomentar.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvKomentar.RowTemplate.MinimumHeight = 48;

            dgvKomentar.DefaultCellStyle.Padding =
                new Padding(8);

            // Setiap baris dapat memiliki tulisan tombol sendiri.
            dgvKomentar.Columns["colBalas"]
                .DefaultCellStyle.ForeColor =
                    Color.FromArgb(9, 85, 171);

            colBalas.UseColumnTextForButtonValue = false;
        }

        private void IsiData()
        {
            dgvKomentar.Rows.Clear();
            int no = 1;

            foreach (var ikan in AppServices.Ikan.Katalog())
            {
                var list = AppServices.Komentar.DaftarKomentar(ikan.Id_ikan);
                foreach (var k in list)
                {
                    var penulis = AppServices.AkunRepo.AmbilById(k.Id_akun);
                    string nama = penulis?.Nama_lengkap ?? "-";
                    string teks = "[" + ikan.Jenis + "] " + k.Isi;

                    int idx = dgvKomentar.Rows.Add(no++, nama, teks, "Hapus", "Balas");
                    dgvKomentar.Rows[idx].Tag = k;
                }
            }

            UpdateTotal();
            dgvKomentar.ClearSelection();
        }

        private void UpdateTotal()
        {
            label2.Text = dgvKomentar.Rows.Count.ToString();
        }

        private void dgvKomentar_CellContentClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            // Abaikan klik pada header tabel.
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridViewRow baris = dgvKomentar.Rows[e.RowIndex];

            string nama =
                Convert.ToString(baris.Cells["colNama"].Value) ?? "";

            string isiKomentar =
                Convert.ToString(baris.Cells["colKomentar"].Value) ?? "";

            string namaKolom =
                dgvKomentar.Columns[e.ColumnIndex].Name;

            if (namaKolom == "colHapus")
            {
                HapusKomentar(baris, nama);
            }
            else if (namaKolom == "colBalas")
            {
                BukaPopupBalasan(baris, nama, isiKomentar);
            }
        }

        private void HapusKomentar(DataGridViewRow baris, string nama)
        {
            if (AppServices.Auth.AkunLogin is not Models.Admin admin) return;
            if (baris.Tag is not Models.Komentar km)
                return;

            var hasil = MessageBox.Show(
                this,
                "Hapus komentar dari " + nama + "?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (hasil != DialogResult.Yes) return;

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

            // Balasan sementara disimpan pada Tag milik baris.
            var km = baris.Tag as Models.Komentar;
            string balasanSebelumnya = "";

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
                Text = balasanSebelumnya,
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

            btnBatal.FlatAppearance.BorderColor =
                Color.FromArgb(205, 213, 223);

            Button btnKirimBalasan = new Button
            {
                Text = string.IsNullOrEmpty(balasanSebelumnya)
                    ? "Kirim Balasan"
                    : "Simpan Balasan",

                Location = new Point(386, 426),
                Size = new Size(150, 40),
                BackColor = biru,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TabIndex = 2
            };

            btnKirimBalasan.FlatAppearance.BorderSize = 0;

            btnKirimBalasan.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(7, 68, 137);

            btnKirimBalasan.Click += (sender, e) =>
            {
                string balasan = tbBalasan.Text.Trim();

                if (string.IsNullOrWhiteSpace(balasan))
                {
                    MessageBox.Show(
                        popup,
                        "Isi balasan terlebih dahulu.",
                        "Balasan Kosong",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    tbBalasan.Focus();
                    return;
                }

                if (AppServices.Auth.AkunLogin is not Models.Admin admin || km == null)
                    return;

                try
                {
                    AppServices.Komentar.BalasKomentar(admin, km.Id_komentar, balasan);
                    MessageBox.Show(popup, "Balasan berhasil dikirim.", "Berhasil");
                    popup.DialogResult = DialogResult.OK;
                    IsiData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Gagal");
                }

                popup.DialogResult = DialogResult.OK;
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
                btnKirimBalasan
            });

            popup.CancelButton = btnBatal;

            popup.Shown += (sender, e) =>
            {
                tbBalasan.Focus();
                tbBalasan.SelectionStart = tbBalasan.Text.Length;
            };

            popup.ShowDialog(this);
        }
    }
}