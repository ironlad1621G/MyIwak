using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MyMyIwak.Views.Admin
{
    public partial class Komentar : Form
    {
        public Komentar()
        {
            InitializeComponent();
            IsiData();
        }

        private void IsiData()
        {
            // Data contoh, nanti ganti dengan data dari database
            string[,] data =
            {
                { "Ahmad",  "\u201CWahh, Ikannya Bagus semua\u201D" },
                { "David",  "\u201CGokillll semua\u201D" },
                { "Beny",   "\u201CSangat Aproved\u201D" },
                { "Dafa",   "\u201CTolong Diperbaiki Layanannya\u201D" },
                { "Lingga", "\u201CIkannya Jelek Semua\u201D" },
                { "Rismay", "\u201CSaya Beli 5 yang datang kok cuman 2\u201D" },
                { "Hayden", "\u201CIkannya Jelek Semua\u201D" },
                { "Risma",  "\u201CGokillll semua\u201D" },
                { "Idrus",  "\u201CWahh, Ikannya Bagus semua\u201D" },
                { "Dhani",  "\u201CTolong Diperbaiki Layanannya\u201D" }
            };

            dgvKomentar.Rows.Clear();
            for (int i = 0; i < data.GetLength(0); i++)
            {
                dgvKomentar.Rows.Add(i + 1, data[i, 0], data[i, 1]);
            }

            UpdateTotal();
        }

        private void UpdateTotal()
        {
            label2.Text = dgvKomentar.Rows.Count.ToString();
        }

        private void dgvKomentar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string nama = dgvKomentar.Rows[e.RowIndex].Cells["colNama"].Value.ToString();
            string kolom = dgvKomentar.Columns[e.ColumnIndex].Name;

            if (kolom == "colHapus")
            {
                var hasil = MessageBox.Show(
                    "Hapus komentar dari " + nama + "?",
                    "Konfirmasi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (hasil == DialogResult.Yes)
                {
                    dgvKomentar.Rows.RemoveAt(e.RowIndex);

                    for (int i = 0; i < dgvKomentar.Rows.Count; i++)
                        dgvKomentar.Rows[i].Cells["colNo"].Value = i + 1;

                    UpdateTotal();
                }
            }
            else if (kolom == "colBalas")
            {
                MessageBox.Show("Balas komentar " + nama);
                // TODO: buka form balasan
            }
        }
    }
}