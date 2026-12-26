using DVLDBusinessLogicLayer;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVLD
{
	public partial class frmAddNewLocalLicense : Form
	{
		private DataTable dt;

		public frmAddNewLocalLicense()
		{
			InitializeComponent();
		}

		private void btnNext_Click(object sender, EventArgs e)
		{
			tabControl1.SelectedTab = tabPage2;
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Are you sure?", "Add Application", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				if (!clsLocalDrivingLicense.IsApplicationExist(ctrlPersonDetailsWithFind1._NationalNo, cmbLicenseClass.Text))
				{
					clsApplication application = new clsApplication();
					clsLocalDrivingLicense localDrivingLicense = new clsLocalDrivingLicense();
					application.ApplicantPersonID = ctrlPersonDetailsWithFind1._PersonID;
					application.ApplicationDate = DateTime.Now;
					application.ApplicationTypeID = 1;
					application.ApplicationStatus = enApplicationStatus.New;
					application.LastStatusDate = DateTime.Now;
					application.PaidFees = Convert.ToDecimal(labelPaidFees.Text);
					application.CreatedByUser = clsCurrentUser.CurrentUser.UserID;

					if (application.Save())
					{
						localDrivingLicense.ApplicationID = application.ApplicationID;
						localDrivingLicense.LicenseClassID = cmbLicenseClass.SelectedIndex + 1;
						if (localDrivingLicense.AddNewLocalDrivingLicenseApplication())
						{
							MessageBox.Show("Application saved successfuly", "Done", MessageBoxButtons.OK);
							labelApplicationID.Text = application.ApplicationID.ToString();
						}
						else
							MessageBox.Show("Application saved faild", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
				else
					MessageBox.Show("This Person has application in the same class try another class",
						"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void _FillCmbLicenseClass()
		{
			dt = clsLicenseClasses.GetAllLicenseClasses();

			foreach (DataRow row in dt.Rows)
			{
				cmbLicenseClass.Items.Add(row["ClassName"]);
			}
		}

		private void frmAddNewLocalLicense_Load(object sender, EventArgs e)
		{
			_FillCmbLicenseClass();
			cmbLicenseClass.SelectedIndex = 2;
			labelApplicationDate.Text = DateTime.Now.ToString();
			labelCreatedBy.Text = clsCurrentUser.CurrentUser.UserName;
			labelPaidFees.Text = clsApplicationType.LoadApplicationTypeInfo(1).ApplicationFees.ToString();
		}
	}
}