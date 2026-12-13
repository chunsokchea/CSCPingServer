
namespace CSCPingServer
{
    partial class FormCheckServer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lstIPAddresses = new System.Windows.Forms.ListBox();
            this.dgvPingStatus = new System.Windows.Forms.DataGridView();
            this.IPAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RoundTripTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAddIP = new System.Windows.Forms.Button();
            this.btnPing = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.txtAddress = new System.Windows.Forms.MaskedTextBox();
            this.flowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.txtServerName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cboSGroup = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnDetail = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPingStatus)).BeginInit();
            this.SuspendLayout();
            // 
            // lstIPAddresses
            // 
            this.lstIPAddresses.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lstIPAddresses.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lstIPAddresses.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstIPAddresses.FormattingEnabled = true;
            this.lstIPAddresses.ItemHeight = 20;
            this.lstIPAddresses.Location = new System.Drawing.Point(16, 70);
            this.lstIPAddresses.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lstIPAddresses.Name = "lstIPAddresses";
            this.lstIPAddresses.Size = new System.Drawing.Size(241, 604);
            this.lstIPAddresses.TabIndex = 0;
            this.lstIPAddresses.Visible = false;
            // 
            // dgvPingStatus
            // 
            this.dgvPingStatus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPingStatus.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IPAddress,
            this.Status,
            this.RoundTripTime});
            this.dgvPingStatus.Location = new System.Drawing.Point(93, 217);
            this.dgvPingStatus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvPingStatus.Name = "dgvPingStatus";
            this.dgvPingStatus.RowHeadersWidth = 51;
            this.dgvPingStatus.Size = new System.Drawing.Size(635, 322);
            this.dgvPingStatus.TabIndex = 1;
            this.dgvPingStatus.Visible = false;
            // 
            // IPAddress
            // 
            this.IPAddress.HeaderText = "IP Address";
            this.IPAddress.MinimumWidth = 6;
            this.IPAddress.Name = "IPAddress";
            this.IPAddress.Width = 125;
            // 
            // Status
            // 
            this.Status.HeaderText = "Status";
            this.Status.MinimumWidth = 6;
            this.Status.Name = "Status";
            this.Status.Width = 125;
            // 
            // RoundTripTime
            // 
            this.RoundTripTime.HeaderText = "Round Trip Time";
            this.RoundTripTime.MinimumWidth = 6;
            this.RoundTripTime.Name = "RoundTripTime";
            this.RoundTripTime.Width = 125;
            // 
            // btnAddIP
            // 
            this.btnAddIP.Location = new System.Drawing.Point(557, 22);
            this.btnAddIP.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddIP.Name = "btnAddIP";
            this.btnAddIP.Size = new System.Drawing.Size(136, 41);
            this.btnAddIP.TabIndex = 2;
            this.btnAddIP.Text = "Add";
            this.btnAddIP.UseVisualStyleBackColor = true;
            this.btnAddIP.Visible = false;
            this.btnAddIP.Click += new System.EventHandler(this.btnAddIP_Click);
            // 
            // btnPing
            // 
            this.btnPing.Location = new System.Drawing.Point(701, 22);
            this.btnPing.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnPing.Name = "btnPing";
            this.btnPing.Size = new System.Drawing.Size(136, 41);
            this.btnPing.TabIndex = 3;
            this.btnPing.Text = "Start";
            this.btnPing.UseVisualStyleBackColor = true;
            this.btnPing.Visible = false;
            this.btnPing.Click += new System.EventHandler(this.btnPing_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 10000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(16, 26);
            this.txtAddress.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAddress.Mask = "###.###.###.###";
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(145, 29);
            this.txtAddress.TabIndex = 4;
            this.txtAddress.Visible = false;
            // 
            // flowPanel
            // 
            this.flowPanel.AutoScroll = true;
            this.flowPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.flowPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowPanel.Location = new System.Drawing.Point(0, 0);
            this.flowPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.flowPanel.Name = "flowPanel";
            this.flowPanel.Size = new System.Drawing.Size(1033, 710);
            this.flowPanel.TabIndex = 5;
            this.flowPanel.Resize += new System.EventHandler(this.flowPanel_Resize);
            // 
            // txtServerName
            // 
            this.txtServerName.Location = new System.Drawing.Point(171, 31);
            this.txtServerName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtServerName.Name = "txtServerName";
            this.txtServerName.Size = new System.Drawing.Size(132, 22);
            this.txtServerName.TabIndex = 6;
            this.txtServerName.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 6);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "IP Address";
            this.label1.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(167, 11);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Server Name";
            this.label2.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(308, 11);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Server Group";
            this.label3.Visible = false;
            // 
            // cboSGroup
            // 
            this.cboSGroup.FormattingEnabled = true;
            this.cboSGroup.Location = new System.Drawing.Point(312, 31);
            this.cboSGroup.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboSGroup.Name = "cboSGroup";
            this.cboSGroup.Size = new System.Drawing.Size(160, 24);
            this.cboSGroup.TabIndex = 9;
            this.cboSGroup.Visible = false;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(383, 16);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(206, 39);
            this.label4.TabIndex = 10;
            this.label4.Text = "Ping Server";
            // 
            // btnDetail
            // 
            this.btnDetail.Location = new System.Drawing.Point(172, 2);
            this.btnDetail.Name = "btnDetail";
            this.btnDetail.Size = new System.Drawing.Size(90, 34);
            this.btnDetail.TabIndex = 0;
            this.btnDetail.Text = "Server List";
            this.btnDetail.UseVisualStyleBackColor = true;
            this.btnDetail.Click += new System.EventHandler(this.btnDetail_Click);
            // 
            // FormCheckServer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1033, 710);
            this.Controls.Add(this.btnDetail);
            this.Controls.Add(this.flowPanel);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cboSGroup);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtServerName);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.btnPing);
            this.Controls.Add(this.btnAddIP);
            this.Controls.Add(this.lstIPAddresses);
            this.Controls.Add(this.dgvPingStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormCheckServer";
            this.Text = "PingServer";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormCheckServer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPingStatus)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstIPAddresses;
        private System.Windows.Forms.DataGridView dgvPingStatus;
        private System.Windows.Forms.Button btnAddIP;
        private System.Windows.Forms.Button btnPing;
        private System.Windows.Forms.DataGridViewTextBoxColumn IPAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn RoundTripTime;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.MaskedTextBox txtAddress;
        private System.Windows.Forms.FlowLayoutPanel flowPanel;
        private System.Windows.Forms.TextBox txtServerName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox serverGroups;
        private System.Windows.Forms.ComboBox cboSGroup;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnDetail;
    }
}

