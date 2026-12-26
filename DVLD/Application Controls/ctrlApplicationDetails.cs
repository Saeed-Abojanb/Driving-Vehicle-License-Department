using DVLD.People;
using DVLDBusinessLogicLayer;
using System.Data;
using System.Windows.Forms;

namespace DVLD.Application_Controls
{
	public partial class ctrlApplicationDetails : UserControl
	{
		private clsApplication application;

		private int _ApplicationID;

		public ctrlApplicationDetails()
		{
			InitializeComponent();
		}

		public ctrlApplicationDetails(int ApplicationID, int LocalDrivingLicenseID)
		{
			InitializeComponent();
			LoadApplicationDetails(ApplicationID, LocalDrivingLicenseID);
		}

		public void LoadApplicationDetails(int ApplicationID, int LocalDrivingLicenseID)
		{
			application = clsApplication.Find(ApplicationID);

			if (application == null)
			{
				MessageBox.Show("There is no Application", "Not Found", MessageBoxButtons.OK);
				return;
			}

			lbID.Text = application.ApplicationID.ToString();

			switch (application.ApplicationStatus)
			{
				case enApplicationStatus.New:
					lbStatus.Text = "New";
					break;

				case enApplicationStatus.Cancelled:
					lbStatus.Text = "Cancelled";
					break;

				case enApplicationStatus.Completed:
					lbStatus.Text = "Completed";
					break;

				default:
					lbStatus.Text = "Unknown";
					break;
			}

			clsApplicationType applicationType = clsApplicationType.LoadApplicationTypeInfo(application.ApplicationTypeID);
			lbFees.Text = applicationType.ApplicationFees.ToString("0.00");
			lbType.Text = applicationType.ApplicationTypeTitle;
			lbDate.Text = application.ApplicationDate.ToString("yyyy-MM-dd");
			lbStatusDate.Text = application.LastStatusDate.ToString("yyyy-MM-dd");

			lbCreatedBy.Text = clsUser.LoadUserInfo(application.CreatedByUser)?.UserName ?? "Unknown";

			DataTable dt = clsLocalDrivingLicenseFromView.GetFilterLocalDrivingLicenseApplications("LocalDrivingLicenseApplicationID", LocalDrivingLicenseID.ToString());

			if (dt.Rows.Count > 0)
			{
				DataRow row = dt.Rows[0];

				lbApplicationID.Text = row["LocalDrivingLicenseApplicationID"].ToString();
				lbApplicant.Text = row["FullName"].ToString();
				lbPassedTest.Text = $"{row["PassedTestCount"].ToString()}/3";
				lbAppliedForLicense.Text = row["ClassName"].ToString();
			}
			else
			{
				lbApplicationID.Text = "N/A";
			}
		}

		private void lblPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			frmPersonDetails frmPersonDetails = new frmPersonDetails(application.ApplicantPersonID);
			frmPersonDetails.ShowDialog();
		}
	}
}