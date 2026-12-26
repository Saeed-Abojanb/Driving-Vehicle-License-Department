using DVLD.International_License;
using DVLD.License;
using DVLDBusinessLogicLayer;
using System;
using System.Windows.Forms;

namespace DVLD.International_Controls
{
	public partial class ctrlIssueInternationalLicense : UserControl
	{
		private int _ApplicationTypeID = 6;
		private int _LicenseID;

		public ctrlIssueInternationalLicense()
		{
			InitializeComponent();
		}

		private void ctrlIssueInternationalLicense_Load(object sender, EventArgs e)
		{
			if (!this.DesignMode)
			{
				lbAppDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
				lbIssueDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
				lbExpirationDate.Text = DateTime.Now.AddYears(1).ToString("yyyy-MM-dd");
				lbFees.Text = clsApplicationType.LoadApplicationTypeInfo(_ApplicationTypeID).ApplicationFees.ToString();
				lbCreatedBy.Text = clsCurrentUser.CurrentUser.UserName;
			}
		}

		private void ctrlFindLicense1_OnDataLoaded(int obj)
		{
			_LicenseID = obj;
			lbLLID.Text = _LicenseID.ToString();
			llbLicenseHistory.Enabled = true;

			if (!clsLicense.IsLicenseActive(_LicenseID))
			{
				MessageBox.Show("This license is not active, you cannot issue an international license based on it.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				btnIssue.Enabled = false;
				return;
			}

			if (clsInternationalLicense.IsInternationalLicenseActive(_LicenseID))
			{
				MessageBox.Show("This license already has an active international license.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				btnIssue.Enabled = false;
				llbLicenseInfo.Enabled = true;
				return;
			}

			btnIssue.Enabled = true;
		}

		private void btnIssue_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Are you sure you want to issue international license", "Conferm", MessageBoxButtons.OKCancel,
				MessageBoxIcon.Question) == DialogResult.OK)
			{
				clsInternationalLicense NewIL = new clsInternationalLicense();
				NewIL.IssuedUsingLocalLicenseID = _LicenseID;

				if (NewIL.Save())
				{
					MessageBox.Show($"New International License Issue Successfuly with ID:{NewIL.InternationalLicenseID}"
						, "Success", MessageBoxButtons.OK);
					lbILAppID.Text = NewIL.ApplicationID.ToString();
					lbILicenseID.Text = NewIL.InternationalLicenseID.ToString();
					btnIssue.Enabled = false;
					llbLicenseInfo.Enabled = true;
				}
				else
				{
					MessageBox.Show($"New International License Issue Faild {NewIL.LastError}", "Faild",
						MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			Form parentForm = this.FindForm();
			if (parentForm != null)
			{
				parentForm.Close();
			}
		}

		private void llbLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			frmInternationalLicenseDetails ILDetails = new frmInternationalLicenseDetails(_LicenseID);
			ILDetails.ShowDialog();
		}

		private void llbLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			int DriverID = clsLicense.Find(_LicenseID).DriverID;
			frmLicensesHistory licensesHistory = new frmLicensesHistory(DriverID);
			licensesHistory.ShowDialog();
		}
	}
}