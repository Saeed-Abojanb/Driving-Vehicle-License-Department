using DVLD.Application_Types;
using DVLD.Applications;
using DVLD.Detained_Licenses;
using DVLD.Drivers;
using DVLD.International_License;
using DVLD.Test_Types;
using DVLD.Users;
using DVLDBusinessLogicLayer;
using System;
using System.Windows.Forms;

namespace DVLD
{
	public partial class frmMainScreen : Form
	{
		public frmMainScreen()
		{
			InitializeComponent();
		}

		private void frmMainScreen_Load(object sender, EventArgs e)
		{
		}

		private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmManagePeople frmManagePeople = new frmManagePeople();
			frmManagePeople.ShowDialog();
		}

		private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmAddNewLocalLicense frmAddNewLocal = new frmAddNewLocalLicense();
			frmAddNewLocal.ShowDialog();
		}

		private void localDrivingLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmManageLocalDrivingLicenseApplication frmManageLocal = new frmManageLocalDrivingLicenseApplication();
			frmManageLocal.ShowDialog();
		}

		private void driversToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmManageDrivers frmmanageDrivers = new frmManageDrivers();
			frmmanageDrivers.ShowDialog();
		}

		private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmUserDetails frmUserDetails = new frmUserDetails(clsCurrentUser.CurrentUser.UserID, clsCurrentUser.CurrentUser.PersonID);
			frmUserDetails.ShowDialog();
		}

		private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmChangePassword frmChangePassword = new frmChangePassword(clsCurrentUser.CurrentUser.UserID);
			frmChangePassword.ShowDialog();
		}

		private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmManageApplicationTypes frmManageApplicationTypes = new frmManageApplicationTypes();
			frmManageApplicationTypes.ShowDialog();
		}

		private void manageTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmManageTestTypes frmManageTestTypes = new frmManageTestTypes();
			frmManageTestTypes.ShowDialog();
		}

		private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmIssueInternationalLicense NewIL = new frmIssueInternationalLicense();
			NewIL.ShowDialog();
		}

		private void internationalDrivingLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmManageInternationalLicense frmManage = new frmManageInternationalLicense();
			frmManage.ShowDialog();
		}

		private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmRenewLicense renewLicense = new frmRenewLicense();
			renewLicense.ShowDialog();
		}

		private void usersToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmManageUsers manageUsers = new frmManageUsers();
			manageUsers.ShowDialog();
		}

		private void replacementForLostOrDamegdLicenseToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmIssueReplacementLicense replacementLicense = new frmIssueReplacementLicense();
			replacementLicense.ShowDialog();
		}

		private void manageDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmManageDetainedLIcenses detainedLIcenses = new frmManageDetainedLIcenses();
			detainedLIcenses.ShowDialog();
		}

		private void detainLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
		{
			frmDetainLicense detainLicense = new frmDetainLicense();
			detainLicense.ShowDialog();
		}

		private void releaceDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmReleaseDetainLicense releaseDetainLicense = new frmReleaseDetainLicense();
			releaseDetainLicense.ShowDialog();
		}
	}
}