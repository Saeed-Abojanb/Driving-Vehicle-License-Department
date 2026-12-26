using System;
using System.Windows.Forms;

namespace DVLD.Tests
{
	public partial class frmScheduleTest : Form
	{
		public frmScheduleTest()
		{
			InitializeComponent();
		}

		public frmScheduleTest(int DrivingLicenseApplicationID, int TestTypeID, bool EditMode = false)
		{
			InitializeComponent();
			ctrlScheduleTest1.LoadDLInfo(DrivingLicenseApplicationID, TestTypeID, EditMode);
		}

		public frmScheduleTest(int DrivingLicenseApplicationID, int TestTypeID,int TestAppointmentID, bool EditMode = false)
		{
			InitializeComponent();
			ctrlScheduleTest1.LoadDLInfo(DrivingLicenseApplicationID, TestTypeID, TestAppointmentID, EditMode);
		}

		private void button1_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}