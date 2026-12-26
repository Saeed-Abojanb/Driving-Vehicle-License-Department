using DVLD.License;
using DVLDBusinessLogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Application_Controls
{
	public partial class ctrlRenewApp : UserControl
	{
		int _LicenseID, _NewLicenseID;
		clsLicense _currentLicense;
		 int _ApplicationTypeID = 2;
		decimal _AppFees;
		public ctrlRenewApp()
		{
			InitializeComponent();
		}

		private void ctrlFindLicense1_OnDataLoaded(int obj)
		{
			_LicenseID = obj;
			lbOldLicenseID.Text = _LicenseID.ToString();
			llbLicenseHistory.Enabled = true;

			if (!clsLicense.IsLicenseActive(_LicenseID))
			{
				MessageBox.Show("This license is not active, you cannot renew a license based on it.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				btnRenew.Enabled = false;
				return;
			}

			if (clsDetainedLicense.IsLicenseDetained(_LicenseID))
			{
				MessageBox.Show("This license is detainen please release detain firse", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			_currentLicense= clsLicense.Find(_LicenseID);
			clsLicenseClasses licenseClasses = clsLicenseClasses.Find(_currentLicense.LicenseClass);
			decimal ClassFees = licenseClasses.ClassFees;
			lbIssueDate.Text = DateTime.Now.ToString("yyyy-MM-d");
			lbExpirationDate.Text = DateTime.Now.AddYears(licenseClasses.DefaultValidityLength).ToString("yyyy-MM-d");
			lbLicenseFees.Text = ClassFees.ToString();
			lbTotalFees.Text = (ClassFees + _AppFees).ToString();

			bool canRenew = _currentLicense.IsExpired;

			if (!canRenew)
			{
				if (_currentLicense.ExpirationDate <= DateTime.Now.AddDays(30))
				{
					canRenew = true;
				}
			}

			if (!canRenew)
			{
				MessageBox.Show("This license is not expired and is not yet within the renewal period (30 days).", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				btnRenew.Enabled = false;
				llbLicenseInfo.Enabled = true;
				_NewLicenseID = _LicenseID;
				return;
			}

			btnRenew.Enabled = true;
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			Form parentForm = this.FindForm();
			if (parentForm != null)
			{
				parentForm.Close();
			}
		}

		private void llbLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			frmLicensesHistory licensesHistory = new frmLicensesHistory(_currentLicense.DriverID);
			licensesHistory.ShowDialog();
		}

		private void llbLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			frmLicenseDetails licenseDetails = frmLicenseDetails.CreateWithLicenseID(_NewLicenseID);
			licenseDetails.ShowDialog();
		}

		private void btnRenew_Click(object sender, EventArgs e)
		{
			string ErrorMessage;

			if (MessageBox.Show("Are you sure you want to Renew license", "Conferm", MessageBoxButtons.OKCancel,
				MessageBoxIcon.Question) == DialogResult.OK)
			{
				clsLicense NewLicense = clsLicense.RenewLicense(_LicenseID, txtNotes.Text.Trim(), out ErrorMessage);

				if (NewLicense == null)
				{
					MessageBox.Show(ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				lbRLAppID.Text = NewLicense.ApplicationID.ToString();
				lbIsActive.Text = NewLicense.IsActive ? "YES" : "NO";
				_NewLicenseID = NewLicense.LicenseID;
			}
		}

		private void ctrlRenewApp_Load(object sender, EventArgs e)
		{
			if (!DesignMode)
			{
				_AppFees = clsApplicationType.LoadApplicationTypeInfo(_ApplicationTypeID).ApplicationFees;
				lbAppFees.Text = _AppFees.ToString();
				lbCreatedBy.Text = clsCurrentUser.CurrentUser.UserName;
				lbAppDate.Text = DateTime.Now.ToString("yyyy-MM-d");
			}
		}
	}
}
