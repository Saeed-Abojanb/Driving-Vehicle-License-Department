namespace DVLD.Tests
{
	partial class frmStreet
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStreet));
			this.label1 = new System.Windows.Forms.Label();
			this.dgvAppointment = new System.Windows.Forms.DataGridView();
			this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.takeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.edetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.label2 = new System.Windows.Forms.Label();
			this.lbRecord = new System.Windows.Forms.Label();
			this.btnClose = new System.Windows.Forms.Button();
			this.btnAddVisionTest = new System.Windows.Forms.Button();
			this.ctrlApplicationDetails1 = new DVLD.Application_Controls.ctrlApplicationDetails();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)(this.dgvAppointment)).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.Firebrick;
			this.label1.Location = new System.Drawing.Point(341, 119);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(320, 29);
			this.label1.TabIndex = 1;
			this.label1.Text = "Driving Test Appointments";
			// 
			// dgvAppointment
			// 
			this.dgvAppointment.AllowUserToAddRows = false;
			this.dgvAppointment.AllowUserToDeleteRows = false;
			this.dgvAppointment.BackgroundColor = System.Drawing.Color.White;
			this.dgvAppointment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvAppointment.ContextMenuStrip = this.contextMenuStrip1;
			this.dgvAppointment.Location = new System.Drawing.Point(15, 512);
			this.dgvAppointment.Name = "dgvAppointment";
			this.dgvAppointment.ReadOnly = true;
			this.dgvAppointment.Size = new System.Drawing.Size(910, 169);
			this.dgvAppointment.TabIndex = 4;
			// 
			// contextMenuStrip1
			// 
			this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.takeToolStripMenuItem,
            this.edetToolStripMenuItem});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new System.Drawing.Size(121, 48);
			// 
			// takeToolStripMenuItem
			// 
			this.takeToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("takeToolStripMenuItem.Image")));
			this.takeToolStripMenuItem.Name = "takeToolStripMenuItem";
			this.takeToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
			this.takeToolStripMenuItem.Text = "Take Test";
			this.takeToolStripMenuItem.Click += new System.EventHandler(this.takeToolStripMenuItem_Click);
			// 
			// edetToolStripMenuItem
			// 
			this.edetToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("edetToolStripMenuItem.Image")));
			this.edetToolStripMenuItem.Name = "edetToolStripMenuItem";
			this.edetToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
			this.edetToolStripMenuItem.Text = "Edit";
			this.edetToolStripMenuItem.Click += new System.EventHandler(this.edetToolStripMenuItem_Click);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(23, 488);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(101, 18);
			this.label2.TabIndex = 5;
			this.label2.Text = "Appointment";
			// 
			// lbRecord
			// 
			this.lbRecord.AutoSize = true;
			this.lbRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lbRecord.Location = new System.Drawing.Point(23, 687);
			this.lbRecord.Name = "lbRecord";
			this.lbRecord.Size = new System.Drawing.Size(63, 18);
			this.lbRecord.TabIndex = 6;
			this.lbRecord.Text = "Record";
			// 
			// btnClose
			// 
			this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnClose.Location = new System.Drawing.Point(824, 687);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size(101, 36);
			this.btnClose.TabIndex = 7;
			this.btnClose.Text = "Close";
			this.btnClose.UseVisualStyleBackColor = true;
			this.btnClose.Click += new System.EventHandler(this.button1_Click);
			// 
			// btnAddVisionTest
			// 
			this.btnAddVisionTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAddVisionTest.Image = ((System.Drawing.Image)(resources.GetObject("btnAddVisionTest.Image")));
			this.btnAddVisionTest.Location = new System.Drawing.Point(844, 463);
			this.btnAddVisionTest.Name = "btnAddVisionTest";
			this.btnAddVisionTest.Size = new System.Drawing.Size(72, 43);
			this.btnAddVisionTest.TabIndex = 8;
			this.btnAddVisionTest.UseVisualStyleBackColor = true;
			this.btnAddVisionTest.Click += new System.EventHandler(this.btnAddVisionTest_Click);
			// 
			// ctrlApplicationDetails1
			// 
			this.ctrlApplicationDetails1.Location = new System.Drawing.Point(15, 151);
			this.ctrlApplicationDetails1.Name = "ctrlApplicationDetails1";
			this.ctrlApplicationDetails1.Size = new System.Drawing.Size(910, 306);
			this.ctrlApplicationDetails1.TabIndex = 3;
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(448, 12);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(100, 100);
			this.pictureBox1.TabIndex = 2;
			this.pictureBox1.TabStop = false;
			// 
			// frmStreet
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(937, 735);
			this.Controls.Add(this.btnAddVisionTest);
			this.Controls.Add(this.btnClose);
			this.Controls.Add(this.lbRecord);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.dgvAppointment);
			this.Controls.Add(this.ctrlApplicationDetails1);
			this.Controls.Add(this.pictureBox1);
			this.Controls.Add(this.label1);
			this.Name = "frmStreet";
			this.Text = "Vision Test";
			this.Load += new System.EventHandler(this.frmVisionTest_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvAppointment)).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.PictureBox pictureBox1;
		private Application_Controls.ctrlApplicationDetails ctrlApplicationDetails1;
		private System.Windows.Forms.DataGridView dgvAppointment;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label lbRecord;
		private System.Windows.Forms.Button btnClose;
		private System.Windows.Forms.Button btnAddVisionTest;
		private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
		private System.Windows.Forms.ToolStripMenuItem takeToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem edetToolStripMenuItem;
	}
}