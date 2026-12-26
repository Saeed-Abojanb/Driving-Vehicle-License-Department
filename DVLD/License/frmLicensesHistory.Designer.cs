namespace DVLD.License
{
	partial class frmLicensesHistory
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLicensesHistory));
			this.ctrlPersonDetailsWithFind1 = new DVLD.People_Controls.ctrlPersonDetailsWithFind();
			this.label1 = new System.Windows.Forms.Label();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.tabControl1 = new System.Windows.Forms.TabControl();
			this.tabPage1 = new System.Windows.Forms.TabPage();
			this.tabPage2 = new System.Windows.Forms.TabPage();
			this.dgvLocalLicense = new System.Windows.Forms.DataGridView();
			this.dgvInternatioinalLicens = new System.Windows.Forms.DataGridView();
			this.lbRecord = new System.Windows.Forms.Label();
			this.btnClose = new System.Windows.Forms.Button();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.groupBox1.SuspendLayout();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			this.tabPage2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvLocalLicense)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.dgvInternatioinalLicens)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// ctrlPersonDetailsWithFind1
			// 
			this.ctrlPersonDetailsWithFind1.Location = new System.Drawing.Point(311, 41);
			this.ctrlPersonDetailsWithFind1.Name = "ctrlPersonDetailsWithFind1";
			this.ctrlPersonDetailsWithFind1.Size = new System.Drawing.Size(856, 390);
			this.ctrlPersonDetailsWithFind1.TabIndex = 0;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.Firebrick;
			this.label1.Location = new System.Drawing.Point(464, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(192, 29);
			this.label1.TabIndex = 1;
			this.label1.Text = "License History";
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.tabControl1);
			this.groupBox1.Location = new System.Drawing.Point(12, 428);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(1165, 282);
			this.groupBox1.TabIndex = 2;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Driver\'s Licenses";
			// 
			// tabControl1
			// 
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Controls.Add(this.tabPage2);
			this.tabControl1.Location = new System.Drawing.Point(6, 24);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new System.Drawing.Size(1153, 257);
			this.tabControl1.TabIndex = 3;
			this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
			// 
			// tabPage1
			// 
			this.tabPage1.Controls.Add(this.dgvLocalLicense);
			this.tabPage1.Location = new System.Drawing.Point(4, 22);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new System.Drawing.Size(1145, 231);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Local ";
			this.tabPage1.UseVisualStyleBackColor = true;
			// 
			// tabPage2
			// 
			this.tabPage2.Controls.Add(this.dgvInternatioinalLicens);
			this.tabPage2.Location = new System.Drawing.Point(4, 22);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new System.Drawing.Size(1145, 259);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "International";
			this.tabPage2.UseVisualStyleBackColor = true;
			// 
			// dgvLocalLicense
			// 
			this.dgvLocalLicense.AllowUserToAddRows = false;
			this.dgvLocalLicense.AllowUserToDeleteRows = false;
			this.dgvLocalLicense.BackgroundColor = System.Drawing.Color.White;
			this.dgvLocalLicense.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvLocalLicense.Location = new System.Drawing.Point(6, 6);
			this.dgvLocalLicense.Name = "dgvLocalLicense";
			this.dgvLocalLicense.ReadOnly = true;
			this.dgvLocalLicense.Size = new System.Drawing.Size(1133, 221);
			this.dgvLocalLicense.TabIndex = 0;
			// 
			// dgvInternatioinalLicens
			// 
			this.dgvInternatioinalLicens.AllowUserToAddRows = false;
			this.dgvInternatioinalLicens.AllowUserToDeleteRows = false;
			this.dgvInternatioinalLicens.BackgroundColor = System.Drawing.Color.White;
			this.dgvInternatioinalLicens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvInternatioinalLicens.Location = new System.Drawing.Point(6, 6);
			this.dgvInternatioinalLicens.Name = "dgvInternatioinalLicens";
			this.dgvInternatioinalLicens.ReadOnly = true;
			this.dgvInternatioinalLicens.Size = new System.Drawing.Size(1133, 222);
			this.dgvInternatioinalLicens.TabIndex = 1;
			// 
			// lbRecord
			// 
			this.lbRecord.AutoSize = true;
			this.lbRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lbRecord.Location = new System.Drawing.Point(38, 712);
			this.lbRecord.Name = "lbRecord";
			this.lbRecord.Size = new System.Drawing.Size(67, 20);
			this.lbRecord.TabIndex = 5;
			this.lbRecord.Text = "Record";
			// 
			// btnClose
			// 
			this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
			this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnClose.Location = new System.Drawing.Point(1066, 712);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size(95, 35);
			this.btnClose.TabIndex = 6;
			this.btnClose.Text = "Close";
			this.btnClose.UseVisualStyleBackColor = true;
			this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(42, 187);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(250, 200);
			this.pictureBox1.TabIndex = 7;
			this.pictureBox1.TabStop = false;
			// 
			// frmLicensesHistory
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1189, 749);
			this.Controls.Add(this.pictureBox1);
			this.Controls.Add(this.btnClose);
			this.Controls.Add(this.lbRecord);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.ctrlPersonDetailsWithFind1);
			this.Name = "frmLicensesHistory";
			this.Text = "Licenses History";
			this.Load += new System.EventHandler(this.frmLicensesHistory_Load);
			this.groupBox1.ResumeLayout(false);
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.tabPage2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvLocalLicense)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.dgvInternatioinalLicens)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private People_Controls.ctrlPersonDetailsWithFind ctrlPersonDetailsWithFind1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.TabControl tabControl1;
		private System.Windows.Forms.TabPage tabPage1;
		private System.Windows.Forms.DataGridView dgvLocalLicense;
		private System.Windows.Forms.TabPage tabPage2;
		private System.Windows.Forms.DataGridView dgvInternatioinalLicens;
		private System.Windows.Forms.Label lbRecord;
		private System.Windows.Forms.Button btnClose;
		private System.Windows.Forms.PictureBox pictureBox1;
	}
}