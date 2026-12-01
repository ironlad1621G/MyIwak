using System;
using System.Drawing;
using System.Windows.Forms;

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
            // Data contoh untuk tampilan.
            // Nantinya diganti dengan data dari Controller/database.
            string[,] data =
            {
                { "Ahmad", "Ikannya sehat dan bagus semua." },
                { "David", "Pengirimannya cepat, terima kasih." },
                { "Beny", "Kualitas ikannya sangat bagus." },
                { "Dafa", "Tolong diperbaiki pelayanannya." },
                { "Lingga", "Apakah tersedia ikan ukuran lebih besar?" },
                { "Rismay", "Saya membeli 5 ikan, tetapi yang datang hanya 2." },
                { "Hayden", "Bagaimana cara merawat ikan yang baru datang?" },
                { "Risma", "Packing rapi dan aman." },
                { "Idrus", "Apakah minggu depan ada stok baru?" },
                { "Dhani", "Mohon informasi jadwal pengiriman." }
            };

            dgvKomentar.Rows.Clear();

            for (int i = 0; i < data.GetLength(0); i++)
            {
                dgvKomentar.Rows.Add(
                    i + 1,
                    data[i, 0],
                    data[i, 1],
                    "Hapus",
                    "Balas"
                );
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

        private void HapusKomentar(
            DataGridViewRow baris,
            string nama)
        {
            DialogResult hasil = MessageBox.Show(
                this,
                "Hapus komentar dari " + nama + "?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2
            );

            if (hasil != DialogResult.Yes)
                return;

            // Menghapus dari tampilan.
            // Nantinya sambungkan ke Controller/database.
            dgvKomentar.Rows.Remove(baris);

            // Susun kembali nomor urut.
            for (int i = 0; i < dgvKomentar.Rows.Count; i++)
            {
                dgvKomentar.Rows[i].Cells["colNo"].Value = i + 1;
            }

            UpdateTotal();
            dgvKomentar.ClearSelection();
        }

        private void BukaPopupBalasan(
            DataGridViewRow baris,
            string nama,
            string isiKomentar)
        {
            Color biru = Color.FromArgb(9, 85, 171);
            Color warnaTeks = Color.FromArgb(40, 50, 65);

            // Balasan sementara disimpan pada Tag milik baris.
            string balasanSebelumnya = baris.Tag as string ?? "";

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

                // Simpan sementara pada baris tabel.
                // Nantinya ganti dengan pemanggilan Controller.
                baris.Tag = balasan;

                // Ubah tombol agar terlihat sudah pernah dibalas.
                baris.Cells["colBalas"].Value = "Lihat Balasan";

                baris.Cells["colBalas"].ToolTipText =
                    "Balasan admin: " + balasan;

                MessageBox.Show(
                    popup,
                    "Balasan tersimpan sementara pada tampilan.",
                    "Balasan Tersimpan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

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