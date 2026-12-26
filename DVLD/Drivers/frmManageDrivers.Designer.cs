namespace DVLD.Drivers
{
	partial class frmManageDrivers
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageDrivers));
			this.label1 = new System.Windows.Forms.Label();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.dgvDrivers = new System.Windows.Forms.DataGridView();
			this.labelRecord = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.cmbFilterBy = new System.Windows.Forms.ComboBox();
			this.txtSearch = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvDrivers)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.Firebrick;
			this.label1.Location = new System.Drawing.Point(505, 198);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(219, 31);
			this.label1.TabIndex = 0;
			this.label1.Text = "Manage Drivers";
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(524, 12);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(200, 150);
			this.pictureBox1.TabIndex = 1;
			this.pictureBox1.TabStop = false;
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.dgvDrivers);
			this.groupBox1.Location = new System.Drawing.Point(12, 299);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(1124, 304);
			this.groupBox1.TabIndex = 2;
			this.groupBox1.TabStop = false;
			// 
			// dgvDrivers
			// 
			this.dgvDrivers.AllowUserToAddRows = false;
			this.dgvDrivers.AllowUserToDeleteRows = false;
			this.dgvDrivers.BackgroundColor = System.Drawing.Color.White;
			this.dgvDrivers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvDrivers.Location = new System.Drawing.Point(18, 19);
			this.dgvDrivers.Name = "dgvDrivers";
			this.dgvDrivers.ReadOnly = true;
			this.dgvDrivers.Size = new System.Drawing.Size(1079, 259);
			this.dgvDrivers.TabIndex = 0;
			// 
			// labelRecord
			// 
			this.labelRecord.AutoSize = true;
			this.labelRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.labelRecord.Location = new System.Drawing.Point(37, 606);
			this.labelRecord.Name = "labelRecord";
			this.labelRecord.Size = new System.Drawing.Size(67, 20);
			this.labelRecord.TabIndex = 3;
			this.labelRecord.Text = "Record";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(27, 274);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(85, 20);
			this.label2.TabIndex = 4;
			this.label2.Text = "Filter By :";
			// 
			// cmbFilterBy
			// 
			this.cmbFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbFilterBy.FormattingEnabled = true;
			this.cmbFilterBy.Items.AddRange(new object[] {
            "Nope",
            "Driver ID",
            "Person ID",
            "National No",
            "Full Name"});
			this.cmbFilterBy.Location = new System.Drawing.Point(133, 272);
			this.cmbFilterBy.Name = "cmbFilterBy";
			this.cmbFilterBy.Size = new System.Drawing.Size(142, 21);
			this.cmbFilterBy.TabIndex = 5;
			this.cmbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cmbFilterBy_SelectedIndexChanged);
			// 
			// txtSearch
			// 
			this.txtSearch.Location = new System.Drawing.Point(294, 272);
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.Size = new System.Drawing.Size(136, 20);
			this.txtSearch.TabIndex = 6;
			this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
			this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
			this.txtSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearch_KeyPress);
			// 
			// frmManageDrivers
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1141, 682);
			this.Controls.Add(this.txtSearch);
			this.Controls.Add(this.cmbFilterBy);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.labelRecord);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.pictureBox1);
			this.Controls.Add(this.label1);
			this.Name = "frmManageDrivers";
			this.Text = "Manage Drivers";
			this.Load += new System.EventHandler(this.frmManageDrivers_Load);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.groupBox1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvDrivers)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.DataGridView dgvDrivers;
		private System.Windows.Forms.Label labelRecord;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.ComboBox cmbFilterBy;
		private System.Windows.Forms.TextBox txtSearch;
	}
}