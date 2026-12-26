using DVLD.People;
using DVLDBusinessLogicLayer;
using System.Windows.Forms;

namespace DVLD.People_Controls
{
	public partial class ctrlPersonDetails : UserControl
	{
		private clsPerson _Person;
		public int _PersonID { get; private set; }
		public string _NationalNo { get; private set; }

		public ctrlPersonDetails()
		{
			InitializeComponent();
		}

		public void LoadPersonDetails(int PersonID)
		{
			_Person = clsPerson.LoadPersonInfoByID(PersonID);

			if (_Person == null)
			{
				MessageBox.Show("There is no person with this ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				Form parentForm = this.FindForm();
				if (parentForm != null)
				{
					parentForm.Close();
				}
			}
			_PersonID = PersonID;
			_NationalNo = _Person.NationalNo;
			lbPersonID.Text = _PersonID.ToString();
			lbName.Text = _Person.FullName();
			lbNationalNo.Text = _Person.NationalNo;
			lbAddress.Text = _Person.Address;
			lbEmail.Text = _Person.Email;
			lbPhone.Text = _Person.Phone;
			lbDateOfBirth.Text = _Person.DateOfBirth.ToString();
			lbCountry.Text = clsCountries.Find(_Person.NationalityCountryID).CountryName;
			if (_Person.Gendor == 0)
			{
				pbGendor.Image = Properties.Resources.person_boy;
				lbGendor.Text = "Male";
			}
			else
			{
				pbGendor.Image = Properties.Resources.person_girl;
				lbGendor.Text = "Female";
			}
			if (_Person.ImagePath != "")
				pbPersonImage.ImageLocation = _Person.ImagePath;
			else
			{
				pbPersonImage.Image = (_Person.Gendor == 0) ? Properties.Resources.person_boy : Properties.Resources.person_girl;
			}
		}

		public void LoadPersonDetails(string NationalNo)
		{
			_Person = clsPerson.LoadPersonInfoByNationalNo(NationalNo);

			if (_Person == null)
			{
				MessageBox.Show("There is no person with this ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			_PersonID = _Person.PersonID;
			_NationalNo = NationalNo;
			lbPersonID.Text = _Person.PersonID.ToString();
			lbName.Text = _Person.FullName();
			lbNationalNo.Text = _Person.NationalNo;
			lbAddress.Text = _Person.Address;
			lbEmail.Text = _Person.Email;
			lbPhone.Text = _Person.Phone;
			lbDateOfBirth.Text = _Person.DateOfBirth.ToString();
			lbCountry.Text = clsCountries.Find(_Person.NationalityCountryID).CountryName;
			if (_Person.Gendor == 0)
			{
				pbGendor.Image = Properties.Resources.person_boy;
				lbGendor.Text = "Male";
			}
			else
			{
				pbGendor.Image = Properties.Resources.person_girl;
				lbGendor.Text = "Female";
			}
			if (_Person.ImagePath != "")
				pbPersonImage.ImageLocation = _Person.ImagePath;
			else
			{
				pbPersonImage.Image = (_Person.Gendor == 0) ? Properties.Resources.person_boy : Properties.Resources.person_girl;
			}
		}

		private void linkEditPerson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			frmPeopleAddEdit frmAddEdit = new frmPeopleAddEdit(_PersonID);
			frmAddEdit.ShowDialog();
			LoadPersonDetails(_PersonID);
		}
	}
}