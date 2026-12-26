using DVLDBusinessLogicLayer;
using System.Windows.Forms;
using System.IO;

namespace DVLD.International_Controls
{
	public partial class ctrlInternationalLicenseDetails : UserControl
	{
		public ctrlInternationalLicenseDetails()
		{
			InitializeComponent();
		}

		public void LoadInternationalLicenseInfo(int LicenseID)
		{
			clsInternationalLicenseDetails ILDetails = clsInternationalLicenseDetails.FindByLocalLicenseID(LicenseID);

			if (ILDetails == null)
			{
				MessageBox.Show("License Not Found", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			lbName.Text = ILDetails.FullName;
			lbIntLicenseID.Text = ILDetails.InternationalLicenseID.ToString();
			lbLIcenseID.Text = LicenseID.ToString();
			lbNationalNo.Text = ILDetails.NationalNo;
			lbGendor.Text = ILDetails.Gendor == 0 ? "Male" : "Female";
			lbIssueDate.Text = ILDetails.IssueDate.ToString("yyyy-MM-d");
			lbApplicationID.Text = ILDetails.ApplicationID.ToString();
			lbIsActive.Text = ILDetails.IsActive ? "Yes" : "No";
			lbDateOfBirth.Text = ILDetails.DateOfBirth.ToString("yyyy-MM-d");
			lbDriverID.Text = ILDetails.DriverID.ToString();
			lbExpirationDate.Text = ILDetails.ExpirationDate.ToString("yyyy-MM-d");

			if (!string.IsNullOrEmpty(ILDetails.ImagePath) && File.Exists(ILDetails.ImagePath))
			{
				pbPersonImage.Load(ILDetails.ImagePath);
			}
			else
			{
				if (ILDetails.Gendor == 0)
					pbPersonImage.Image = Properties.Resources.person_boy;
				else
					pbPersonImage.Image = Properties.Resources.person_girl;
			}
		}
	}
}