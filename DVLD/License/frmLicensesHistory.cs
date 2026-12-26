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

namespace DVLD.License
{
	public partial class frmLicensesHistory : Form
	{
		DataTable _LLdt, _ILdt;
		int _DriverID;

		public frmLicensesHistory()
		{
			InitializeComponent();
		}
		
		public frmLicensesHistory(int DriverID)
		{
			InitializeComponent();
			_DriverID = DriverID;
		}

		private void AdjustDataGridViewHeightForLocalL()
		{
			int rowHeight = dgvLocalLicense.RowTemplate.Height;
			int totalHeight = dgvLocalLicense.ColumnHeadersHeight + (dgvLocalLicense.Rows.Count * rowHeight);
			dgvLocalLicense.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvLocalLicense.ScrollBars = ScrollBars.Vertical;
			dgvLocalLicense.RowHeadersVisible = false;
		}

		private void AdjustDataGridViewHeightForInternationalL()
		{
			int rowHeight = dgvInternatioinalLicens.RowTemplate.Height;
			int totalHeight = dgvInternatioinalLicens.ColumnHeadersHeight + (dgvInternatioinalLicens.Rows.Count * rowHeight);
			dgvInternatioinalLicens.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvInternatioinalLicens.ScrollBars = ScrollBars.Vertical;
			dgvInternatioinalLicens.RowHeadersVisible = false;
		}

		private void frmLicensesHistory_Load(object sender, EventArgs e)
		{
			AdjustDataGridViewHeightForLocalL();
			AdjustDataGridViewHeightForInternationalL();
			ctrlPersonDetailsWithFind1.LoadInfo(clsDrivers.Find(_DriverID).PersonID);
			_LoadLocalLicenseInfo();
			_LoadInternationalLicenseInfo();
		}

		private void _LoadLocalLicenseInfo()
		{
			_LLdt = clsLicense.GetDriverLicensesInfo(_DriverID);

			dgvLocalLicense.DataSource = _LLdt;
			lbRecord.Text = $"Record #{dgvLocalLicense.RowCount}";
		}

		private void _LoadInternationalLicenseInfo()
		{
			_ILdt = clsInternationalLicense.GetDriverInternationalLicensesInfo(_DriverID);

			dgvInternatioinalLicens.DataSource = _ILdt;
			lbRecord.Text = $"Record #{dgvInternatioinalLicens.RowCount}";
		}

		private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (tabControl1.SelectedIndex == 0)
			{
				lbRecord.Text = $"Record #{dgvLocalLicense.RowCount}";
			}
			else
				lbRecord.Text = $"Record #{dgvLocalLicense.RowCount}";
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
