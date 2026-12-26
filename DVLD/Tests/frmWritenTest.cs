using DVLDBusinessLogicLayer;
using System;
using System.Windows.Forms;

namespace DVLD.Tests
{
	public partial class frmWrittenTest : Form
	{
		private int _LocalDrivingLicenseApplicationID, _TestType = 2;

		public frmWrittenTest()
		{
			InitializeComponent();
		}

		private void AdjustDataGridViewHeight()
		{
			int rowHeight = dgvAppointment.RowTemplate.Height;
			int totalHeight = dgvAppointment.ColumnHeadersHeight + (dgvAppointment.Rows.Count * rowHeight);
			dgvAppointment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvAppointment.ScrollBars = ScrollBars.Vertical;
			dgvAppointment.RowHeadersVisible = false;
		}

		public frmWrittenTest(int DrivingLicenseApplicationID, int ApplicationID)
		{
			InitializeComponent();
			_LocalDrivingLicenseApplicationID = DrivingLicenseApplicationID;
			ctrlApplicationDetails1.LoadApplicationDetails(ApplicationID, _LocalDrivingLicenseApplicationID);
		}

		private void button1_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void _RefreshAppointment()
		{
			dgvAppointment.DataSource = clsTestAppointment.GetTestAppointmentDataBytype(_TestType, _LocalDrivingLicenseApplicationID);
			if (dgvAppointment.RowCount > 0)
			{
				dgvAppointment.Columns["TestTypeID"].Visible = false;
				dgvAppointment.Columns["LocalDrivingLicenseApplicationID"].Visible = false;
				dgvAppointment.Columns["CreatedByUserID"].Visible = false;
			}
			lbRecord.Text = $"Record #{dgvAppointment.RowCount}";
		}

		private void btnAddVisionTest_Click(object sender, EventArgs e)
		{
			if (clsTestAppointment.CanNotAddNewTestAppointment(_TestType, _LocalDrivingLicenseApplicationID, false))
			{
				MessageBox.Show("There is already an active test appointment that must be completed before adding a new one.",
					"Cannot Add Appointment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (dgvAppointment.Rows.Count == 0 || dgvAppointment.CurrentRow == null)
			{
				ShowScheduleTestForm();
				return;
			}

			int testAppointmentID = Convert.ToInt32(dgvAppointment.CurrentRow.Cells[0].Value);

			clsTest test = clsTest.FindByTestAppointment(testAppointmentID);

			if (test != null && test.TestResult)
			{
				MessageBox.Show("You passed this exam already.", "Passed", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			ShowScheduleTestForm();
		}

		private void ShowScheduleTestForm(int TestAppointmentID = 0, bool EditMode = false)
		{
			if (TestAppointmentID != 0)
			{
				frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID,
					_TestType, TestAppointmentID, EditMode);
				frm.ShowDialog();
			}
			else
			{
				frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType, EditMode);
				frm.ShowDialog();
			}
			_RefreshAppointment();
		}

		private void edetToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int TestAppointmentID = Convert.ToInt32(dgvAppointment.CurrentRow.Cells[0].Value);
			ShowScheduleTestForm(TestAppointmentID, true);
		}

		private void takeToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmTakeTest frmTakeTest = new frmTakeTest(_LocalDrivingLicenseApplicationID, _TestType,
				Convert.ToInt32(dgvAppointment.CurrentRow.Cells[0].Value));
			frmTakeTest.ShowDialog();
			_RefreshAppointment();
		}

		private void frmVisionTest_Load(object sender, EventArgs e)
		{
			AdjustDataGridViewHeight();
			_RefreshAppointment();
		}
	}
}