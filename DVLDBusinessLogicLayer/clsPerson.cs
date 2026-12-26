using DVLDDataAccessLayer;
using System;
using System.Data;

namespace DVLDBusinessLogicLayer
{
	public class clsPerson
	{
		public enum enMode
		{ AddNew = 0, Update = 1 };

		public enMode Mode = enMode.AddNew;

		public int PersonID { get; set; }
		public string NationalNo { get; set; }
		public string FirstName { get; set; }
		public string SecondName { get; set; }
		public string ThirdName { get; set; }
		public string LastName { get; set; }

		public string FullName()
		{
			return $"{FirstName} {SecondName} {ThirdName} {LastName}".Trim();
		}

		public DateTime DateOfBirth { get; set; }
		public short Gendor { get; set; }
		public string Address { get; set; }
		public string Phone { get; set; }
		public string Email { get; set; }
		public int NationalityCountryID { get; set; }
		public string ImagePath { get; set; }

		public clsPerson()
		{
			PersonID = -1;
			FirstName = "";
			SecondName = "";
			ThirdName = "";
			LastName = "";
			DateOfBirth = DateTime.MinValue;
			Gendor = 0;
			Address = "";
			Phone = "";
			Email = "";
			NationalityCountryID = -1;
			ImagePath = "";
			Mode = enMode.AddNew;
		}

		private clsPerson(int personID, string nationalno, string firstName, string secondName, string thirdName, string lastName, DateTime dateOfBirth, short gendor, string address, string phone, string email, int nationalityCountryID, string imagePath)
		{
			this.PersonID = personID;
			this.NationalNo = nationalno;
			this.FirstName = firstName;
			this.SecondName = secondName;
			this.ThirdName = thirdName;
			this.LastName = lastName;
			this.DateOfBirth = dateOfBirth;
			this.Gendor = gendor;
			this.Address = address;
			this.Phone = phone;
			this.Email = email;
			this.NationalityCountryID = nationalityCountryID;
			this.ImagePath = imagePath;
			Mode = enMode.Update;
		}

		public static clsPerson LoadPersonInfoByID(int PersonID)
		{
			int NationalityCountryID = -1;
			short Gendor = -1;
			DateTime DateOfBirth = DateTime.MinValue;
			string FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = "", Phone = "", Email = "", ImagePath = "", NationalNo = "";

			if (clsPeopleData.GetPersonInfoByPersonID(PersonID, ref NationalNo, ref FirstName, ref SecondName, ref ThirdName,
				ref LastName, ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
				return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor,
					Address, Phone, Email, NationalityCountryID, ImagePath);
			else
				return null;
		}

		public static clsPerson LoadPersonInfoByNationalNo(string NationalNo)
		{
			int NationalityCountryID = -1, PersonID = -1;
			short Gendor = -1;
			DateTime DateOfBirth = DateTime.MinValue;
			string FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = "", Phone = "", Email = "", ImagePath = "";

			if (clsPeopleData.GetPersonInfoByNationalNo(NationalNo, ref PersonID, ref FirstName, ref SecondName, ref ThirdName,
				ref LastName, ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
				return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor,
					Address, Phone, Email, NationalityCountryID, ImagePath);
			else
				return null;
		}

		private bool _AddNewPerson()
		{
			this.PersonID = clsPeopleData.AddNewPerson(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName,
				this.LastName, this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email,
				this.NationalityCountryID, this.ImagePath);

			return (this.PersonID != -1);
		}

		private bool _UpdatePerson()
		{
			return clsPeopleData.UpdatePerson(this.PersonID, this.NationalNo, this.FirstName, this.SecondName, this.ThirdName,
				this.LastName, this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email,
				this.NationalityCountryID, this.ImagePath);
		}

		public bool Save()
		{
			switch (Mode)
			{
				case enMode.AddNew:
					if (_AddNewPerson())
					{
						Mode = enMode.Update;
						return true;
					}
					else
					{
						return false;
					}
				case enMode.Update:
					return _UpdatePerson();
			}

			return false;
		}

		public static bool DeletePerson(int PersonID)
		{
			return clsPeopleData.DeletePerson(PersonID);
		}

		public static bool IsPersonExist(int PersonID)
		{
			return clsPeopleData.IsPersonExist(PersonID);
		}

		public static bool IsPersonExist(string NationalNo)
		{
			return clsPeopleData.IsPersonExist(NationalNo);
		}

		public static DataTable GetAllPeople()
		{
			return clsPeopleData.GetAllPeople();
		}

		public static DataTable GetFilterPeople(string SelectedCoulmn, string StartWith)
		{
			return clsPeopleData.GetFilterPeople(SelectedCoulmn, StartWith);
		}
	}
}