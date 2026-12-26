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

namespace DVLD.License_Controls
{
	public partial class ctrlLicensDetails : UserControl
	{
		public int _LicenseID { get; private set; }
		public bool _DataLoaded { get; private set; }
		enum enIssueReason { FirstTime=1, Renew =2,ReplacementforDamaged=3, ReplacementforLost=4 };
		public ctrlLicensDetails()
		{
			InitializeComponent();
		}

		public ctrlLicensDetails(int LocalDrivingLicenseApplicationID)
		{
			InitializeComponent();
		}

		public void LoadLicenseInfo(int LocalDrivingLicenseApplicationID)
		{
			clsLicenseInfo licenseInfo = clsLicenseInfo.FindByLocalApplicationID(LocalDrivingLicenseApplicationID);

			if (licenseInfo == null)
			{
				return;
			}

			lbClass.Text = licenseInfo.LicenseClassName;
			lbName.Text = licenseInfo.FullName;
			lbLicenseID.Text = licenseInfo.LicenseID.ToString();
			lbNationalNo.Text = licenseInfo.NationalNo;
			lbGendor.Text = licenseInfo.Gender == 0 ? "Male" : "Female";
			lbIssueDate.Text=licenseInfo.IssueDate.ToString("yyyy-MM-d");
			lbNotes.Text = licenseInfo.Notes != string.Empty ? licenseInfo.Notes : "No Notes";
			lbIsActive.Text = licenseInfo.IsActive ? "Yes" : "No";
			lbDateOfBirth.Text = licenseInfo.DateOfBirth.ToString("yyyy-MM-d");
			lbDriverID.Text = licenseInfo.DriverID.ToString();
			lbExpirationDate.Text = licenseInfo.ExpirationDate.ToString("yyyy-MM-d");
			lbIsDetained.Text = clsDetainedLicense.IsLicenseDetained(licenseInfo.LicenseID) ? "Yes" : "No";
			switch ((enIssueReason)licenseInfo.IssueReason)
			{
				case enIssueReason.FirstTime:
					lbIssueReason.Text = "First Time";
					break;
				case enIssueReason.Renew:
					lbIssueReason.Text = "Renew";
					break;
				case enIssueReason.ReplacementforDamaged:
					lbIssueReason.Text = "Replacment for Damaged";
					break;
				case enIssueReason.ReplacementforLost:
					lbIssueReason.Text = "Replacment for Lost";
					break;
				default:
					lbIssueReason.Text = "First Time";
					break;
			}

		}

		public void LoadLicenseInfoByLID(int LicenseID)
		{
			clsLicenseInfo licenseInfo = clsLicenseInfo.FindByLicenseID(LicenseID);

			if (licenseInfo == null)
			{
				return;
			}

			_LicenseID = LicenseID;
			lbClass.Text = licenseInfo.LicenseClassName;
			lbName.Text = licenseInfo.FullName;
			lbLicenseID.Text = licenseInfo.LicenseID.ToString();
			lbNationalNo.Text = licenseInfo.NationalNo;
			lbGendor.Text = licenseInfo.Gender == 0 ? "Male" : "Female";
			lbIssueDate.Text = licenseInfo.IssueDate.ToString("yyyy-MM-d");
			lbNotes.Text = licenseInfo.Notes != string.Empty ? licenseInfo.Notes : "No Notes";
			lbIsActive.Text = licenseInfo.IsActive ? "Yes" : "No";
			lbDateOfBirth.Text = licenseInfo.DateOfBirth.ToString("yyyy-MM-d");
			lbDriverID.Text = licenseInfo.DriverID.ToString();
			lbExpirationDate.Text = licenseInfo.ExpirationDate.ToString("yyyy-MM-d");
			lbIsDetained.Text = clsDetainedLicense.IsLicenseDetained(licenseInfo.LicenseID) ? "Yes" : "No";
			switch ((enIssueReason)licenseInfo.IssueReason)
			{
				case enIssueReason.FirstTime:
					lbIssueReason.Text = "First Time";
					break;
				case enIssueReason.Renew:
					lbIssueReason.Text = "Renew";
					break;
				case enIssueReason.ReplacementforDamaged:
					lbIssueReason.Text = "Replacment for Damaged";
					break;
				case enIssueReason.ReplacementforLost:
					lbIssueReason.Text = "Replacment for Lost";
					break;
				default:
					lbIssueReason.Text = "First Time";
					break;
			}

			_DataLoaded = true;

		}

	}
}
