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
	public partial class ctrlDetaindLicense : UserControl
	{
		int _LicenseID;
		clsLicense _currentLicense;
		public ctrlDetaindLicense()
		{
			InitializeComponent();
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			Form parentForm = this.FindForm();

			if (parentForm != null)
			{
				parentForm.Close();
			}
		}

		private void ctrlFindLicense1_OnDataLoaded(int obj)
		{
			_LicenseID = obj;
			lbLicenseID.Text = _LicenseID.ToString();
			llLicenseHistory.Enabled = true;

			_currentLicense = clsLicense.Find(_LicenseID);

			if (!clsLicense.IsLicenseActive(_LicenseID))
			{
				MessageBox.Show("This license is not active, you cannot Detain a license based on it.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				btnDetain.Enabled = false;
				return;
			}


			if (clsDetainedLicense.IsLicenseDetained(_LicenseID))
			{
				MessageBox.Show("This license is detainen please release detain first", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			if (_currentLicense.IsExpired)
			{
				MessageBox.Show("You can't Detain expired license", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			btnDetain.Enabled = true;
		}

		private void ctrlDetaindLicense_Load(object sender, EventArgs e)
		{
			if (!DesignMode)
			{
				lbDetainDate.Text = DateTime.Now.ToString("yyyy-MM-d");
				lbCreatedBy.Text = clsCurrentUser.CurrentUser.UserName;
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

		private void btnDetain_Click(object sender, EventArgs e)
		{
			if (!decimal.TryParse(txtFineFees.Text.Trim(), out decimal FineFees))
			{
				MessageBox.Show("Please enter a valid number for fine fees.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			if (MessageBox.Show("Are you sure you want to Detain license", "Conferm", MessageBoxButtons.OKCancel,
				MessageBoxIcon.Question) == DialogResult.OK)
			{
				string ErrorMessage;
				clsDetainedLicense DetainedLicense = clsLicense.Detain(_LicenseID, FineFees, out ErrorMessage);

				if (DetainedLicense == null)
				{
					MessageBox.Show(ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				lbDetainID.Text = DetainedLicense.DetainID.ToString();
				MessageBox.Show("License Detained Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
				btnDetain.Enabled = false;
			}
		}
	}
}
