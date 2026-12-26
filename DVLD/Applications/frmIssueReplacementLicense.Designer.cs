namespace DVLD.Applications
{
	partial class frmIssueReplacementLicense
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
			this.ctrlReplaceForDamegedOfLost1 = new DVLD.Application_Controls.ctrlReplaceForDamegedOfLost();
			this.SuspendLayout();
			// 
			// ctrlReplaceForDamegedOfLost1
			// 
			this.ctrlReplaceForDamegedOfLost1.Location = new System.Drawing.Point(2, 2);
			this.ctrlReplaceForDamegedOfLost1.Name = "ctrlReplaceForDamegedOfLost1";
			this.ctrlReplaceForDamegedOfLost1.Size = new System.Drawing.Size(889, 706);
			this.ctrlReplaceForDamegedOfLost1.TabIndex = 0;
			// 
			// frmIssueReplacementLicense
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(886, 698);
			this.Controls.Add(this.ctrlReplaceForDamegedOfLost1);
			this.Name = "frmIssueReplacementLicense";
			this.Text = "frmIssueReplacementLicense";
			this.ResumeLayout(false);

		}

		#endregion

		private Application_Controls.ctrlReplaceForDamegedOfLost ctrlReplaceForDamegedOfLost1;
	}
}