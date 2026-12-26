namespace DVLD.Tests
{
	partial class frmScheduleTest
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmScheduleTest));
			this.ctrlScheduleTest1 = new DVLD.TestControls.ctrlScheduleTest();
			this.button1 = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// ctrlScheduleTest1
			// 
			this.ctrlScheduleTest1.Location = new System.Drawing.Point(16, 12);
			this.ctrlScheduleTest1.Name = "ctrlScheduleTest1";
			this.ctrlScheduleTest1.Size = new System.Drawing.Size(468, 612);
			this.ctrlScheduleTest1.TabIndex = 0;
			// 
			// button1
			// 
			this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.Location = new System.Drawing.Point(179, 640);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(98, 36);
			this.button1.TabIndex = 1;
			this.button1.Text = "Close";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// frmScheduleTest
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(496, 688);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.ctrlScheduleTest1);
			this.Name = "frmScheduleTest";
			this.Text = "Schedule Test";
			this.ResumeLayout(false);

		}

		#endregion

		private TestControls.ctrlScheduleTest ctrlScheduleTest1;
		private System.Windows.Forms.Button button1;
	}
}