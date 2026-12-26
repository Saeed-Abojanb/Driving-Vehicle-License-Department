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

namespace DVLD.International_License
{
	public partial class frmManageInternationalLicense : Form
	{
		public frmManageInternationalLicense()
		{
			InitializeComponent();
		}

		private void _RefreshInternationalLicense()
		{
			dgvInternationalLicense.DataSource = clsInternationalLicense.GetAllInternationalLicenses();
			dgvInternationalLicense.Columns[0].HeaderText = "Int.License ID";
			dgvInternationalLicense.Columns[1].HeaderText = "Application ID";
			dgvInternationalLicense.Columns[2].HeaderText = "Driver ID";
			dgvInternationalLicense.Columns[3].HeaderText = "L.License ID";
			dgvInternationalLicense.Columns[4].HeaderText = "Issue Date";
			dgvInternationalLicense.Columns[5].HeaderText = "Expiration Date";
			dgvInternationalLicense.Columns[6].HeaderText = "Status";
			lbRecord.Text = $"Record #{dgvInternationalLicense.RowCount}";
		}

		private void AdjustDataGridViewHeight()
		{
			int rowHeight = dgvInternationalLicense.RowTemplate.Height;
			int totalHeight = dgvInternationalLicense.ColumnHeadersHeight + (dgvInternationalLicense.Rows.Count * rowHeight);
			dgvInternationalLicense.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvInternationalLicense.ScrollBars = ScrollBars.Vertical;
			dgvInternationalLicense.RowHeadersVisible = false;
		}

		private void btnAddNewLocal_Click(object sender, EventArgs e)
		{
			frmIssueInternationalLicense NewIL = new frmIssueInternationalLicense();
			NewIL.ShowDialog();
			_RefreshInternationalLicense();
		}

		private void frmManageInternationalLicense_Load(object sender, EventArgs e)
		{
			AdjustDataGridViewHeight();
			_RefreshInternationalLicense();
			comboBox1.SelectedIndex = 0;
		}

		private string _GetRealColumnName(string ColumnName)
		{
			switch (ColumnName)
			{
				case "Int.License ID": return "InternationalLicenseID";
				case "Application ID":return "ApplicationID";
				case "Driver ID":return "DriverID";
				case "L.License ID": return "IssuedUsingLocalLicenseID";
				case "Issue Date":return "IssueDate";
				case "Expiration Date":return "ExpirationDate";
				case "Status":return "IsActive";
				default:
					return "DriverID";
			}
		}

		private void txtSearch_TextChanged(object sender, EventArgs e)
		{
			string filterText = txtSearch.Text.Trim().ToString();

			if (string.IsNullOrEmpty(filterText))
			{
				_RefreshInternationalLicense();
				return;
			}

			string dbColumnName = _GetRealColumnName(comboBox1.Text);

			dgvInternationalLicense.DataSource = clsInternationalLicense.GetFilterILInfo(dbColumnName, filterText);
			lbRecord.Text = $"Record #{dgvInternationalLicense.RowCount}";
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (comboBox1.SelectedIndex != 0 && comboBox1.SelectedIndex != 7)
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
					_RefreshInternationalLicense();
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
			string dbColumnName = "IsActive";
			switch (cmbStatus.SelectedIndex)
			{
				case 0:
					_RefreshInternationalLicense();
					break;

				case 1:
					
					dgvInternationalLicense.DataSource = clsInternationalLicense.GetFilterILInfo(dbColumnName, 1.ToString());
					lbRecord.Text = $"Record #{dgvInternationalLicense.RowCount}";
					break;

				case 2:
					dgvInternationalLicense.DataSource = clsInternationalLicense.GetFilterILInfo(dbColumnName, 0.ToString());
					lbRecord.Text = $"Record #{dgvInternationalLicense.RowCount}";
					break;
			}
		}

		private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int DriverID = Convert.ToInt32(dgvInternationalLicense.CurrentRow.Cells["DriverID"].Value);
			int PersonID = clsDrivers.Find(DriverID).PersonID;
			frmPersonDetails personDetails = new frmPersonDetails(PersonID);
			personDetails.ShowDialog();

		}

		private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int LicenseID = Convert.ToInt32(dgvInternationalLicense.CurrentRow.Cells["IssuedUsingLocalLicenseID"].Value);
			frmInternationalLicenseDetails licenseDetails = new frmInternationalLicenseDetails(LicenseID);
			licenseDetails.ShowDialog();
		}

		private void showPToolStripMenuItem_Click(object sender, EventArgs e)
		{
			int DriverID = Convert.ToInt32(dgvInternationalLicense.CurrentRow.Cells["DriverID"].Value);
			frmLicensesHistory licensesHistory = new frmLicensesHistory(DriverID);
			licensesHistory.ShowDialog();
		}
	}
}
