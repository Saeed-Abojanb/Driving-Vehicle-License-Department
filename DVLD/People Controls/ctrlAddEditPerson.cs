using DVLDBusinessLogicLayer;
using System;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace DVLD.People_Controls
{
	public partial class ctrlAddEditPerson : UserControl
	{
		private clsPerson _Person;
		public int _PersonID { get; private set; }

		public string _NationalNo { get; private set; }

		public event Action<enMode> OnSaveClick;

		protected virtual void SaveClick(enMode mode)
		{
			Action<enMode> handler = OnSaveClick;
			if (handler != null)
			{
				handler(mode);
			}
		}

		public enum enMode
		{ AddNew = 0, Update = 1 }

		public enMode Mode { get; private set; } = enMode.AddNew;

		public ctrlAddEditPerson()
		{
			InitializeComponent();
		}

		public void LoadData()
		{
			_FillcmbCountries();
			if (Mode == enMode.AddNew)
			{
				_Person = new clsPerson();
				labelTitle.Text = "Add New Person";
				rdbMale.Checked = true;
				return;
			}
		}

		public void LoadData(int PersonID)
		{
			Mode = enMode.Update;
			_FillcmbCountries();
			_Person = clsPerson.LoadPersonInfoByID(PersonID);

			if (_Person == null)
			{
				MessageBox.Show("This form will be closed because No Contact with ID = " + _PersonID);
				//frmAddEdit.Close();

				return;
			}
			labelTitle.Text = "Update Person";
			_PersonID = _Person.PersonID;
			_NationalNo = _Person.NationalNo;
			labelPersonID.Text = _Person.PersonID.ToString();
			txtFirst.Text = _Person.FirstName;
			txtSecond.Text = _Person.SecondName;
			txtThird.Text = _Person.ThirdName;
			txtLast.Text = _Person.LastName;
			txtNationalNo.Text = _Person.NationalNo;
			dtpDateOfBirth.Text = _Person.DateOfBirth.ToString();
			if (_Person.Gendor == 0)
				rdbMale.Checked = true;
			else
				rdbFemale.Checked = true;
			txtPhone.Text = _Person.Phone;
			txtEmail.Text = _Person.Email;
			txtAddress.Text = _Person.Address;
			if (_Person.ImagePath != "")
			{
				pbPersonImage.Load(_Person.ImagePath);
				linkRemove.Visible = true;
			}
			cmbCountry.SelectedIndex = cmbCountry.FindString(clsCountries.Find(_Person.NationalityCountryID).CountryName);
		}

		private void rdbMale_CheckedChanged(object sender, EventArgs e)
		{
			if (rdbMale.Checked)
				pbPersonImage.Image = Properties.Resources.person_boy;
		}

		private void rbFemale_CheckedChanged(object sender, EventArgs e)
		{
			if (rdbFemale.Checked)
				pbPersonImage.Image = Properties.Resources.person_girl;
		}

		private void _FillcmbCountries()
		{
			DataTable dt = clsCountries.GetAllCountries();
			foreach (DataRow row in dt.Rows)
			{
				cmbCountry.Items.Add(row["CountryName"]);
			}
		}

		private void ctrlAddUpdatePerson_Load(object sender, EventArgs e)
		{
			dtpDateOfBirth.MaxDate = DateTime.Today.AddYears(-18);
		}

		private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
			openFileDialog1.FilterIndex = 1;
			openFileDialog1.RestoreDirectory = true;

			if (openFileDialog1.ShowDialog() == DialogResult.OK)
			{
				string selectedFilePath = openFileDialog1.FileName;

				string destinationFolder = @"G:\saeed\programing\DVLD-People-Images";

				if (!Directory.Exists(destinationFolder))
				{
					Directory.CreateDirectory(destinationFolder);
				}

				string imageFileName = Path.GetFileName(selectedFilePath);

				string destinationPath = Path.Combine(destinationFolder, imageFileName);

				try
				{
					File.Copy(selectedFilePath, destinationPath, true);

					pbPersonImage.Load(destinationPath);

					linkRemove.Visible = true;
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error While Copy" + ex.Message);
				}
			}
		}

		private void linkRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			string imagesFolder = @"G:\saeed\programing\DVLD-People-Images";

			// إذا تم تحميل صورة من ملف
			if (!string.IsNullOrEmpty(pbPersonImage.ImageLocation))
			{
				try
				{
					string imagePath = pbPersonImage.ImageLocation;

					// التأكد أن الصورة ضمن مجلد الصور
					if (imagePath.StartsWith(imagesFolder, StringComparison.OrdinalIgnoreCase))
					{
						// التأكد أن الملف موجود
						if (File.Exists(imagePath))
						{
							pbPersonImage.Image = null; // فك ارتباط الصورة قبل الحذف
							File.Delete(imagePath);
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("حدث خطأ أثناء حذف الصورة:\n" + ex.Message);
				}

				pbPersonImage.ImageLocation = null;
			}

			linkRemove.Visible = false;

			// تعيين الصورة الافتراضية حسب الجنس
			if (rdbMale.Checked)
				pbPersonImage.Image = Properties.Resources.person_boy;
			else
				pbPersonImage.Image = Properties.Resources.person_girl;
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			Form parentForm = this.FindForm();
			if (parentForm != null)
			{
				parentForm.Close();
			}
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			_Person.FirstName = txtFirst.Text;
			_Person.SecondName = txtSecond.Text;
			_Person.ThirdName = txtThird.Text;
			_Person.LastName = txtLast.Text;
			_Person.NationalNo = txtNationalNo.Text;
			_Person.DateOfBirth = dtpDateOfBirth.Value;
			_Person.Gendor = rdbMale.Checked ? (short)0 : (short)1;
			_Person.Phone = txtPhone.Text;
			_Person.Address = txtAddress.Text;
			_Person.Email = txtEmail.Text;
			_Person.NationalityCountryID = cmbCountry.FindString(cmbCountry.Text) + 1;
			_Person.ImagePath = pbPersonImage.ImageLocation;

			if (MessageBox.Show("Are you sure?", "Conferm Add", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				if (_CheckAllValid())
				{
					if (_Person.Save())
					{
						_PersonID = _Person.PersonID;
						_NationalNo = _Person.NationalNo;
						MessageBox.Show("Person added successfuly", "Successful", MessageBoxButtons.OK);
					}
					else
						MessageBox.Show("Person added faild", "Faild", MessageBoxButtons.OK);
					Mode = enMode.Update;
					labelPersonID.Text = _Person.PersonID.ToString();
					labelTitle.Text = "Update Person";
					if (OnSaveClick != null)
					{
						OnSaveClick(Mode);
					}
				}
				else
					MessageBox.Show("Not All Info Valed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void txtFirst_Validating(object sender, CancelEventArgs e)
		{
			if (!clsUtil.IsValidName(txtFirst.Text.Trim()))
			{
				errorProvider1.SetError(txtFirst, "First Name shold have a value");
			}
			else
			{
				errorProvider1.SetError(txtFirst, "");
			}
		}

		private void txtSecond_Validating(object sender, CancelEventArgs e)
		{
			if (!clsUtil.IsValidName(txtSecond.Text.Trim()))
			{
				errorProvider1.SetError(txtSecond, "Second Name shold have a value");
			}
			else
			{
				errorProvider1.SetError(txtSecond, "");
			}
		}

		private void txtLast_Validating(object sender, CancelEventArgs e)
		{
			if (!clsUtil.IsValidName(txtLast.Text.Trim()))
			{
				errorProvider1.SetError(txtLast, "Last Name shold have a value");
			}
			else
			{
				errorProvider1.SetError(txtLast, "");
			}
		}

		private void txtNationalNo_TextChanged(object sender, EventArgs e)
		{
			if (!clsUtil.IsValidNationalNo(txtNationalNo.Text.Trim()))
			{
				errorProvider1.SetError(txtNationalNo, "National No should have a valid value");
				return;
			}

			if (Mode == enMode.AddNew && clsPerson.IsPersonExist(txtNationalNo.Text.Trim()))
				errorProvider1.SetError(txtNationalNo, "National No already exists");
			else
				errorProvider1.SetError(txtNationalNo, "");
		}

		private void txtPhone_Validating(object sender, CancelEventArgs e)
		{
			if (!clsUtil.IsValidPhone(txtPhone.Text.Trim()))
				errorProvider1.SetError(txtPhone, "Phone not valid");
			else
				errorProvider1.SetError(txtPhone, "");
		}

		private void txtEmail_TextChanged(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(txtEmail.Text.Trim()))
				errorProvider1.SetError(txtEmail, "");
			else if (!clsUtil.IsValidEmail(txtEmail.Text.Trim()))
				errorProvider1.SetError(txtEmail, "Email not valid ex:example@gamil.com");
			else
				errorProvider1.SetError(txtEmail, "");
		}

		private bool _CheckAllValid()
		{
			bool isEmailValid = string.IsNullOrEmpty(txtEmail.Text.Trim())
				|| clsUtil.IsValidEmail(txtEmail.Text.Trim());

			bool isNationalNoValid = clsUtil.IsValidNationalNo(txtNationalNo.Text.Trim());
			bool isNationalNoNotExist = Mode == enMode.Update || !clsPerson.IsPersonExist(txtNationalNo.Text.Trim());

			return clsUtil.IsValidName(txtFirst.Text.Trim())
				&& clsUtil.IsValidName(txtSecond.Text.Trim())
				&& clsUtil.IsValidName(txtLast.Text.Trim())
				&& isNationalNoValid
				&& isNationalNoNotExist
				&& clsUtil.IsValidPhone(txtPhone.Text.Trim())
				&& isEmailValid;
		}
	}
}