using DVLDBusinessLogicLayer;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVLD.TestControls
{
	public partial class ctrlScheduleTest : UserControl
	{
		private enum enTestType
		{ Vision = 1, Write = 2, Street = 3 }

		private int _TestTypeID, _TestAppointmentID;
		private bool _EditMode = false;

		public ctrlScheduleTest()
		{
			InitializeComponent();
		}

		private void _ChangeImageAndTitel(int TestTypeID)
		{
			switch ((enTestType)TestTypeID)
			{
				case enTestType.Vision:
					pbTestImage.Image = Properties.Resources.Vision_100;
					gbTestType.Text = "Vision Test";
					break;

				case enTestType.Write:
					pbTestImage.Image = Properties.Resources.Written_Test_100;
					gbTestType.Text = "Written Test";
					break;

				case enTestType.Street:
					pbTestImage.Image = Properties.Resources.driving_test_100;
					gbTestType.Text = "Driving Test";
					break;
			}
		}

		private void _FillInfo(DataRow row,int TestTypeID)
		{
			lbDLAppID.Text = row["LocalDrivingLicenseApplicationID"].ToString();
			lbDrivingClass.Text = row["ClassName"].ToString();
			lbName.Text = row["FullName"].ToString();

			int licenseAppID = Convert.ToInt32(row["LocalDrivingLicenseApplicationID"]);

			int trialCount = clsTestAppointment.GetTestAppointmentCount(TestTypeID, licenseAppID);
			lbTrial.Text = trialCount.ToString();

			clsTestTypes testType = clsTestTypes.LoadTestTypeInfo(TestTypeID);
			lbFees.Text = testType.TestTypeFees.ToString("0.00");

			if (trialCount > 0)
			{
				gbRetackTest.Enabled = true;

				const int RetestApplicationTypeID = 8;
				clsApplicationType retestAppType = clsApplicationType.LoadApplicationTypeInfo(RetestApplicationTypeID);

				decimal appFees = retestAppType.ApplicationFees;
				decimal testFees = testType.TestTypeFees;
				decimal totalFees = appFees + testFees;

				lbAppFees.Text = appFees.ToString("0.00");
				lbTotalFees.Text = totalFees.ToString("0.00");
			}
			else
			{
				gbRetackTest.Enabled = false;
				lbAppFees.Text = "0.00";
				lbTotalFees.Text = testType.TestTypeFees.ToString("0.00");
			}
		}

		public void LoadDLInfo(int drivingLicenseInfoID, int testTypeID, bool EditMode = false)
		{
			DataTable dt = clsLocalDrivingLicenseFromView.GetFilterLocalDrivingLicenseApplications(
				"LocalDrivingLicenseApplicationID",
				drivingLicenseInfoID.ToString());

			if (dt.Rows.Count == 0)
			{
				MessageBox.Show("No driving license application found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			_EditMode = EditMode;
			_TestTypeID = testTypeID;
			_ChangeImageAndTitel(testTypeID);


			_FillInfo(dt.Rows[0], testTypeID);
		}

		public void LoadDLInfo(int drivingLicenseInfoID, int testTypeID,int TestAppointmentID, bool EditMode = false)
		{
			DataTable dt = clsLocalDrivingLicenseFromView.GetFilterLocalDrivingLicenseApplications(
				"LocalDrivingLicenseApplicationID",
				drivingLicenseInfoID.ToString());

			if (dt.Rows.Count == 0)
			{
				MessageBox.Show("No driving license application found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			_TestAppointmentID = TestAppointmentID;
			_EditMode = EditMode;
			_TestTypeID = testTypeID;
			_ChangeImageAndTitel(testTypeID);


			_FillInfo(dt.Rows[0], testTypeID);
		}


		private void ctrlScheduleTest_Load(object sender, EventArgs e)
		{
			dtpDate.MinDate = DateTime.Now;
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Are you sure you want to schedule this appointment?",
				"Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				if (!int.TryParse(lbDLAppID.Text, out int licenseAppID))
				{
					MessageBox.Show("Invalid License Application ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				if (!decimal.TryParse(lbTotalFees.Text, out decimal paidFees))
				{
					MessageBox.Show("Invalid fees amount.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				clsTestAppointment appointment = new clsTestAppointment
				{
					TestTypeID = _TestTypeID,
					LocalDrivingLicenseApplicationID = licenseAppID,
					AppointmentDate = dtpDate.Value,
					PaidFees = paidFees,
					CreatedByUserID = clsCurrentUser.CurrentUser.UserID,
					isLocked = false
				};

				if (_EditMode)
				{
					appointment.Mode = clsTestAppointment.enMode.Update;
					appointment.TestAppointmentID = _TestAppointmentID;
				}
				else
				{
					appointment.Mode = clsTestAppointment.enMode.AddNew;
				}

				if (appointment.Save())
				{
					btnSave.Enabled = false;
					dtpDate.Enabled = false;
					MessageBox.Show("Appointment saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

					lbTestAppID.Text = appointment.TestAppointmentID.ToString();
				}
				else
				{
					MessageBox.Show("Appointment save failed.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}
	}
}