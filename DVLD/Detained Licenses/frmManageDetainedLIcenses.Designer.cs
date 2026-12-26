namespace DVLD.Detained_Licenses
{
	partial class frmManageDetainedLIcenses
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageDetainedLIcenses));
			this.label1 = new System.Windows.Forms.Label();
			this.dgvDetainedLicenses = new System.Windows.Forms.DataGridView();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.label2 = new System.Windows.Forms.Label();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.txtSearch = new System.Windows.Forms.TextBox();
			this.lbRecord = new System.Windows.Forms.Label();
			this.btnDetaind = new System.Windows.Forms.Button();
			this.btnRelease = new System.Windows.Forms.Button();
			this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.showPersonInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.showLicenseInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.showLicensePersonHistoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.releaseDetainedLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			((System.ComponentModel.ISupportInitialize)(this.dgvDetainedLicenses)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.Firebrick;
			this.label1.Location = new System.Drawing.Point(426, 134);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(277, 29);
			this.label1.TabIndex = 0;
			this.label1.Text = "List Detained Licenses";
			// 
			// dgvDetainedLicenses
			// 
			this.dgvDetainedLicenses.AllowUserToAddRows = false;
			this.dgvDetainedLicenses.AllowUserToDeleteRows = false;
			this.dgvDetainedLicenses.BackgroundColor = System.Drawing.Color.White;
			this.dgvDetainedLicenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvDetainedLicenses.Location = new System.Drawing.Point(2, 249);
			this.dgvDetainedLicenses.Name = "dgvDetainedLicenses";
			this.dgvDetainedLicenses.ReadOnly = true;
			this.dgvDetainedLicenses.Size = new System.Drawing.Size(1049, 217);
			this.dgvDetainedLicenses.TabIndex = 2;
			this.dgvDetainedLicenses.SelectionChanged += new System.EventHandler(this.dgvDetainedLicenses_SelectionChanged);
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(492, 6);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(125, 125);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 1;
			this.pictureBox1.TabStop = false;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(12, 222);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(92, 24);
			this.label2.TabIndex = 3;
			this.label2.Text = "Filter By:";
			// 
			// comboBox1
			// 
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[] {
            "Nope",
            "DetainID",
            "LicenseID",
            "IsReleased",
            "FullName",
            "NationalNo"});
			this.comboBox1.Location = new System.Drawing.Point(110, 222);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(140, 21);
			this.comboBox1.TabIndex = 4;
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			// 
			// txtSearch
			// 
			this.txtSearch.Location = new System.Drawing.Point(268, 222);
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.Size = new System.Drawing.Size(143, 20);
			this.txtSearch.TabIndex = 5;
			this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
			// 
			// lbRecord
			// 
			this.lbRecord.AutoSize = true;
			this.lbRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lbRecord.Location = new System.Drawing.Point(12, 473);
			this.lbRecord.Name = "lbRecord";
			this.lbRecord.Size = new System.Drawing.Size(78, 24);
			this.lbRecord.TabIndex = 6;
			this.lbRecord.Text = "Record";
			// 
			// btnDetaind
			// 
			this.btnDetaind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnDetaind.Image = ((System.Drawing.Image)(resources.GetObject("btnDetaind.Image")));
			this.btnDetaind.Location = new System.Drawing.Point(987, 182);
			this.btnDetaind.Name = "btnDetaind";
			this.btnDetaind.Size = new System.Drawing.Size(64, 64);
			this.btnDetaind.TabIndex = 7;
			this.btnDetaind.UseVisualStyleBackColor = true;
			this.btnDetaind.Click += new System.EventHandler(this.btnDetaind_Click);
			// 
			// btnRelease
			// 
			this.btnRelease.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnRelease.Image = ((System.Drawing.Image)(resources.GetObject("btnRelease.Image")));
			this.btnRelease.Location = new System.Drawing.Point(900, 182);
			this.btnRelease.Name = "btnRelease";
			this.btnRelease.Size = new System.Drawing.Size(64, 64);
			this.btnRelease.TabIndex = 8;
			this.btnRelease.UseVisualStyleBackColor = true;
			this.btnRelease.Click += new System.EventHandler(this.btnRelease_Click);
			// 
			// contextMenuStrip1
			// 
			this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showPersonInfoToolStripMenuItem,
            this.showLicenseInfoToolStripMenuItem,
            this.showLicensePersonHistoryToolStripMenuItem,
            this.releaseDetainedLicenseToolStripMenuItem});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new System.Drawing.Size(226, 92);
			// 
			// showPersonInfoToolStripMenuItem
			// 
			this.showPersonInfoToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("showPersonInfoToolStripMenuItem.Image")));
			this.showPersonInfoToolStripMenuItem.Name = "showPersonInfoToolStripMenuItem";
			this.showPersonInfoToolStripMenuItem.Size = new System.Drawing.Size(225, 22);
			this.showPersonInfoToolStripMenuItem.Text = "Show Person Info";
			this.showPersonInfoToolStripMenuItem.Click += new System.EventHandler(this.showPersonInfoToolStripMenuItem_Click);
			// 
			// showLicenseInfoToolStripMenuItem
			// 
			this.showLicenseInfoToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("showLicenseInfoToolStripMenuItem.Image")));
			this.showLicenseInfoToolStripMenuItem.Name = "showLicenseInfoToolStripMenuItem";
			this.showLicenseInfoToolStripMenuItem.Size = new System.Drawing.Size(225, 22);
			this.showLicenseInfoToolStripMenuItem.Text = "Show License Info";
			this.showLicenseInfoToolStripMenuItem.Click += new System.EventHandler(this.showLicenseInfoToolStripMenuItem_Click);
			// 
			// showLicensePersonHistoryToolStripMenuItem
			// 
			this.showLicensePersonHistoryToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("showLicensePersonHistoryToolStripMenuItem.Image")));
			this.showLicensePersonHistoryToolStripMenuItem.Name = "showLicensePersonHistoryToolStripMenuItem";
			this.showLicensePersonHistoryToolStripMenuItem.Size = new System.Drawing.Size(225, 22);
			this.showLicensePersonHistoryToolStripMenuItem.Text = "Show License Person History";
			this.showLicensePersonHistoryToolStripMenuItem.Click += new System.EventHandler(this.showLicensePersonHistoryToolStripMenuItem_Click);
			// 
			// releaseDetainedLicenseToolStripMenuItem
			// 
			this.releaseDetainedLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("releaseDetainedLicenseToolStripMenuItem.Image")));
			this.releaseDetainedLicenseToolStripMenuItem.Name = "releaseDetainedLicenseToolStripMenuItem";
			this.releaseDetainedLicenseToolStripMenuItem.Size = new System.Drawing.Size(225, 22);
			this.releaseDetainedLicenseToolStripMenuItem.Text = "Release Detained License";
			this.releaseDetainedLicenseToolStripMenuItem.Click += new System.EventHandler(this.releaseDetainedLicenseToolStripMenuItem_Click);
			// 
			// frmManageDetainedLIcenses
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1063, 506);
			this.Controls.Add(this.btnRelease);
			this.Controls.Add(this.btnDetaind);
			this.Controls.Add(this.lbRecord);
			this.Controls.Add(this.txtSearch);
			this.Controls.Add(this.comboBox1);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.dgvDetainedLicenses);
			this.Controls.Add(this.pictureBox1);
			this.Controls.Add(this.label1);
			this.Name = "frmManageDetainedLIcenses";
			this.Text = "Manage Detained LIcenses";
			this.Load += new System.EventHandler(this.frmManageDetainedLIcenses_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvDetainedLicenses)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.DataGridView dgvDetainedLicenses;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.ComboBox comboBox1;
		private System.Windows.Forms.TextBox txtSearch;
		private System.Windows.Forms.Label lbRecord;
		private System.Windows.Forms.Button btnDetaind;
		private System.Windows.Forms.Button btnRelease;
		private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
		private System.Windows.Forms.ToolStripMenuItem showPersonInfoToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem showLicenseInfoToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem showLicensePersonHistoryToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem releaseDetainedLicenseToolStripMenuItem;
	}
}