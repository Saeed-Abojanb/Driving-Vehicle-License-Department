using DVLDBusinessLogicLayer;
using System;
using System.Windows.Forms;

namespace DVLD.Application_Types
{
	public partial class frmManageApplicationTypes : Form
	{
		public frmManageApplicationTypes()
		{
			InitializeComponent();
		}

		private void AdjustDataGridViewHeight()
		{
			int rowHeight = dgvApplicationTypes.RowTemplate.Height;
			int totalHeight = dgvApplicationTypes.ColumnHeadersHeight + (dgvApplicationTypes.Rows.Count * rowHeight);
			dgvApplicationTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvApplicationTypes.ScrollBars = ScrollBars.Vertical;
			dgvApplicationTypes.RowHeadersVisible = false;
		}

		private void _RefreshApplicationTypes()
		{
			dgvApplicationTypes.DataSource = clsApplicationType.GetApplicationTypeInfo();
			labelRecord.Text = $"Record #{dgvApplicationTypes.RowCount}";
		}

		private void button1_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void frmManageApplicationTypes_Load(object sender, EventArgs e)
		{
			AdjustDataGridViewHeight();
			_RefreshApplicationTypes();
		}

		private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmEditApplicationType frmEditApplicationType = new frmEditApplicationType(Convert.ToInt32(dgvApplicationTypes.CurrentRow.Cells[0].Value));
			frmEditApplicationType.ShowDialog();
			_RefreshApplicationTypes();
		}
	}
}