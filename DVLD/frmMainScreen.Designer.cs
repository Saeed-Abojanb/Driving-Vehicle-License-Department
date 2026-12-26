namespace DVLD
{
    partial class frmMainScreen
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainScreen));
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.applicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.drivingLicenseServesesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.newDrivingLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.localLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.internationalLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.renewDrivingLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.replacementForLostOrDamegdLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.releseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.retakeTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.manageAplicationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.localDrivingLicenseApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.internationalDrivingLicenseApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.detainLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.manageDetainedLicensesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.detainLicenseToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
			this.releaceDetainedLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.manageApplicationTypesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.manageTestTypeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.peopleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.driversToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.usersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.accountSetingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.currentUserInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.changePasswordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.menuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// menuStrip1
			// 
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.applicationToolStripMenuItem,
            this.peopleToolStripMenuItem,
            this.driversToolStripMenuItem,
            this.usersToolStripMenuItem,
            this.accountSetingsToolStripMenuItem});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new System.Drawing.Size(1176, 108);
			this.menuStrip1.TabIndex = 0;
			this.menuStrip1.Text = "menuStrip1";
			// 
			// applicationToolStripMenuItem
			// 
			this.applicationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.drivingLicenseServesesToolStripMenuItem,
            this.manageAplicationsToolStripMenuItem,
            this.detainLicenseToolStripMenuItem,
            this.manageApplicationTypesToolStripMenuItem,
            this.manageTestTypeToolStripMenuItem});
			this.applicationToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("applicationToolStripMenuItem.Image")));
			this.applicationToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.applicationToolStripMenuItem.Name = "applicationToolStripMenuItem";
			this.applicationToolStripMenuItem.Size = new System.Drawing.Size(180, 104);
			this.applicationToolStripMenuItem.Text = "Application";
			// 
			// drivingLicenseServesesToolStripMenuItem
			// 
			this.drivingLicenseServesesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newDrivingLicenseToolStripMenuItem,
            this.renewDrivingLicenseToolStripMenuItem,
            this.replacementForLostOrDamegdLicenseToolStripMenuItem,
            this.releseToolStripMenuItem,
            this.retakeTestToolStripMenuItem});
			this.drivingLicenseServesesToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("drivingLicenseServesesToolStripMenuItem.Image")));
			this.drivingLicenseServesesToolStripMenuItem.Name = "drivingLicenseServesesToolStripMenuItem";
			this.drivingLicenseServesesToolStripMenuItem.Size = new System.Drawing.Size(213, 22);
			this.drivingLicenseServesesToolStripMenuItem.Text = "Driving Licenses Servises";
			// 
			// newDrivingLicenseToolStripMenuItem
			// 
			this.newDrivingLicenseToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localLicenseToolStripMenuItem,
            this.internationalLicenseToolStripMenuItem});
			this.newDrivingLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("newDrivingLicenseToolStripMenuItem.Image")));
			this.newDrivingLicenseToolStripMenuItem.Name = "newDrivingLicenseToolStripMenuItem";
			this.newDrivingLicenseToolStripMenuItem.Size = new System.Drawing.Size(294, 22);
			this.newDrivingLicenseToolStripMenuItem.Text = "New Driving License";
			// 
			// localLicenseToolStripMenuItem
			// 
			this.localLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("localLicenseToolStripMenuItem.Image")));
			this.localLicenseToolStripMenuItem.Name = "localLicenseToolStripMenuItem";
			this.localLicenseToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
			this.localLicenseToolStripMenuItem.Text = "Local License";
			this.localLicenseToolStripMenuItem.Click += new System.EventHandler(this.localLicenseToolStripMenuItem_Click);
			// 
			// internationalLicenseToolStripMenuItem
			// 
			this.internationalLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("internationalLicenseToolStripMenuItem.Image")));
			this.internationalLicenseToolStripMenuItem.Name = "internationalLicenseToolStripMenuItem";
			this.internationalLicenseToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
			this.internationalLicenseToolStripMenuItem.Text = "International License";
			this.internationalLicenseToolStripMenuItem.Click += new System.EventHandler(this.internationalLicenseToolStripMenuItem_Click);
			// 
			// renewDrivingLicenseToolStripMenuItem
			// 
			this.renewDrivingLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("renewDrivingLicenseToolStripMenuItem.Image")));
			this.renewDrivingLicenseToolStripMenuItem.Name = "renewDrivingLicenseToolStripMenuItem";
			this.renewDrivingLicenseToolStripMenuItem.Size = new System.Drawing.Size(294, 22);
			this.renewDrivingLicenseToolStripMenuItem.Text = "Renew Driving License";
			this.renewDrivingLicenseToolStripMenuItem.Click += new System.EventHandler(this.renewDrivingLicenseToolStripMenuItem_Click);
			// 
			// replacementForLostOrDamegdLicenseToolStripMenuItem
			// 
			this.replacementForLostOrDamegdLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("replacementForLostOrDamegdLicenseToolStripMenuItem.Image")));
			this.replacementForLostOrDamegdLicenseToolStripMenuItem.Name = "replacementForLostOrDamegdLicenseToolStripMenuItem";
			this.replacementForLostOrDamegdLicenseToolStripMenuItem.Size = new System.Drawing.Size(294, 22);
			this.replacementForLostOrDamegdLicenseToolStripMenuItem.Text = "Replacement For Lost Or Damegd License";
			this.replacementForLostOrDamegdLicenseToolStripMenuItem.Click += new System.EventHandler(this.replacementForLostOrDamegdLicenseToolStripMenuItem_Click);
			// 
			// releseToolStripMenuItem
			// 
			this.releseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("releseToolStripMenuItem.Image")));
			this.releseToolStripMenuItem.Name = "releseToolStripMenuItem";
			this.releseToolStripMenuItem.Size = new System.Drawing.Size(294, 22);
			this.releseToolStripMenuItem.Text = "Release Detaind   Driving License";
			// 
			// retakeTestToolStripMenuItem
			// 
			this.retakeTestToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("retakeTestToolStripMenuItem.Image")));
			this.retakeTestToolStripMenuItem.Name = "retakeTestToolStripMenuItem";
			this.retakeTestToolStripMenuItem.Size = new System.Drawing.Size(294, 22);
			this.retakeTestToolStripMenuItem.Text = "Retake Test";
			// 
			// manageAplicationsToolStripMenuItem
			// 
			this.manageAplicationsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localDrivingLicenseApplicationToolStripMenuItem,
            this.internationalDrivingLicenseApplicationToolStripMenuItem});
			this.manageAplicationsToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("manageAplicationsToolStripMenuItem.Image")));
			this.manageAplicationsToolStripMenuItem.Name = "manageAplicationsToolStripMenuItem";
			this.manageAplicationsToolStripMenuItem.Size = new System.Drawing.Size(213, 22);
			this.manageAplicationsToolStripMenuItem.Text = "Manage Applications";
			// 
			// localDrivingLicenseApplicationToolStripMenuItem
			// 
			this.localDrivingLicenseApplicationToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("localDrivingLicenseApplicationToolStripMenuItem.Image")));
			this.localDrivingLicenseApplicationToolStripMenuItem.Name = "localDrivingLicenseApplicationToolStripMenuItem";
			this.localDrivingLicenseApplicationToolStripMenuItem.Size = new System.Drawing.Size(249, 22);
			this.localDrivingLicenseApplicationToolStripMenuItem.Text = "Local Driving License Application";
			this.localDrivingLicenseApplicationToolStripMenuItem.Click += new System.EventHandler(this.localDrivingLicenseApplicationToolStripMenuItem_Click);
			// 
			// internationalDrivingLicenseApplicationToolStripMenuItem
			// 
			this.internationalDrivingLicenseApplicationToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("internationalDrivingLicenseApplicationToolStripMenuItem.Image")));
			this.internationalDrivingLicenseApplicationToolStripMenuItem.Name = "internationalDrivingLicenseApplicationToolStripMenuItem";
			this.internationalDrivingLicenseApplicationToolStripMenuItem.Size = new System.Drawing.Size(249, 22);
			this.internationalDrivingLicenseApplicationToolStripMenuItem.Text = "International License Application";
			this.internationalDrivingLicenseApplicationToolStripMenuItem.Click += new System.EventHandler(this.internationalDrivingLicenseApplicationToolStripMenuItem_Click);
			// 
			// detainLicenseToolStripMenuItem
			// 
			this.detainLicenseToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.manageDetainedLicensesToolStripMenuItem,
            this.detainLicenseToolStripMenuItem1,
            this.releaceDetainedLicenseToolStripMenuItem});
			this.detainLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("detainLicenseToolStripMenuItem.Image")));
			this.detainLicenseToolStripMenuItem.Name = "detainLicenseToolStripMenuItem";
			this.detainLicenseToolStripMenuItem.Size = new System.Drawing.Size(213, 22);
			this.detainLicenseToolStripMenuItem.Text = "Detain License";
			// 
			// manageDetainedLicensesToolStripMenuItem
			// 
			this.manageDetainedLicensesToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("manageDetainedLicensesToolStripMenuItem.Image")));
			this.manageDetainedLicensesToolStripMenuItem.Name = "manageDetainedLicensesToolStripMenuItem";
			this.manageDetainedLicensesToolStripMenuItem.Size = new System.Drawing.Size(214, 22);
			this.manageDetainedLicensesToolStripMenuItem.Text = "Manage Detained Licenses";
			this.manageDetainedLicensesToolStripMenuItem.Click += new System.EventHandler(this.manageDetainedLicensesToolStripMenuItem_Click);
			// 
			// detainLicenseToolStripMenuItem1
			// 
			this.detainLicenseToolStripMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("detainLicenseToolStripMenuItem1.Image")));
			this.detainLicenseToolStripMenuItem1.Name = "detainLicenseToolStripMenuItem1";
			this.detainLicenseToolStripMenuItem1.Size = new System.Drawing.Size(214, 22);
			this.detainLicenseToolStripMenuItem1.Text = "Detain License";
			this.detainLicenseToolStripMenuItem1.Click += new System.EventHandler(this.detainLicenseToolStripMenuItem1_Click);
			// 
			// releaceDetainedLicenseToolStripMenuItem
			// 
			this.releaceDetainedLicenseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("releaceDetainedLicenseToolStripMenuItem.Image")));
			this.releaceDetainedLicenseToolStripMenuItem.Name = "releaceDetainedLicenseToolStripMenuItem";
			this.releaceDetainedLicenseToolStripMenuItem.Size = new System.Drawing.Size(214, 22);
			this.releaceDetainedLicenseToolStripMenuItem.Text = "Releace Detained License";
			this.releaceDetainedLicenseToolStripMenuItem.Click += new System.EventHandler(this.releaceDetainedLicenseToolStripMenuItem_Click);
			// 
			// manageApplicationTypesToolStripMenuItem
			// 
			this.manageApplicationTypesToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("manageApplicationTypesToolStripMenuItem.Image")));
			this.manageApplicationTypesToolStripMenuItem.Name = "manageApplicationTypesToolStripMenuItem";
			this.manageApplicationTypesToolStripMenuItem.Size = new System.Drawing.Size(213, 22);
			this.manageApplicationTypesToolStripMenuItem.Text = "Manage Application Types";
			this.manageApplicationTypesToolStripMenuItem.Click += new System.EventHandler(this.manageApplicationTypesToolStripMenuItem_Click);
			// 
			// manageTestTypeToolStripMenuItem
			// 
			this.manageTestTypeToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("manageTestTypeToolStripMenuItem.Image")));
			this.manageTestTypeToolStripMenuItem.Name = "manageTestTypeToolStripMenuItem";
			this.manageTestTypeToolStripMenuItem.Size = new System.Drawing.Size(213, 22);
			this.manageTestTypeToolStripMenuItem.Text = "Manage Test Type";
			this.manageTestTypeToolStripMenuItem.Click += new System.EventHandler(this.manageTestTypeToolStripMenuItem_Click);
			// 
			// peopleToolStripMenuItem
			// 
			this.peopleToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("peopleToolStripMenuItem.Image")));
			this.peopleToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.peopleToolStripMenuItem.Name = "peopleToolStripMenuItem";
			this.peopleToolStripMenuItem.Size = new System.Drawing.Size(155, 104);
			this.peopleToolStripMenuItem.Text = "People";
			this.peopleToolStripMenuItem.Click += new System.EventHandler(this.peopleToolStripMenuItem_Click);
			// 
			// driversToolStripMenuItem
			// 
			this.driversToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("driversToolStripMenuItem.Image")));
			this.driversToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.driversToolStripMenuItem.Name = "driversToolStripMenuItem";
			this.driversToolStripMenuItem.Size = new System.Drawing.Size(155, 104);
			this.driversToolStripMenuItem.Text = "Drivers";
			this.driversToolStripMenuItem.Click += new System.EventHandler(this.driversToolStripMenuItem_Click);
			// 
			// usersToolStripMenuItem
			// 
			this.usersToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("usersToolStripMenuItem.Image")));
			this.usersToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.usersToolStripMenuItem.Name = "usersToolStripMenuItem";
			this.usersToolStripMenuItem.Size = new System.Drawing.Size(147, 104);
			this.usersToolStripMenuItem.Text = "Users";
			this.usersToolStripMenuItem.Click += new System.EventHandler(this.usersToolStripMenuItem_Click);
			// 
			// accountSetingsToolStripMenuItem
			// 
			this.accountSetingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.currentUserInfoToolStripMenuItem,
            this.changePasswordToolStripMenuItem,
            this.logoutToolStripMenuItem});
			this.accountSetingsToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("accountSetingsToolStripMenuItem.Image")));
			this.accountSetingsToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.accountSetingsToolStripMenuItem.Name = "accountSetingsToolStripMenuItem";
			this.accountSetingsToolStripMenuItem.Size = new System.Drawing.Size(205, 104);
			this.accountSetingsToolStripMenuItem.Text = "Account Setings";
			// 
			// currentUserInfoToolStripMenuItem
			// 
			this.currentUserInfoToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("currentUserInfoToolStripMenuItem.Image")));
			this.currentUserInfoToolStripMenuItem.Name = "currentUserInfoToolStripMenuItem";
			this.currentUserInfoToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
			this.currentUserInfoToolStripMenuItem.Text = "Current User Info";
			this.currentUserInfoToolStripMenuItem.Click += new System.EventHandler(this.currentUserInfoToolStripMenuItem_Click);
			// 
			// changePasswordToolStripMenuItem
			// 
			this.changePasswordToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("changePasswordToolStripMenuItem.Image")));
			this.changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
			this.changePasswordToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
			this.changePasswordToolStripMenuItem.Text = "Change Password";
			this.changePasswordToolStripMenuItem.Click += new System.EventHandler(this.changePasswordToolStripMenuItem_Click);
			// 
			// logoutToolStripMenuItem
			// 
			this.logoutToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("logoutToolStripMenuItem.Image")));
			this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
			this.logoutToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
			this.logoutToolStripMenuItem.Text = "Logout";
			// 
			// frmMainScreen
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1176, 576);
			this.Controls.Add(this.menuStrip1);
			this.MainMenuStrip = this.menuStrip1;
			this.Name = "frmMainScreen";
			this.Text = "Main Screen";
			this.Load += new System.EventHandler(this.frmMainScreen_Load);
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem applicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem peopleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem driversToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem usersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem accountSetingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem drivingLicenseServesesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newDrivingLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem renewDrivingLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem replacementForLostOrDamegdLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem releseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem localLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem internationalLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem retakeTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageAplicationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem detainLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageApplicationTypesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageTestTypeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem localDrivingLicenseApplicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem internationalDrivingLicenseApplicationToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem currentUserInfoToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem changePasswordToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem manageDetainedLicensesToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem detainLicenseToolStripMenuItem1;
		private System.Windows.Forms.ToolStripMenuItem releaceDetainedLicenseToolStripMenuItem;
	}
}