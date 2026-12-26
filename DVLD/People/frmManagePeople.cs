using DVLD.People;
using DVLDBusinessLogicLayer;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVLD
{
	public partial class frmManagePeople : Form
	{
		private DataTable _dt = new DataTable();

		public frmManagePeople()
		{
			InitializeComponent();
		}

		private void initDataTable()
		{
			_dt.Columns.Add("PersonID", typeof(int));
			_dt.Columns.Add("NationalNo", typeof(string));
			_dt.Columns.Add("First Name", typeof(string));
			_dt.Columns.Add("Second Name", typeof(string));
			_dt.Columns.Add("Third Name", typeof(string));
			_dt.Columns.Add("Last Name", typeof(string));
			_dt.Columns.Add("Gendor", typeof(string));
			_dt.Columns.Add("Date Of Birth", typeof(DateTime));
			_dt.Columns.Add("Nationality", typeof(string));
			_dt.Columns.Add("Phone", typeof(string));
			_dt.Columns.Add("Email", typeof(string));
		}

		private void _RefreshPeople()
		{
			_dt.Clear();
			lbRecordCount.Text = "Record(s) #";
			DataTable dt = clsPerson.GetAllPeople();

			foreach (DataRow row in dt.Rows)
			{
				string Gendor = Convert.ToInt16(row["Gendor"]) == 0 ? "Male" : "Female";

				string Nationality = clsCountries.Find((int)row["NationalityCountryID"]).CountryName;
				_dt.Rows.Add(row["PersonID"], row["NationalNo"], row["FirstName"], row["SecondName"], row["ThirdName"],
					row["LastName"], Gendor, row["DateOfBirth"], Nationality, row["Phone"], row["Email"]);
			}
			dgvPeople.DataSource = _dt;
			lbRecordCount.Text += _dt.Rows.Count;
			dgvPeople.Columns["First Name"].SortMode = DataGridViewColumnSortMode.Automatic;
			dgvPeople.Columns["Last Name"].SortMode = DataGridViewColumnSortMode.Automatic;
			dgvPeople.Columns["Date Of Birth"].SortMode = DataGridViewColumnSortMode.Automatic;
			foreach (DataGridViewColumn column in dgvPeople.Columns)
			{
				if (column.Name != "First Name" && column.Name != "Last Name" && column.Name != "Date Of Birth")
					column.SortMode = DataGridViewColumnSortMode.NotSortable;
			}
		}

		private void AdjustDataGridViewHeight()
		{
			int rowHeight = dgvPeople.RowTemplate.Height;
			int totalHeight = dgvPeople.ColumnHeadersHeight + (dgvPeople.Rows.Count * rowHeight);
			dgvPeople.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvPeople.ScrollBars = ScrollBars.Vertical;
			dgvPeople.RowHeadersVisible = false;
		}

		private void frmPeopleList_Load(object sender, EventArgs e)
		{
			initDataTable();
			_RefreshPeople();
			AdjustDataGridViewHeight();
			comboBox1.SelectedIndex = 0;
		}

		private void btnAddNew_Click(object sender, EventArgs e)
		{
			frmPeopleAddEdit frmAddUpdate = new frmPeopleAddEdit();
			frmAddUpdate.ShowDialog();
			_RefreshPeople();
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (comboBox1.Text)
			{
				case "Nope":
					txtSearch.Visible = false;
					break;

				case "NationalNo":
					txtSearch.Visible = true;
					break;

				case "First Name":
					txtSearch.Visible = true;
					break;

				case "Second Name":
					txtSearch.Visible = true;
					break;

				case "Third Name":
					txtSearch.Visible = true;
					break;

				case "Last Name":
					txtSearch.Visible = true;
					break;

				case "Date Of Birth":
					txtSearch.Visible = true;
					break;

				case "Phone":
					txtSearch.Visible = true;
					break;

				case "Email":
					txtSearch.Visible = true;
					break;

				case "Gendor":
					txtSearch.Visible = true;
					break;

				default:
					txtSearch.Visible = true;
					break;
			}
		}

		private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Are you suer", "Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				if (clsPerson.DeletePerson((int)dgvPeople.CurrentRow.Cells[0].Value))
				{
					MessageBox.Show("Deleted Successfuly", "Done", MessageBoxButtons.OK);
					_RefreshPeople();
				}
				else
					MessageBox.Show("Deleted Faild", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void updateToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmPeopleAddEdit frmAddEdit = new frmPeopleAddEdit((int)dgvPeople.CurrentRow.Cells[0].Value);
			frmAddEdit.ShowDialog();
			_RefreshPeople();
		}

		private void showInfoToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmPersonDetails frmDetails = new frmPersonDetails((int)dgvPeople.CurrentRow.Cells[0].Value);
			frmDetails.ShowDialog();
			_RefreshPeople();
		}

		private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmPeopleAddEdit frmAddUpdate = new frmPeopleAddEdit();
			frmAddUpdate.ShowDialog();
			_RefreshPeople();
		}

		private string GetRealColumnName(string displayName)
		{
			switch (displayName)
			{
				case "PersonID": return "PersonID";
				case "NationalNo": return "NationalNo";
				case "First Name": return "FirstName";
				case "Second Name": return "SecondName";
				case "Third Name": return "ThirdName";
				case "Last Name": return "LastName";
				case "Gendor": return "Gendor";
				case "Email": return "Email";
				case "Phone": return "Phone";
				case "Date Of Birth": return "DateOfBirth";
				default: return "NationalNo"; // افتراضي
			}
		}

		private void txtSearch_TextChanged(object sender, EventArgs e)
		{
			string filterText = txtSearch.Text.Trim().ToString();

			if (string.IsNullOrEmpty(filterText))
			{
				_RefreshPeople();
				return;
			}

			if (comboBox1.SelectedItem == null)
				return;

			string selectedDisplayColumn = comboBox1.Text;
			string dbColumn = GetRealColumnName(selectedDisplayColumn);

			try
			{
				DataTable filteredData = clsPerson.GetFilterPeople(dbColumn, filterText);

				_dt.Clear();

				foreach (DataRow row in filteredData.Rows)
				{
					string Gendor = Convert.ToInt16(row["Gendor"]) == 0 ? "Male" : "Female";
					string Nationality = clsCountries.Find((int)row["NationalityCountryID"]).CountryName;

					_dt.Rows.Add(row["PersonID"], row["NationalNo"], row["FirstName"], row["SecondName"], row["ThirdName"],
						row["LastName"], Gendor, row["DateOfBirth"], Nationality, row["Phone"], row["Email"]);
				}

				dgvPeople.DataSource = _dt;
				lbRecordCount.Text = $"Record(s) #:{_dt.Rows.Count}";
			}
			catch (Exception ex)
			{
				MessageBox.Show("An error occurred during filtering:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (comboBox1.Text == "PersonID")
			{
				if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
				{
					e.Handled = true;
				}
			}
		}

		private void txtSearch_KeyDown(object sender, KeyEventArgs e)
		{
			if (comboBox1.Text == "PersonID")
			{
				if (e.Control && e.KeyCode == Keys.V)
				{
					e.SuppressKeyPress = true;
				}
			}
		}
	}
}