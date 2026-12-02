namespace MyMyIwak.Views.Admin
{
    partial class Transaksi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Transaksi));
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle altRowStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle centerStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle centerStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle centerStyle3 = new DataGridViewCellStyle();
            sidebarAdmin1 = new SidebarAdmin();
            transaksi1 = new Panel();
            transaksi2 = new Panel();
            transaksi3 = new Panel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            pnlTabel = new Panel();
            pnlHeader = new Panel();
            lblJudul = new Label();
            btnTambah = new Button();
            dgvTransaksi = new DataGridView();
            colNo = new DataGridViewTextBoxColumn();
            colId = new DataGridViewTextBoxColumn();
            colCustomer = new DataGridViewTextBoxColumn();
            colTanggal = new DataGridViewTextBoxColumn();
            colPembayaran = new DataGridViewTextBoxColumn();
            colPengiriman = new DataGridViewTextBoxColumn();
            colAksi = new DataGridViewTextBoxColumn();
            transaksi1.SuspendLayout();
            transaksi2.SuspendLayout();
            transaksi3.SuspendLayout();
            pnlTabel.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransaksi).BeginInit();
            SuspendLayout();
            // 
            // sidebarAdmin1
            // 
            sidebarAdmin1.Location = new Point(0, 0);
            sidebarAdmin1.Name = "sidebarAdmin1";
            sidebarAdmin1.Size = new Size(497, 1080);
            sidebarAdmin1.TabIndex = 0;
            // 
            // transaksi1
            // 
            transaksi1.BackColor = Color.Transparent;
            transaksi1.Controls.Add(label4);
            transaksi1.Controls.Add(label1);
            transaksi1.Location = new Point(573, 175);
            transaksi1.Name = "transaksi1";
            transaksi1.Size = new Size(283, 133);
            transaksi1.TabIndex = 1;
            // 
            // transaksi2
            // 
            transaksi2.BackColor = Color.Transparent;
            transaksi2.Controls.Add(label5);
            transaksi2.Controls.Add(label2);
            transaksi2.Location = new Point(930, 175);
            transaksi2.Name = "transaksi2";
            transaksi2.Size = new Size(283, 133);
            transaksi2.TabIndex = 2;
            // 
            // transaksi3
            // 
            transaksi3.BackColor = Color.Transparent;
            transaksi3.Controls.Add(label6);
            transaksi3.Controls.Add(label3);
            transaksi3.Location = new Point(1286, 175);
            transaksi3.Name = "transaksi3";
            transaksi3.Size = new Size(283, 133);
            transaksi3.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 11);
            label1.Name = "label1";
            label1.Size = new Size(152, 30);
            label1.TabIndex = 0;
            label1.Text = "Total Transaksi";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 11);
            label2.Name = "label2";
            label2.Size = new Size(193, 30);
            label2.TabIndex = 1;
            label2.Text = "Menunggu Validasi";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(21, 11);
            label3.Name = "label3";
            label3.Size = new Size(81, 30);
            label3.TabIndex = 2;
            label3.Text = "Dikirim";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold);
            label4.Location = new Point(14, 55);
            label4.Name = "label4";
            label4.Size = new Size(45, 54);
            label4.TabIndex = 1;
            label4.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold);
            label5.Location = new Point(21, 55);
            label5.Name = "label5";
            label5.Size = new Size(45, 54);
            label5.TabIndex = 2;
            label5.Text = "0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold);
            label6.Location = new Point(21, 55);
            label6.Name = "label6";
            label6.Size = new Size(45, 54);
            label6.TabIndex = 3;
            label6.Text = "0";
            // 
            // pnlTabel
            // 
            pnlTabel.BackColor = Color.White;
            pnlTabel.Controls.Add(dgvTransaksi);
            pnlTabel.Controls.Add(pnlHeader);
            pnlTabel.Location = new Point(573, 350);
            pnlTabel.Name = "pnlTabel";
            pnlTabel.Size = new Size(1250, 500);
            pnlTabel.TabIndex = 4;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(9, 85, 171);
            pnlHeader.Controls.Add(btnTambah);
            pnlHeader.Controls.Add(lblJudul);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1250, 40);
            pnlHeader.TabIndex = 1;
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJudul.ForeColor = Color.White;
            lblJudul.Location = new Point(14, 11);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(95, 19);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Inventaris Ikan";
            // 
            // btnTambah
            // 
            btnTambah.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTambah.BackColor = Color.FromArgb(200, 70, 20);
            btnTambah.Cursor = Cursors.Hand;
            btnTambah.FlatAppearance.BorderSize = 0;
            btnTambah.FlatStyle = FlatStyle.Flat;
            btnTambah.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTambah.ForeColor = Color.White;
            btnTambah.Location = new Point(1110, 6);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(125, 28);
            btnTambah.TabIndex = 1;
            btnTambah.Text = "+ Tambah Data";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += btnTambah_Click;
            // 
            // dgvTransaksi
            // 
            dgvTransaksi.AllowUserToAddRows = false;
            dgvTransaksi.AllowUserToDeleteRows = false;
            dgvTransaksi.AllowUserToResizeRows = false;
            dgvTransaksi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransaksi.BackgroundColor = Color.White;
            dgvTransaksi.BorderStyle = BorderStyle.None;
            dgvTransaksi.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTransaksi.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.White;
            headerStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerStyle.ForeColor = Color.Black;
            headerStyle.SelectionBackColor = Color.White;
            headerStyle.SelectionForeColor = Color.Black;
            dgvTransaksi.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvTransaksi.ColumnHeadersHeight = 42;
            dgvTransaksi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTransaksi.Columns.AddRange(new DataGridViewColumn[] { colNo, colId, colCustomer, colTanggal, colPembayaran, colPengiriman, colAksi });
            rowStyle.BackColor = Color.White;
            rowStyle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rowStyle.ForeColor = Color.Black;
            rowStyle.SelectionBackColor = Color.FromArgb(225, 236, 248);
            rowStyle.SelectionForeColor = Color.Black;
            dgvTransaksi.DefaultCellStyle = rowStyle;
            altRowStyle.BackColor = Color.FromArgb(243, 243, 243);
            dgvTransaksi.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvTransaksi.Dock = DockStyle.Fill;
            dgvTransaksi.EnableHeadersVisualStyles = false;
            dgvTransaksi.GridColor = Color.FromArgb(220, 226, 232);
            dgvTransaksi.Location = new Point(0, 40);
            dgvTransaksi.MultiSelect = false;
            dgvTransaksi.Name = "dgvTransaksi";
            dgvTransaksi.ReadOnly = true;
            dgvTransaksi.RowHeadersVisible = false;
            dgvTransaksi.RowTemplate.Height = 40;
            dgvTransaksi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransaksi.Size = new Size(1250, 460);
            dgvTransaksi.TabIndex = 0;
            dgvTransaksi.CellClick += dgvTransaksi_CellClick;
            dgvTransaksi.CellPainting += dgvTransaksi_CellPainting;
            // 
            // colNo
            // 
            colNo.FillWeight = 6F;
            colNo.HeaderText = "No.";
            colNo.Name = "colNo";
            colNo.ReadOnly = true;
            // 
            // colId
            // 
            colId.FillWeight = 15F;
            colId.HeaderText = "ID Transaksi";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colCustomer
            // 
            colCustomer.FillWeight = 15F;
            colCustomer.HeaderText = "Customer";
            colCustomer.Name = "colCustomer";
            colCustomer.ReadOnly = true;
            // 
            // colTanggal
            // 
            colTanggal.FillWeight = 14F;
            colTanggal.HeaderText = "Tanggal";
            colTanggal.Name = "colTanggal";
            colTanggal.ReadOnly = true;
            // 
            // colPembayaran
            // 
            centerStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colPembayaran.DefaultCellStyle = centerStyle1;
            colPembayaran.FillWeight = 17F;
            colPembayaran.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colPembayaran.HeaderText = "Pembayaran";
            colPembayaran.Name = "colPembayaran";
            colPembayaran.ReadOnly = true;
            // 
            // colPengiriman
            // 
            centerStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colPengiriman.DefaultCellStyle = centerStyle2;
            colPengiriman.FillWeight = 17F;
            colPengiriman.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colPengiriman.HeaderText = "Pengiriman";
            colPengiriman.Name = "colPengiriman";
            colPengiriman.ReadOnly = true;
            // 
            // colAksi
            // 
            centerStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colAksi.DefaultCellStyle = centerStyle3;
            colAksi.FillWeight = 16F;
            colAksi.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colAksi.HeaderText = "Aksi";
            colAksi.Name = "colAksi";
            colAksi.ReadOnly = true;
            // 
            // Transaksi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1904, 1041);
            Controls.Add(pnlTabel);
            Controls.Add(transaksi3);
            Controls.Add(transaksi2);
            Controls.Add(transaksi1);
            Controls.Add(sidebarAdmin1);
            Name = "Transaksi";
            Text = "Transaksi";
            transaksi1.ResumeLayout(false);
            transaksi1.PerformLayout();
            transaksi2.ResumeLayout(false);
            transaksi2.PerformLayout();
            transaksi3.ResumeLayout(false);
            transaksi3.PerformLayout();
            pnlTabel.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransaksi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SidebarAdmin sidebarAdmin1;
        private Panel transaksi1;
        private Panel transaksi2;
        private Panel transaksi3;
        private Label label1;
        private Label label4;
        private Label label5;
        private Label label2;
        private Label label6;
        private Label label3;
        private Panel pnlTabel;
        private Panel pnlHeader;
        private Label lblJudul;
        private Button btnTambah;
        private DataGridView dgvTransaksi;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colCustomer;
        private DataGridViewTextBoxColumn colTanggal;
        private DataGridViewTextBoxColumn colPembayaran;
        private DataGridViewTextBoxColumn colPengiriman;
        private DataGridViewTextBoxColumn colAksi;
    }
}