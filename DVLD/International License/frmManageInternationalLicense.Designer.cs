namespace DVLD.International_License
{
	partial class frmManageInternationalLicense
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageInternationalLicense));
			this.label1 = new System.Windows.Forms.Label();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.dgvInternationalLicense = new System.Windows.Forms.DataGridView();
			this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.showPersonDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.showLicenseDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.showPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.lbRecord = new System.Windows.Forms.Label();
			this.btnAddNewLocal = new System.Windows.Forms.Button();
			this.label3 = new System.Windows.Forms.Label();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.txtSearch = new System.Windows.Forms.TextBox();
			this.cmbStatus = new System.Windows.Forms.ComboBox();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.pictureBox2 = new System.Windows.Forms.PictureBox();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicense)).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.Firebrick;
			this.label1.Location = new System.Drawing.Point(396, 129);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(392, 29);
			this.label1.TabIndex = 0;
			this.label1.Text = "International License Application";
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.dgvInternationalLicense);
			this.groupBox1.Location = new System.Drawing.Point(12, 198);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(1129, 292);
			this.groupBox1.TabIndex = 1;
			this.groupBox1.TabStop = false;
			// 
			// dgvInternationalLicense
			// 
			this.dgvInternationalLicense.AllowUserToAddRows = false;
			this.dgvInternationalLicense.AllowUserToDeleteRows = false;
			this.dgvInternationalLicense.BackgroundColor = System.Drawing.Color.White;
			this.dgvInternationalLicense.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvInternationalLicense.ContextMenuStrip = this.contextMenuStrip1;
			this.dgvInternationalLicense.Location = new System.Drawing.Point(17, 16);
			this.dgvInternationalLicense.Name = "dgvInternationalLicense";
			this.dgvInternationalLicense.ReadOnly = true;
			this.dgvInternationalLicense.Size = new System.Drawing.Size(1096, 254);
			this.dgvInternationalLicense.TabIndex = 0;
			// 
			// contextMenuStrip1
			// 
			this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showPersonDetailsToolStripMenuItem,
            this.showLicenseDetailsToolStripMenuItem,
            this.showPToolStripMenuItem});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new System.Drawing.Size(226, 92);
			// 
			// showPersonDetailsToolStripMenuItem
			// 
			this.showPersonDetailsToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("showPersonDetailsToolStripMenuItem.Image")));
			this.showPersonDetailsToolStripMenuItem.Name = "showPersonDetailsToolStripMenuItem";
			this.showPersonDetailsToolStripMenuItem.Size = new System.Drawing.Size(225, 22);
			this.showPersonDetailsToolStripMenuItem.Text = "Show Person Details";
			this.showPersonDetailsToolStripMenuItem.Click += new System.EventHandler(this.showPersonDetailsToolStripMenuItem_Click);
			// 
			// showLicenseDetailsToolStripMenuItem
			// 
			this.showLicenseDetailsToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("showLicenseDetailsToolStripMenuItem.Image")));
			this.showLicenseDetailsToolStripMenuItem.Name = "showLicenseDetailsToolStripMenuItem";
			this.showLicenseDetailsToolStripMenuItem.Size = new System.Drawing.Size(225, 22);
			this.showLicenseDetailsToolStripMenuItem.Text = "Show License Details";
			this.showLicenseDetailsToolStripMenuItem.Click += new System.EventHandler(this.showLicenseDetailsToolStripMenuItem_Click);
			// 
			// showPToolStripMenuItem
			// 
			this.showPToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("showPToolStripMenuItem.Image")));
			this.showPToolStripMenuItem.Name = "showPToolStripMenuItem";
			this.showPToolStripMenuItem.Size = new System.Drawing.Size(225, 22);
			this.showPToolStripMenuItem.Text = "Show Person License History";
			this.showPToolStripMenuItem.Click += new System.EventHandler(this.showPToolStripMenuItem_Click);
			// 
			// lbRecord
			// 
			this.lbRecord.AutoSize = true;
			this.lbRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lbRecord.Location = new System.Drawing.Point(38, 493);
			this.lbRecord.Name = "lbRecord";
			this.lbRecord.Size = new System.Drawing.Size(67, 20);
			this.lbRecord.TabIndex = 2;
			this.lbRecord.Text = "Record";
			// 
			// btnAddNewLocal
			// 
			this.btnAddNewLocal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAddNewLocal.Image = ((System.Drawing.Image)(resources.GetObject("btnAddNewLocal.Image")));
			this.btnAddNewLocal.Location = new System.Drawing.Point(1061, 131);
			this.btnAddNewLocal.Name = "btnAddNewLocal";
			this.btnAddNewLocal.Size = new System.Drawing.Size(64, 64);
			this.btnAddNewLocal.TabIndex = 3;
			this.btnAddNewLocal.UseVisualStyleBackColor = true;
			this.btnAddNewLocal.Click += new System.EventHandler(this.btnAddNewLocal_Click);
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(25, 175);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(75, 20);
			this.label3.TabIndex = 4;
			this.label3.Text = "Filter By";
			// 
			// comboBox1
			// 
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[] {
            "Nope",
            "Int.LicenseID",
            "ApplicationID",
            "DriverID",
            "L.LicenseID",
            "Issue Date",
            "Expiration Date",
            "Status"});
			this.comboBox1.Location = new System.Drawing.Point(123, 177);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(126, 21);
			this.comboBox1.TabIndex = 5;
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			// 
			// txtSearch
			// 
			this.txtSearch.Location = new System.Drawing.Point(274, 178);
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.Size = new System.Drawing.Size(138, 20);
			this.txtSearch.TabIndex = 6;
			this.txtSearch.Visible = false;
			this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
			// 
			// cmbStatus
			// 
			this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbStatus.FormattingEnabled = true;
			this.cmbStatus.Items.AddRange(new object[] {
            "All",
            "Active",
            "Not Active"});
			this.cmbStatus.Location = new System.Drawing.Point(274, 177);
			this.cmbStatus.Name = "cmbStatus";
			this.cmbStatus.Size = new System.Drawing.Size(138, 21);
			this.cmbStatus.TabIndex = 7;
			this.cmbStatus.Visible = false;
			this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(521, 12);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(100, 100);
			this.pictureBox1.TabIndex = 9;
			this.pictureBox1.TabStop = false;
			// 
			// pictureBox2
			// 
			this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
			this.pictureBox2.Location = new System.Drawing.Point(608, 42);
			this.pictureBox2.Name = "pictureBox2";
			this.pictureBox2.Size = new System.Drawing.Size(32, 32);
			this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox2.TabIndex = 10;
			this.pictureBox2.TabStop = false;
			// 
			// frmManageInternationalLicense
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1153, 522);
			this.Controls.Add(this.pictureBox2);
			this.Controls.Add(this.pictureBox1);
			this.Controls.Add(this.cmbStatus);
			this.Controls.Add(this.txtSearch);
			this.Controls.Add(this.comboBox1);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.btnAddNewLocal);
			this.Controls.Add(this.lbRecord);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.label1);
			this.Name = "frmManageInternationalLicense";
			this.Text = "International Driving License Application";
			this.Load += new System.EventHandler(this.frmManageInternationalLicense_Load);
			this.groupBox1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicense)).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.DataGridView dgvInternationalLicense;
		private System.Windows.Forms.Label lbRecord;
		private System.Windows.Forms.Button btnAddNewLocal;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.ComboBox comboBox1;
		private System.Windows.Forms.TextBox txtSearch;
		private System.Windows.Forms.ComboBox cmbStatus;
		private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.PictureBox pictureBox2;
		private System.Windows.Forms.ToolStripMenuItem showPersonDetailsToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem showLicenseDetailsToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem showPToolStripMenuItem;
	}
}