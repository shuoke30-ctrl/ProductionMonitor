


namespace ProductionMonitor
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            lblTime = new Label();
            lblTitle = new Label();
            lblLogo = new Label();
            pnlBottom = new Panel();
            lblTotal = new Label();
            lblOffline = new Label();
            lblOnline = new Label();
            pnlLeft = new Panel();
            flowDevices = new FlowLayoutPanel();
            panel1 = new Panel();
            dgvTags = new DataGridView();
            colTagName = new DataGridViewTextBoxColumn();
            colDesc = new DataGridViewTextBoxColumn();
            colValue = new DataGridViewTextBoxColumn();
            colUnit = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblDetailTitle = new Label();
            pnlTop.SuspendLayout();
            pnlBottom.SuspendLayout();
            pnlLeft.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTags).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(22, 28, 36);
            pnlTop.Controls.Add(lblTime);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblLogo);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1904, 60);
            pnlTop.TabIndex = 0;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("微软雅黑", 14F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblTime.ForeColor = Color.DarkOrange;
            lblTime.Location = new Point(1667, 16);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(212, 26);
            lblTime.TabIndex = 0;
            lblTime.Text = "2026-01-01 00:00:00";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("微软雅黑", 14F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(1004, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(164, 26);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "化纤纺丝监控系统";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("微软雅黑", 14F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblLogo.ForeColor = Color.FromArgb(250, 140, 0);
            lblLogo.Location = new Point(20, 16);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(60, 26);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "BBJX";
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.FromArgb(22, 28, 36);
            pnlBottom.Controls.Add(lblTotal);
            pnlBottom.Controls.Add(lblOffline);
            pnlBottom.Controls.Add(lblOnline);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 1005);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(1904, 36);
            pnlBottom.TabIndex = 1;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("微软雅黑", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.FromArgb(160, 175, 190);
            lblTotal.Location = new Point(280, 8);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(78, 20);
            lblTotal.TabIndex = 0;
            lblTotal.Text = " 总台数: 72";
            // 
            // lblOffline
            // 
            lblOffline.AutoSize = true;
            lblOffline.Font = new Font("微软雅黑", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOffline.ForeColor = Color.FromArgb(220, 50, 50);
            lblOffline.Location = new Point(150, 8);
            lblOffline.Name = "lblOffline";
            lblOffline.Size = new Size(64, 20);
            lblOffline.TabIndex = 0;
            lblOffline.Text = "■ 停机: 0";
            // 
            // lblOnline
            // 
            lblOnline.AutoSize = true;
            lblOnline.Font = new Font("微软雅黑", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOnline.ForeColor = Color.FromArgb(0, 200, 100);
            lblOnline.Location = new Point(20, 8);
            lblOnline.Name = "lblOnline";
            lblOnline.Size = new Size(68, 20);
            lblOnline.TabIndex = 0;
            lblOnline.Text = "▶ 运行: 0";
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(28, 35, 45);
            pnlLeft.Controls.Add(flowDevices);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 60);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(8);
            pnlLeft.Size = new Size(520, 945);
            pnlLeft.TabIndex = 2;
            // 
            // flowDevices
            // 
            flowDevices.AutoScroll = true;
            flowDevices.Dock = DockStyle.Fill;
            flowDevices.Location = new Point(8, 8);
            flowDevices.Name = "flowDevices";
            flowDevices.Size = new Size(504, 929);
            flowDevices.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(28, 35, 45);
            panel1.Controls.Add(dgvTags);
            panel1.Controls.Add(lblDetailTitle);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(520, 60);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(12);
            panel1.Size = new Size(1384, 945);
            panel1.TabIndex = 3;
            // 
            // dgvTags
            // 
            dgvTags.AllowUserToAddRows = false;
            dgvTags.AllowUserToResizeColumns = false;
            dgvTags.AllowUserToResizeRows = false;
            dgvTags.BorderStyle = BorderStyle.None;
            dgvTags.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTags.Columns.AddRange(new DataGridViewColumn[] { colTagName, colDesc, colValue, colUnit, colStatus });
            dgvTags.Dock = DockStyle.Fill;
            dgvTags.Location = new Point(12, 32);
            dgvTags.Name = "dgvTags";
            dgvTags.ReadOnly = true;
            dgvTags.RowHeadersVisible = false;
            dgvTags.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTags.Size = new Size(1360, 901);
            dgvTags.TabIndex = 1;
            // 
            // colTagName
            // 
            colTagName.HeaderText = "标签名";
            colTagName.Name = "colTagName";
            colTagName.ReadOnly = true;
            colTagName.Width = 160;
            // 
            // colDesc
            // 
            colDesc.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDesc.HeaderText = "描述";
            colDesc.Name = "colDesc";
            colDesc.ReadOnly = true;
            // 
            // colValue
            // 
            colValue.HeaderText = "当前值";
            colValue.Name = "colValue";
            colValue.ReadOnly = true;
            colValue.Width = 120;
            // 
            // colUnit
            // 
            colUnit.HeaderText = "单位";
            colUnit.Name = "colUnit";
            colUnit.ReadOnly = true;
            colUnit.Width = 80;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "状态";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.Width = 80;
            // 
            // lblDetailTitle
            // 
            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Dock = DockStyle.Top;
            lblDetailTitle.Font = new Font("微软雅黑", 11F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblDetailTitle.ForeColor = Color.DarkOrange;
            lblDetailTitle.Location = new Point(12, 12);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(254, 20);
            lblDetailTitle.TabIndex = 0;
            lblDetailTitle.Text = "设备详细参数  |  请点击左侧设备卡片";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(1904, 1041);
            Controls.Add(panel1);
            Controls.Add(pnlLeft);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
            Name = "Form1";
            Text = "化纤纺丝监控系统";
            WindowState = FormWindowState.Maximized;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            pnlLeft.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTags).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlTop;
        private Panel pnlBottom;
        private Panel pnlLeft;
        private Panel panel1;
        private Label lblTitle;
        private Label lblLogo;
        private Label lblTime;
        private Label lblTotal;
        private Label lblOffline;
        private Label lblOnline;
        private Label lblDetailTitle;
        private DataGridView dgvTags;
        private DataGridViewTextBoxColumn colTagName;
        private DataGridViewTextBoxColumn colDesc;
        private DataGridViewTextBoxColumn colValue;
        private DataGridViewTextBoxColumn colUnit;
        private DataGridViewTextBoxColumn colStatus;
        private FlowLayoutPanel flowDevices;
    }
}


