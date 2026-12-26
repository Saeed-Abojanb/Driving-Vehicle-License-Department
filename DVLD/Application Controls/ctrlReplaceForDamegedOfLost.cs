using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.License;
using DVLDBusinessLogicLayer;

namespace DVLD.Application_Controls
{
	public partial class ctrlReplaceForDamegedOfLost : UserControl
	{
		enIssueReason _eReason;
		int _LicenseID, _NewLicenseID;
		clsLicense _currentLicense;
		public ctrlReplaceForDamegedOfLost()
		{
			InitializeComponent();
		}

		private void btnIssueReplacement_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Are you sure you want to replace license", "Conferm", MessageBoxButtons.OKCancel,
				MessageBoxIcon.Question) == DialogResult.OK)
			{
				string ErrorMessage;
				clsLicense NewLicense = clsLicense.ReplaceForLostOrDamegd(_LicenseID, _eReason, out ErrorMessage);

				if (NewLicense == null)
				{
					MessageBox.Show(ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				lbLRAppID.Text = NewLicense.ApplicationID.ToString();
				lbNewLicenseID.Text = NewLicense.LicenseID.ToString();
				_NewLicenseID = NewLicense.LicenseID;
				btnIssueReplacement.Enabled = false;
				llLicenseInfo.Enabled = true;

			}
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			Form parentForm = this.FindForm();

			if (parentForm != null)
				parentForm.Close();
		}

		private void rdbDamagedLicense_CheckedChanged(object sender, EventArgs e)
		{
			if (rdbDamagedLicense.Checked)
			{
				lbTitle.Text = "Replacement For Damaged";
				_eReason = enIssueReason.ReplacementForDamaged;
				lbAppFees.Text = clsApplicationType.LoadApplicationTypeInfo(4).ApplicationFees.ToString();
			}
		}

		private void ctrlReplaceForDamegedOfLost_Load(object sender, EventArgs e)
		{
			rdbDamagedLicense.Checked = true;
			if (!DesignMode)
			{
				lbAppDate.Text = DateTime.Now.ToString("yyyy-MM-d");
				lbCreatedBy.Text = clsCurrentUser.CurrentUser.UserName;
			}
		}

		private void rdbLostLicense_CheckedChanged(object sender, EventArgs e)
		{
			if (rdbLostLicense.Checked)
			{
				lbTitle.Text = "Replacement For Lost";
				_eReason = enIssueReason.ReplacementForLost;
				lbAppFees.Text = clsApplicationType.LoadApplicationTypeInfo(3).ApplicationFees.ToString();
			}
		}

		private void ctrlFindLicense1_OnDataLoaded(int obj)
		{
			_LicenseID = obj;
			lbOldLicenseID.Text = _LicenseID.ToString();
			llLicenseHistory.Enabled = true;
			_currentLicense = clsLicense.Find(_LicenseID);

			if (!clsLicense.IsLicenseActive(_LicenseID))
			{
				MessageBox.Show("This license is not active, you cannot replace a license based on it.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				btnIssueReplacement.Enabled = false;
				return;
			}

			if (clsDetainedLicense.IsLicenseDetained(_LicenseID))
			{
				MessageBox.Show("This license is detained please release detain first", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			if (_currentLicense.IsExpired)
			{
				MessageBox.Show("You can't replace expired license", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			btnIssueReplacement.Enabled = true;
		}

		private void llLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			frmLicenseDetails licenseDetails = frmLicenseDetails.CreateWithLicenseID(_LicenseID);
			licenseDetails.ShowDialog();
		}

		private void llLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			frmLicensesHistory licensesHistory = new frmLicensesHistory(_currentLicense.DriverID);
			licensesHistory.ShowDialog();
		}
	}
}
