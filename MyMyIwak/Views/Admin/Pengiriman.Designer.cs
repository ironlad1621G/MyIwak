namespace MyMyIwak.Views.Admin
{
    partial class Pengiriman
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Pengiriman));
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle altRowStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle centerStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle centerStyle2 = new DataGridViewCellStyle();
            sidebarAdmin1 = new SidebarAdmin();
            pnlTabel = new Panel();
            pnlHeader = new Panel();
            lblJudul = new Label();
            dgvPengiriman = new DataGridView();
            colNo = new DataGridViewTextBoxColumn();
            colId = new DataGridViewTextBoxColumn();
            colCustomer = new DataGridViewTextBoxColumn();
            colTanggal = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colAksi = new DataGridViewTextBoxColumn();
            pnlTabel.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPengiriman).BeginInit();
            SuspendLayout();
            // 
            // sidebarAdmin1
            // 
            sidebarAdmin1.Location = new Point(0, 0);
            sidebarAdmin1.Name = "sidebarAdmin1";
            sidebarAdmin1.Size = new Size(497, 1080);
            sidebarAdmin1.TabIndex = 0;
            // 
            // pnlTabel
            // 
            pnlTabel.BackColor = Color.White;
            pnlTabel.Controls.Add(dgvPengiriman);
            pnlTabel.Controls.Add(pnlHeader);
            pnlTabel.Location = new Point(573, 175);
            pnlTabel.Name = "pnlTabel";
            pnlTabel.Size = new Size(1250, 600);
            pnlTabel.TabIndex = 1;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(9, 85, 171);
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
            lblJudul.Size = new Size(75, 19);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Pengiriman";
            // 
            // dgvPengiriman
            // 
            dgvPengiriman.AllowUserToAddRows = false;
            dgvPengiriman.AllowUserToDeleteRows = false;
            dgvPengiriman.AllowUserToResizeRows = false;
            dgvPengiriman.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPengiriman.BackgroundColor = Color.White;
            dgvPengiriman.BorderStyle = BorderStyle.None;
            dgvPengiriman.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPengiriman.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.White;
            headerStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerStyle.ForeColor = Color.Black;
            headerStyle.SelectionBackColor = Color.White;
            headerStyle.SelectionForeColor = Color.Black;
            dgvPengiriman.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvPengiriman.ColumnHeadersHeight = 42;
            dgvPengiriman.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPengiriman.Columns.AddRange(new DataGridViewColumn[] { colNo, colId, colCustomer, colTanggal, colStatus, colAksi });
            rowStyle.BackColor = Color.White;
            rowStyle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rowStyle.ForeColor = Color.Black;
            rowStyle.SelectionBackColor = Color.FromArgb(225, 236, 248);
            rowStyle.SelectionForeColor = Color.Black;
            dgvPengiriman.DefaultCellStyle = rowStyle;
            altRowStyle.BackColor = Color.FromArgb(243, 243, 243);
            dgvPengiriman.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvPengiriman.Dock = DockStyle.Fill;
            dgvPengiriman.EnableHeadersVisualStyles = false;
            dgvPengiriman.GridColor = Color.FromArgb(220, 226, 232);
            dgvPengiriman.Location = new Point(0, 40);
            dgvPengiriman.MultiSelect = false;
            dgvPengiriman.Name = "dgvPengiriman";
            dgvPengiriman.ReadOnly = true;
            dgvPengiriman.RowHeadersVisible = false;
            dgvPengiriman.RowTemplate.Height = 40;
            dgvPengiriman.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPengiriman.Size = new Size(1250, 560);
            dgvPengiriman.TabIndex = 0;
            dgvPengiriman.CellClick += dgvPengiriman_CellClick;
            dgvPengiriman.CellPainting += dgvPengiriman_CellPainting;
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
            colId.FillWeight = 17F;
            colId.HeaderText = "ID Transaksi";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colCustomer
            // 
            colCustomer.FillWeight = 17F;
            colCustomer.HeaderText = "Customer";
            colCustomer.Name = "colCustomer";
            colCustomer.ReadOnly = true;
            // 
            // colTanggal
            // 
            colTanggal.FillWeight = 15F;
            colTanggal.HeaderText = "Tanggal";
            colTanggal.Name = "colTanggal";
            colTanggal.ReadOnly = true;
            // 
            // colStatus
            // 
            centerStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colStatus.DefaultCellStyle = centerStyle1;
            colStatus.FillWeight = 17F;
            colStatus.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colAksi
            // 
            centerStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colAksi.DefaultCellStyle = centerStyle2;
            colAksi.FillWeight = 22F;
            colAksi.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colAksi.HeaderText = "Aksi";
            colAksi.Name = "colAksi";
            colAksi.ReadOnly = true;
            // 
            // Pengiriman
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1904, 1041);
            Controls.Add(pnlTabel);
            Controls.Add(sidebarAdmin1);
            Name = "Pengiriman";
            Text = "Pengiriman";
            pnlTabel.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPengiriman).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SidebarAdmin sidebarAdmin1;
        private Panel pnlTabel;
        private Panel pnlHeader;
        private Label lblJudul;
        private DataGridView dgvPengiriman;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colCustomer;
        private DataGridViewTextBoxColumn colTanggal;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colAksi;
    }
}