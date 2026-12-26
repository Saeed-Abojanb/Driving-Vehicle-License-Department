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
using System.Xml.Linq;

namespace DVLD.Tests
{
	public partial class frmTakeTest : Form
	{
		private enum enTestType
		{ Vision = 1, Write = 2, Street = 3 }

		private int _LocalDrivingLicenseApplicationID, _TestTypeID, _TestAppointmentID;

		public frmTakeTest()
		{
			InitializeComponent();
		}

		public frmTakeTest(int LocaleDrivingLicenseApplicationID,int TestTypeID,int TestAppointmentID)
		{
			InitializeComponent();
			_LocalDrivingLicenseApplicationID = LocaleDrivingLicenseApplicationID;
			_TestTypeID = TestTypeID;
			_TestAppointmentID = TestAppointmentID;
			LoadDLInfo(_LocalDrivingLicenseApplicationID, _TestTypeID, _TestAppointmentID);
		}


		public void LoadDLInfo(int drivingLicenseInfoID, int testTypeID , int TestAppointmentID)
		{
			DataTable dt = clsLocalDrivingLicenseFromView.GetFilterLocalDrivingLicenseApplications(
				"LocalDrivingLicenseApplicationID",
				drivingLicenseInfoID.ToString());

			if (dt.Rows.Count == 0)
			{
				MessageBox.Show("No driving license application found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			_TestTypeID = testTypeID;
			switch ((enTestType)testTypeID)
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

			DataRow row = dt.Rows[0];

			lbDLAppID.Text = row["LocalDrivingLicenseApplicationID"].ToString();
			lbDrivingClass.Text = row["ClassName"].ToString();
			lbName.Text = row["FullName"].ToString();
			lbDate.Text = clsTestAppointment.Find(TestAppointmentID).AppointmentDate.ToString("yyyy-MM-dd");
			rdbFail.Checked = true;
			int licenseAppID = Convert.ToInt32(row["LocalDrivingLicenseApplicationID"]);

			int trialCount = clsTestAppointment.GetTestAppointmentCount(testTypeID, licenseAppID);
			lbTrial.Text = trialCount.ToString();

			clsTestTypes testType = clsTestTypes.LoadTestTypeInfo(testTypeID);
			lbFees.Text = testType.TestTypeFees.ToString("0.00");
		}

		private clsTest _FillTestInfo()
		{
			clsTest clsTest = new clsTest();

			clsTest.TestAppointmentID = _TestAppointmentID;
			clsTest.TestResult = (rdbPass.Checked) ? true : false;
			clsTest.Notes = txtNotes.Text.Trim();
			clsTest.CreatedByUsreID = clsCurrentUser.CurrentUser.UserID;

			return clsTest;
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Are You Sure?", "conferm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				clsTest clsTest = _FillTestInfo();

				if (clsTest.Save())
				{
					lbTestID.Text = clsTest.TestID.ToString();
					btnSave.Enabled = false;
					clsTestAppointment.UpdateTestAppointmentLock(_TestAppointmentID, true);
					MessageBox.Show("Saved Successfuly", "Successful", MessageBoxButtons.OK);
				}
				else
					MessageBox.Show("Saved Failed", "Failed", MessageBoxButtons.OK);
			}
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		
	}
}
