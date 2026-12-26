using DVLDBusinessLogicLayer;
using System;
using System.Windows.Forms;

namespace DVLD.Test_Types
{
	public partial class frmManageTestTypes : Form
	{
		public frmManageTestTypes()
		{
			InitializeComponent();
		}

		private void AdjustDataGridViewHeight()
		{
			int rowHeight = dgvTestTypes.RowTemplate.Height;
			int totalHeight = dgvTestTypes.ColumnHeadersHeight + (dgvTestTypes.Rows.Count * rowHeight);
			dgvTestTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvTestTypes.ScrollBars = ScrollBars.Vertical;
			dgvTestTypes.RowHeadersVisible = false;
		}

		private void _RefreshTestTypes()
		{
			dgvTestTypes.DataSource = clsTestTypes.GetTestTypes();
			labelRecord.Text = $"Record #{dgvTestTypes.RowCount}";
		}

		private void frmManageTestTypes_Load(object sender, EventArgs e)
		{
			AdjustDataGridViewHeight();
			_RefreshTestTypes();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmEditTestType frmEditTestType = new frmEditTestType(Convert.ToInt32(dgvTestTypes.CurrentRow.Cells[0].Value));
			frmEditTestType.ShowDialog();
			_RefreshTestTypes();
		}
	}
}