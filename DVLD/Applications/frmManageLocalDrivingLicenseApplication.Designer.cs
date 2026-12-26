namespace DVLD
{
	partial class frmManageLocalDrivingLicenseApplication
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageLocalDrivingLicenseApplication));
			this.label1 = new System.Windows.Forms.Label();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.dgvLocalDrivingLicense = new System.Windows.Forms.DataGridView();
			this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.showApplicationInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.editApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.deleteApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.cancelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.aToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.visionTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.WrittenTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.streetTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.issueDrivingLicenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.showLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.showPersonLicenseHistoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.labelRecord = new System.Windows.Forms.Label();
			this.btnAddNewLocal = new System.Windows.Forms.Button();
			this.label3 = new System.Windows.Forms.Label();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.txtSearch = new System.Windows.Forms.TextBox();
			this.cmbStatus = new System.Windows.Forms.ComboBox();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.pictureBox2 = new System.Windows.Forms.PictureBox();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvLocalDrivingLicense)).BeginInit();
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
			this.label1.Location = new System.Drawing.Point(325, 129);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(500, 29);
			this.label1.TabIndex = 0;
			this.label1.Text = "Manage Local Driving License Application";
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.dgvLocalDrivingLicense);
			this.groupBox1.Location = new System.Drawing.Point(12, 198);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(1129, 292);
			this.groupBox1.TabIndex = 1;
			this.groupBox1.TabStop = false;
			// 
			// dgvLocalDrivingLicense
			// 
			this.dgvLocalDrivingLicense.AllowUserToAddRows = false;
			this.dgvLocalDrivingLicense.AllowUserToDeleteRows = false;
			this.dgvLocalDrivingLicense.BackgroundColor = System.Drawing.Color.White;
			this.dgvLocalDrivingLicense.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvLocalDrivingLicense.ContextMenuStrip = this.contextMenuStrip1;
			this.dgvLocalDrivingLicense.Location = new System.Drawing.Point(17, 16);
			this.dgvLocalDrivingLicense.Name = "dgvLocalDrivingLicense";
			this.dgvLocalDrivingLicense.ReadOnly = true;
			this.dgvLocalDrivingLicense.Size = new System.Drawing.Size(1096, 254);
			this.dgvLocalDrivingLicense.TabIndex = 0;
			this.dgvLocalDrivingLicense.SelectionChanged += new System.EventHandler(this.dgvLocalDrivingLicense_SelectionChanged);
			// 
			// contextMenuStrip1
			// 
			this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showApplicationInfoToolStripMenuItem,
            this.editApplicationToolStripMenuItem,
            this.deleteApplicationToolStripMenuItem,
            this.cancelToolStripMenuItem,
            this.aToolStripMenuItem,
            this.issueDrivingLicenToolStripMenuItem,
            this.showLicenseToolStripMenuItem,
            this.showPersonLicenseHistoryToolStripMenuItem});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new System.Drawing.Size(247, 202);
			// 
			// showApplicationInfoToolStripMenuItem
			// 
			this.showApplicationInfoToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("showApplicationInfoToolStripMenuItem.Image")));
			this.showApplicationInfoToolStripMenuItem.Name = "showApplicationInfoToolStripMenuItem";
			this.showApplicationInfoToolStripMenuItem.Size = new System.Drawing.Size(246, 22);
			this.showApplicationInfoToolStripMenuItem.Text = "Show Application Info";
			// 
			// editApplicationToolStripMenuItem
			// 
			this.editApplicationToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("editApplicationToolStripMenuItem.Image")));
			this.editApplicationToolStripMenuItem.Name = "editApplicationToolStripMenuItem";
			this.editApplicationToolStripMenuItem.Size = new System.Drawing.Size(246, 22);
			this.editApplicationToolStripMenuItem.Text = "Edit Application";
			// 
			// deleteApplicationToolStripMenuItem
			// 
			this.deleteApplicationToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("deleteApplicationToolStripMenuItem.Image")));
			this.deleteApplicationToolStripMenuItem.Name = "deleteApplicationToolStripMenuItem";
			this.deleteApplicationToolStripMenuItem.Size = new System.Drawing.Size(246, 22);
			this.deleteApplicationToolStripMenuItem.Text = "Delete Application";
			this.deleteApplicationToolStripMenuItem.Click += new System.EventHandler(this.deleteApplicationToolStripMenuItem_Click);
			// 
			// cancelToolStripMenuItem
			// 
			this.cancelToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("cancelToolStripMenuItem.Image")));
			this.cancelToolStripMenuItem.Name = "cancelToolStripMenuItem";
			this.cancelToolStripMenuItem.Size = new System.Drawing.Size(246, 22);
			this.cancelToolStripMenuItem.Text = "Cancel Application";
			this.cancelToolStripMenuItem.Click += new System.EventHandler(this.cancelToolStripMenuItem_Click);
			// 
			// aToolStripMenuItem
			// 
			this.aToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.visionTestToolStripMenuItem,
            this.WrittenTestToolStripMenuItem,
            this.streetTestToolStripMenuItem});
			this.aToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("aToolStripMenuItem.Image")));
			this.aToolStripMenuItem.Name = "aToolStripMenuItem";
			this.aToolStripMenuItem.Size = new System.Drawing.Size(246, 22);
			this.aToolStripMenuItem.Text = "Sechdgule Test";
			// 
			// visionTestToolStripMenuItem
			// 
			this.visionTestToolStripMenuItem.Enabled = false;
			this.visionTestToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("visionTestToolStripMenuItem.Image")));
			this.visionTestToolStripMenuItem.Name = "visionTestToolStripMenuItem";
			this.visionTestToolStripMenuItem.Size = new System.Drawing.Size(132, 22);
			this.visionTestToolStripMenuItem.Text = "Vision Test ";
			this.visionTestToolStripMenuItem.Click += new System.EventHandler(this.visionTestToolStripMenuItem_Click);
			// 
			// WrittenTestToolStripMenuItem
			// 
			this.WrittenTestToolStripMenuItem.Enabled = false;
			this.WrittenTestToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("WrittenTestToolStripMenuItem.Image")));
			this.WrittenTestToolStripMenuItem.Name = "WrittenTestToolStripMenuItem";
			this.WrittenTestToolStripMenuItem.Size = new System.Drawing.Size(132, 22);
			this.WrittenTestToolStripMenuItem.Text = "Writen Test";
			this.WrittenTestToolStripMenuItem.Click += new System.EventHandler(this.WrittenTestToolStripMenuItem_Click);
			// 
			// streetTestToolStripMenuItem
			// 
			this.streetTestToolStripMenuItem.Enabled = false;
			this.streetTestToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("streetTestToolStripMenuItem.Image")));
			this.streetTestToolStripMenuItem.Name = "streetTestToolStripMenuItem";
			this.streetTestToolStripMenuItem.Size = new System.Drawing.Size(132, 22);
			this.streetTestToolStripMenuItem.Text = "Street Test";
			this.streetTestToolStripMenuItem.Click += new System.EventHandler(this.streetTestToolStripMenuItem_Click);
			// 
			// issueDrivingLicenToolStripMenuItem
			// 
			this.issueDrivingLicenToolStripMenuItem.Enabled = false;
			this.issueDrivingLicenToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("issueDrivingLicenToolStripMenuItem.Image")));
			this.issueDrivingLicenToolStripMenuItem.Name = "issueDrivingLicenToolStripMenuItem";
			this.issueDrivingLicenToolStripMenuItem.Size = new System.Drawing.Size(246, 22);
			this.issueDrivingLicenToolStripMenuItem.Text = "Issue Driving Licence (First Time)";
			this.issueDrivingLicenToolStripMenuItem.Click += new System.EventHandler(this.issueDrivingLicenToolStripMenuItem_Click);
			// 
			// showLicenseToolStripMenuItem
			// 
			this.showLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("showLicenseToolStripMenuItem.Image")));
			this.showLicenseToolStripMenuItem.Name = "showLicenseToolStripMenuItem";
			this.showLicenseToolStripMenuItem.Size = new System.Drawing.Size(246, 22);
			this.showLicenseToolStripMenuItem.Text = "Show License";
			this.showLicenseToolStripMenuItem.Click += new System.EventHandler(this.showLicenseToolStripMenuItem_Click);
			// 
			// showPersonLicenseHistoryToolStripMenuItem
			// 
			this.showPersonLicenseHistoryToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("showPersonLicenseHistoryToolStripMenuItem.Image")));
			this.showPersonLicenseHistoryToolStripMenuItem.Name = "showPersonLicenseHistoryToolStripMenuItem";
			this.showPersonLicenseHistoryToolStripMenuItem.Size = new System.Drawing.Size(246, 22);
			this.showPersonLicenseHistoryToolStripMenuItem.Text = "Show Person License History";
			// 
			// labelRecord
			// 
			this.labelRecord.AutoSize = true;
			this.labelRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.labelRecord.Location = new System.Drawing.Point(38, 493);
			this.labelRecord.Name = "labelRecord";
			this.labelRecord.Size = new System.Drawing.Size(67, 20);
			this.labelRecord.TabIndex = 2;
			this.labelRecord.Text = "Record";
			// 
			// btnAddNewLocal
			// 
			this.btnAddNewLocal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAddNewLocal.Image = ((System.Drawing.Image)(resources.GetObject("btnAddNewLocal.Image")));
			this.btnAddNewLocal.Location = new System.Drawing.Point(1061, 94);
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
            "L.D.L ApplID",
            "National No",
            "Full Name",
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
            "New",
            "Cancelld",
            "Completed"});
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
			this.pictureBox2.TabIndex = 10;
			this.pictureBox2.TabStop = false;
			// 
			// frmManageLocalDrivingLicenseApplication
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
			this.Controls.Add(this.labelRecord);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.label1);
			this.Name = "frmManageLocalDrivingLicenseApplication";
			this.Text = "Manage Local Driving License Application";
			this.Load += new System.EventHandler(this.frmManageLocalDrivingLicenseApplication_Load);
			this.groupBox1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvLocalDrivingLicense)).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.DataGridView dgvLocalDrivingLicense;
		private System.Windows.Forms.Label labelRecord;
		private System.Windows.Forms.Button btnAddNewLocal;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.ComboBox comboBox1;
		private System.Windows.Forms.TextBox txtSearch;
		private System.Windows.Forms.ComboBox cmbStatus;
		private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.PictureBox pictureBox2;
		private System.Windows.Forms.ToolStripMenuItem showApplicationInfoToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem editApplicationToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem deleteApplicationToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem cancelToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem aToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem issueDrivingLicenToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem showLicenseToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem showPersonLicenseHistoryToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem visionTestToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem WrittenTestToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem streetTestToolStripMenuItem;
	}
}