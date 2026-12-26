using DVLD.License;
using DVLD.People;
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

namespace DVLD.Detained_Licenses
{
	public partial class frmManageDetainedLIcenses : Form
	{
		public frmManageDetainedLIcenses()
		{
			InitializeComponent();
		}

		private void _RefreshDetainedList()
		{
			dgvDetainedLicenses.DataSource = clsDetainedLicense.GetDetainedLicenseData();
			lbRecord.Text = $"Record #{dgvDetainedLicenses.RowCount}";
		}

		private void AdjustDataGridViewHeight()
		{
			int rowHeight = dgvDetainedLicenses.RowTemplate.Height;
			int totalHeight = dgvDetainedLicenses.ColumnHeadersHeight + (dgvDetainedLicenses.Rows.Count * rowHeight);
			dgvDetainedLicenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvDetainedLicenses.ScrollBars = ScrollBars.Vertical;
			dgvDetainedLicenses.RowHeadersVisible = false;
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			txtSearch.Text = string.Empty;

			if (comboBox1.SelectedIndex == 0) 
			{
				txtSearch.Visible = false;
				_RefreshDetainedList();
			}
			else
			{
				txtSearch.Visible = true;
			}
		}

		private void frmManageDetainedLIcenses_Load(object sender, EventArgs e)
		{
			AdjustDataGridViewHeight();
			_RefreshDetainedList();
			comboBox1.SelectedIndex = 0;
		}

		private void txtSearch_TextChanged(object sender, EventArgs e)
		{
			string filterText = txtSearch.Text.Trim().ToString();

			if (string.IsNullOrEmpty(filterText))
			{
				_RefreshDetainedList();
				return;
			}

			dgvDetainedLicenses.DataSource = clsDetainedLicense.GetFilterDetainedLicense(comboBox1.Text, filterText);
			lbRecord.Text = $"Record #{dgvDetainedLicenses.RowCount}";
		}

		private void btnDetaind_Click(object sender, EventArgs e)
		{
			frmDetainLicense detainLicense = new frmDetainLicense();
			detainLicense.ShowDialog();
		}

		private void btnRelease_Click(object sender, EventArgs e)
		{
			frmReleaseDetainLicense releaseDetainLicense = new frmReleaseDetainLicense();
			releaseDetainLicense.ShowDialog();
		}

		private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int PersonID = clsLicense.Find(Convert.ToInt32(dgvDetainedLicenses.CurrentRow.Cells[1].Value)).DriverInfo.PersonID;
			frmPersonDetails personDetails = new frmPersonDetails(PersonID);
			personDetails.ShowDialog();
		}

		private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmLicenseDetails licenseDetails = frmLicenseDetails.CreateWithLicenseID(Convert.ToInt32(dgvDetainedLicenses.CurrentRow.Cells[1].Value));
			licenseDetails.ShowDialog();
		}

		private void showLicensePersonHistoryToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int DriverID = clsLicense.Find(Convert.ToInt32(dgvDetainedLicenses.CurrentRow.Cells[1].Value)).DriverID;
			frmLicensesHistory licensesHistory = new frmLicensesHistory(DriverID);
			licensesHistory.ShowDialog();
		}

		private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmReleaseDetainLicense releaseDetainLicense = new frmReleaseDetainLicense();
			releaseDetainLicense.ShowDialog();
		}

		private void dgvDetainedLicenses_SelectionChanged(object sender, EventArgs e)
		{
			if (clsDetainedLicense.IsLicenseDetained(Convert.ToInt32(dgvDetainedLicenses.CurrentRow.Cells[1].Value)))
			{
				releaseDetainedLicenseToolStripMenuItem.Enabled = true;
			}
			else
			{
				releaseDetainedLicenseToolStripMenuItem.Enabled = false;
			}
		}
	}
}
