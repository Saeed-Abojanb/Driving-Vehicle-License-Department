using DVLD.License;
using DVLD.Tests;
using DVLDBusinessLogicLayer;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVLD
{
	public partial class frmManageLocalDrivingLicenseApplication : Form
	{
		public frmManageLocalDrivingLicenseApplication()
		{
			InitializeComponent();
		}

		private void _RefreshLocaleDrivingLicenseApplication()
		{
			dgvLocalDrivingLicense.DataSource = clsLocalDrivingLicenseFromView.GetAllLocalDrivingLicenseApplications();
			dgvLocalDrivingLicense.Columns[0].HeaderText = "L.D.L ApplID";
			dgvLocalDrivingLicense.Columns[2].HeaderText = "National No";
			dgvLocalDrivingLicense.Columns[3].HeaderText = "Full Name";
			labelRecord.Text = $"Record #{dgvLocalDrivingLicense.RowCount}";
		}

		private void AdjustDataGridViewHeight()
		{
			int rowHeight = dgvLocalDrivingLicense.RowTemplate.Height;
			int totalHeight = dgvLocalDrivingLicense.ColumnHeadersHeight + (dgvLocalDrivingLicense.Rows.Count * rowHeight);
			dgvLocalDrivingLicense.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvLocalDrivingLicense.ScrollBars = ScrollBars.Vertical;
			dgvLocalDrivingLicense.RowHeadersVisible = false;
		}

		private void frmManageLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
		{
			AdjustDataGridViewHeight();
			_RefreshLocaleDrivingLicenseApplication();
			comboBox1.SelectedIndex = 0;
		}

		private string GetRealColumnName(string ColumnName)
		{
			switch (ColumnName)
			{
				case "L.D.L ApplID": return "LocalDrivingLicenseApplicationID";
				case "National No": return "NationalNo";
				case "Full Name": return "FullName";
				case "Status": return "Status";
				default: return ColumnName;
			}
		}

		private void btnAddNewLocal_Click(object sender, EventArgs e)
		{
			frmAddNewLocalLicense frmAddNewLocal = new frmAddNewLocalLicense();
			frmAddNewLocal.ShowDialog();
			_RefreshLocaleDrivingLicenseApplication();
		}

		private void txtSearch_TextChanged(object sender, EventArgs e)
		{
			string filterText = txtSearch.Text.Trim().ToString();

			if (string.IsNullOrEmpty(filterText))
			{
				_RefreshLocaleDrivingLicenseApplication();
				return;
			}

			string dbColumnName = GetRealColumnName(comboBox1.Text);

			dgvLocalDrivingLicense.DataSource = clsLocalDrivingLicenseFromView.GetFilterLocalDrivingLicenseApplications(dbColumnName, filterText);
			labelRecord.Text = $"Record #{dgvLocalDrivingLicense.RowCount}";
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (comboBox1.SelectedIndex != 0 && comboBox1.SelectedIndex != 4)
			{
				cmbStatus.Visible = false;
				txtSearch.Visible = true;
			}
			else
			{
				txtSearch.Text = string.Empty;
				if (comboBox1.SelectedIndex == 0)
				{
					cmbStatus.Visible = false;
					txtSearch.Visible = false;
					_RefreshLocaleDrivingLicenseApplication();
				}
				else
				{
					txtSearch.Visible = false;
					cmbStatus.Visible = true;
					cmbStatus.SelectedIndex = 0;
				}
			}
		}

		private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (cmbStatus.SelectedIndex)
			{
				case 0:
					_RefreshLocaleDrivingLicenseApplication();
					break;

				case 1:
					dgvLocalDrivingLicense.DataSource = clsLocalDrivingLicenseFromView.GetFilterLocalDrivingLicenseApplications(
						GetRealColumnName(comboBox1.Text.Trim()), "New");
					labelRecord.Text = $"Record #{dgvLocalDrivingLicense.RowCount}";
					break;

				case 2:
					dgvLocalDrivingLicense.DataSource = clsLocalDrivingLicenseFromView.GetFilterLocalDrivingLicenseApplications(
											GetRealColumnName(comboBox1.Text.Trim()), "Cancelled");
					labelRecord.Text = $"Record #{dgvLocalDrivingLicense.RowCount}";
					break;

				case 3:
					dgvLocalDrivingLicense.DataSource = clsLocalDrivingLicenseFromView.GetFilterLocalDrivingLicenseApplications(
						GetRealColumnName(comboBox1.Text.Trim()), "Completed");
					labelRecord.Text = $"Record #{dgvLocalDrivingLicense.RowCount}";
					break;
			}
		}

		private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Are you suer?", "Conferm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				int ApplicationID = clsLocalDrivingLicense.GetLocalDrivingLicenseApplication(Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value)).ApplicationID;
				clsApplication application = clsApplication.Find(ApplicationID);
				if (application.Cancel())
				{
					MessageBox.Show("Status Updated", "Done", MessageBoxButtons.OK);
					_RefreshLocaleDrivingLicenseApplication();
				}
				else
					MessageBox.Show("Status Updated Faild", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Are you sure?", "Conferm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				clsLocalDrivingLicense clsLocal = clsLocalDrivingLicense.GetLocalDrivingLicenseApplication(Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value));
				if (clsLocalDrivingLicense.DeleteLocalDrivingLicenseApplication(clsLocal.LocaleDrivingLicenseApplicationID))
				{
					if (clsApplication.DeleteApplication(clsLocal.ApplicationID))
					{
						MessageBox.Show("Application Deleted Successfuly", "Delete", MessageBoxButtons.OK);
						_RefreshLocaleDrivingLicenseApplication();
					}
					else
					{
						MessageBox.Show("Application Deleted Faild", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
			}
		}

		private void dgvLocalDrivingLicense_SelectionChanged(object sender, EventArgs e)
		{

			int PassedTestCount = Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells["PassedTestCount"].Value);
			int LocalDrivingLicenseApplicationID = Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value);
				ChangeStripMenu(PassedTestCount,LocalDrivingLicenseApplicationID);	
		}

		private void ChangeStripMenu(int PassedTestCount,int LocalDrivingLicenseApplicationID)
		{

			if (dgvLocalDrivingLicense.CurrentRow == null)
			{
				return;
			}

			string NationalNo = dgvLocalDrivingLicense.CurrentRow.Cells["NationalNo"].Value.ToString();
			string LicenseClassName = dgvLocalDrivingLicense.CurrentRow.Cells["ClassName"].Value.ToString();

			issueDrivingLicenToolStripMenuItem.Enabled = false;
			switch (PassedTestCount)
			{
				case 0:
					visionTestToolStripMenuItem.Enabled = true;
					break;
				case 1:
					visionTestToolStripMenuItem.Enabled = false;
					WrittenTestToolStripMenuItem.Enabled = true;
					break;
				case 2:
					visionTestToolStripMenuItem.Enabled = false;
					WrittenTestToolStripMenuItem.Enabled = false;
					streetTestToolStripMenuItem.Enabled = true;
					break;
				case 3:
					visionTestToolStripMenuItem.Enabled = false;
					WrittenTestToolStripMenuItem.Enabled = false;
					streetTestToolStripMenuItem.Enabled = false;
					if(!clsApplication.IsApplicationCompletedByLocalDrivingLicenseID(LocalDrivingLicenseApplicationID)&&
						!clsLicense.DoesDriverHaveActiveLicenseOfSameClass(NationalNo,LicenseClassName))
					issueDrivingLicenToolStripMenuItem.Enabled = true;
					break;
			}
		}

		private void visionTestToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int LocalDrivingLicenseApplicationID = Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value);
			int ApplicationID = clsLocalDrivingLicense.GetLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID).ApplicationID;
			frmVisionTest frmVisionTest = new frmVisionTest(LocalDrivingLicenseApplicationID, ApplicationID);
			frmVisionTest.ShowDialog();
			_RefreshLocaleDrivingLicenseApplication();

		}

		private void WrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int LocalDrivingLicenseApplicationID = Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value);
			int ApplicationID = clsLocalDrivingLicense.GetLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID).ApplicationID;
			frmWrittenTest frmWrittenTest = new frmWrittenTest(LocalDrivingLicenseApplicationID, ApplicationID);
			frmWrittenTest.ShowDialog();
			_RefreshLocaleDrivingLicenseApplication();

		}

		private void streetTestToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int LocalDrivingLicenseApplicationID = Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value);
			int ApplicationID = clsLocalDrivingLicense.GetLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID).ApplicationID;
			frmStreet frmStreetTest = new frmStreet(LocalDrivingLicenseApplicationID, ApplicationID);
			frmStreetTest.ShowDialog();
			_RefreshLocaleDrivingLicenseApplication();

		}

		private void issueDrivingLicenToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int LocalDrivingLicensApplicationID = Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value);		
			string ClassName = dgvLocalDrivingLicense.CurrentRow.Cells[1].Value.ToString();
			int UserID = clsCurrentUser.CurrentUser.UserID;
			string ErrorMessage = "";

			clsLicense NewLicense = clsLicense.IssueLicense(LocalDrivingLicensApplicationID, ClassName, out ErrorMessage);

			if (NewLicense != null)
			{
				MessageBox.Show("License Issued Successfully with ID = " + NewLicense.LicenseID,
								"Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			else
			{
				MessageBox.Show("Failed to issue the license. Error: " + ErrorMessage,
								"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

			_RefreshLocaleDrivingLicenseApplication();
		}

		private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int LocalDrivingLicenseID = Convert.ToInt32(dgvLocalDrivingLicense.CurrentRow.Cells[0].Value);
			frmLicenseDetails frmLicenseDetails = new frmLicenseDetails(LocalDrivingLicenseID);
			frmLicenseDetails.ShowDialog();

		}
	}
}