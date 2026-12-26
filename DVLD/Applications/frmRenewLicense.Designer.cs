namespace DVLD.Applications
{
	partial class frmRenewLicense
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
			this.ctrlRenewApp1 = new DVLD.Application_Controls.ctrlRenewApp();
			this.label1 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// ctrlRenewApp1
			// 
			this.ctrlRenewApp1.Location = new System.Drawing.Point(12, 78);
			this.ctrlRenewApp1.Name = "ctrlRenewApp1";
			this.ctrlRenewApp1.Size = new System.Drawing.Size(891, 670);
			this.ctrlRenewApp1.TabIndex = 0;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.Firebrick;
			this.label1.Location = new System.Drawing.Point(310, 22);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(281, 29);
			this.label1.TabIndex = 1;
			this.label1.Text = "Renew Driving License";
			// 
			// frmRenewLicense
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(908, 749);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.ctrlRenewApp1);
			this.Name = "frmRenewLicense";
			this.Text = "Renew License";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private Application_Controls.ctrlRenewApp ctrlRenewApp1;
		private System.Windows.Forms.Label label1;
	}
}