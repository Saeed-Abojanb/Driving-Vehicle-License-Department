namespace DVLD.International_License
{
	partial class frmIssueInternationalLicense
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
			this.label1 = new System.Windows.Forms.Label();
			this.ctrlIssueInternationalLicense1 = new DVLD.International_Controls.ctrlIssueInternationalLicense();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.Firebrick;
			this.label1.Location = new System.Drawing.Point(273, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(392, 29);
			this.label1.TabIndex = 0;
			this.label1.Text = "International License Application";
			// 
			// ctrlIssueInternationalLicense1
			// 
			this.ctrlIssueInternationalLicense1.Location = new System.Drawing.Point(12, 41);
			this.ctrlIssueInternationalLicense1.Name = "ctrlIssueInternationalLicense1";
			this.ctrlIssueInternationalLicense1.Size = new System.Drawing.Size(890, 662);
			this.ctrlIssueInternationalLicense1.TabIndex = 1;
			// 
			// frmIssueInternationalLicense
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(907, 704);
			this.Controls.Add(this.ctrlIssueInternationalLicense1);
			this.Controls.Add(this.label1);
			this.Name = "frmIssueInternationalLicense";
			this.Text = "Issue International License";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private International_Controls.ctrlIssueInternationalLicense ctrlIssueInternationalLicense1;
	}
}