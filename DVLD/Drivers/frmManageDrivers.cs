using DVLDBusinessLogicLayer;
using System;
using System.Windows.Forms;

namespace DVLD.Drivers
{
	public partial class frmManageDrivers : Form
	{
		public frmManageDrivers()
		{
			InitializeComponent();
		}

		private void AdjustDataGridViewHeight()
		{
			int rowHeight = dgvDrivers.RowTemplate.Height;
			int totalHeight = dgvDrivers.ColumnHeadersHeight + (dgvDrivers.Rows.Count * rowHeight);
			dgvDrivers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvDrivers.ScrollBars = ScrollBars.Vertical;
			dgvDrivers.RowHeadersVisible = false;
		}

		private void _RefreshDrivers()
		{
			dgvDrivers.DataSource = clsDrivers.GetAllDriversData();
			labelRecord.Text = $"Record #{dgvDrivers.RowCount}";
		}

		private void frmManageDrivers_Load(object sender, EventArgs e)
		{
			AdjustDataGridViewHeight();
			_RefreshDrivers();
			cmbFilterBy.SelectedIndex = 0;
		}

		private string GetRealColumnName(string ColumnName)
		{
			switch (ColumnName)
			{
				case "Person ID": return "PersonID";
				case "National No": return "NationalNo";
				case "Full Name": return "FullName";
				case "Driver ID": return "DriverID";
				default:
					return ColumnName;
			}
		}

		private void txtSearch_TextChanged(object sender, EventArgs e)
		{
			string filterText = txtSearch.Text.Trim().ToString();

			if (string.IsNullOrEmpty(filterText))
			{
				_RefreshDrivers();
				return;
			}

			string dbCloumnName = GetRealColumnName(cmbFilterBy.Text.Trim());

			dgvDrivers.DataSource = clsDrivers.GetFilterDriversDate(dbCloumnName, filterText);
			labelRecord.Text = $"Record #{dgvDrivers.RowCount}";
		}

		private void cmbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmbFilterBy.SelectedIndex == 0)
			{
				txtSearch.Text = string.Empty;
				txtSearch.Visible = false;
			}
			else
			{
				txtSearch.Visible = true;
			}
		}

		private void txtSearch_KeyDown(object sender, KeyEventArgs e)
		{
			if (cmbFilterBy.Text == "Person ID" || cmbFilterBy.Text == "Driver ID")
			{
				if (e.Control && e.KeyCode == Keys.V)
				{
					e.SuppressKeyPress = true;
				}
			}
		}

		private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (cmbFilterBy.Text == "PersonID" || cmbFilterBy.Text == "Driver ID")
			{
				if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
				{
					e.Handled = true;
				}
			}
		}
	}
}