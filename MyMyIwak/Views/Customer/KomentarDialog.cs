using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyMyIwak.Views.Customer
{
    public class KomentarDialog : Form
    {
        private TextBox txtKomentar;
        private Button btnKirim;
        private Button btnBatal;

        public string Isi { get { return txtKomentar.Text.Trim(); } }

        public KomentarDialog(string barang)
        {
            Text = "Beri Komentar";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(440, 260);
            BackColor = Color.White;

            var lblJudul = new Label();
            lblJudul.Text = "Komentar untuk: " + barang;
            lblJudul.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblJudul.AutoSize = true;
            lblJudul.Location = new Point(16, 16);

            txtKomentar = new TextBox();
            txtKomentar.Multiline = true;
            txtKomentar.ScrollBars = ScrollBars.Vertical;
            txtKomentar.Font = new Font("Segoe UI", 10F);
            txtKomentar.Location = new Point(16, 50);
            txtKomentar.Size = new Size(408, 140);
            txtKomentar.MaxLength = 250;

            btnKirim = new Button();
            btnKirim.Text = "Kirim";
            btnKirim.BackColor = Color.FromArgb(21, 90, 158);
            btnKirim.ForeColor = Color.White;
            btnKirim.FlatStyle = FlatStyle.Flat;
            btnKirim.FlatAppearance.BorderSize = 0;
            btnKirim.Size = new Size(100, 34);
            btnKirim.Location = new Point(324, 206);
            btnKirim.Click += BtnKirim_Click;

            btnBatal = new Button();
            btnBatal.Text = "Batal";
            btnBatal.FlatStyle = FlatStyle.Flat;
            btnBatal.Size = new Size(100, 34);
            btnBatal.Location = new Point(212, 206);
            btnBatal.DialogResult = DialogResult.Cancel;

            Controls.Add(lblJudul);
            Controls.Add(txtKomentar);
            Controls.Add(btnKirim);
            Controls.Add(btnBatal);

            AcceptButton = btnKirim;
            CancelButton = btnBatal;
        }

        private void BtnKirim_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKomentar.Text))
            {
                MessageBox.Show("Komentar tidak boleh kosong.");
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}