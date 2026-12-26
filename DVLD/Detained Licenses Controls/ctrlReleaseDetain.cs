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

namespace DVLD.Detained_Licenses_Controls
{
	public partial class ctrlReleaseDetain : UserControl
	{
		int _LicenseID;
		clsLicense _currentLicense;
		decimal FineFees, AppFees;

		public ctrlReleaseDetain()
		{
			InitializeComponent();
		}

		private void ctrlFindLicense1_OnDataLoaded(int obj)
		{
			_LicenseID = obj;
			lbLicenseID.Text = _LicenseID.ToString();
			llLicenseHistory.Enabled = true;
			_currentLicense = clsLicense.Find(_LicenseID);

			if (clsLicense.IsLicenseActive(_LicenseID))
			{
				MessageBox.Show("This license is active, you cannot release detain license based on it.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				btnRelease.Enabled = false;
				return;
			}

			if (!clsDetainedLicense.IsLicenseDetained(_LicenseID))
			{
				MessageBox.Show("This license is not detained", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			clsDetainedLicense detainedLicense = clsDetainedLicense.FindByLicenseID(_LicenseID);

			FineFees = detainedLicense.FineFees;
			lbFineFees.Text = FineFees.ToString();
			lbDetainID.Text = detainedLicense.DetainID.ToString();
			lbTotalFees.Text = (FineFees + AppFees).ToString();

			btnRelease.Enabled = true;
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			Form parentForm = this.FindForm();

			if (parentForm != null)
			{
				parentForm.Close();
			}
		}

		private void llLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			frmLicensesHistory licensesHistory = new frmLicensesHistory(_currentLicense.DriverID);
			licensesHistory.ShowDialog();
		}

		private void llLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			frmLicenseDetails licenseDetails = frmLicenseDetails.CreateWithLicenseID(_LicenseID);
			licenseDetails.ShowDialog();
		}

		private void btnRelease_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Are you sure you want to release detained license", "Conferm", MessageBoxButtons.OKCancel,
				MessageBoxIcon.Question) == DialogResult.OK)
			{
				string ErrorMessage;
				clsDetainedLicense detainedLicense = clsDetainedLicense.ReleaseDetainedLicense(_LicenseID, out ErrorMessage);

				if (detainedLicense == null)
				{
					MessageBox.Show(ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				MessageBox.Show("License Released Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


				lbAppID.Text = detainedLicense.ReleaseApplicationID.ToString();
				llLicenseInfo.Enabled = true;
				btnRelease.Enabled = false;
			}
		}

		private void ctrlReleaseDetain_Load(object sender, EventArgs e)
		{
			if (!DesignMode)
			{
				lbDetainDate.Text = DateTime.Now.ToString("yyyy-MM-d");
				lbCreatedBy.Text = clsCurrentUser.CurrentUser.UserName;
				AppFees = clsApplicationType.LoadApplicationTypeInfo(5).ApplicationFees;
				lbAppFees.Text = AppFees.ToString();
			}
		}
	}
}
