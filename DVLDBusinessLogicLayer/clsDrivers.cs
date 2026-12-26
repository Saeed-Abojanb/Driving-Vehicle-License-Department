using DVLDDataAccessLayer;
using System;
using System.Data;

namespace DVLDBusinessLogicLayer
{
	public class clsDrivers
	{
		private enum enMode
		{ AddNew = 0, Update = 1 }

		private enMode Mode = enMode.AddNew;

		public int DriverID { get; set; }
		public int PersonID { get; set; }
		public int CreatedByUserID { get; set; }
		public DateTime CreatedDate { get; set; }
		public string LastError { get; set; }

		public clsDrivers()
		{
			this.DriverID = -1;
			this.PersonID = -1;
			this.CreatedByUserID = -1;
			this.CreatedDate = DateTime.Now;
			Mode = enMode.AddNew;
		}

		private clsDrivers(int driverID, int personID, int createdByUserID, DateTime createdDate)
		{
			this.DriverID = driverID;
			this.PersonID = personID;
			this.CreatedByUserID = createdByUserID;
			this.CreatedDate = createdDate;
			Mode = enMode.Update;
		}

		public static clsDrivers Find(int DriverID)
		{
			int PersonID = -1, CreatedByUserID = -1;
			DateTime CreatedDate = DateTime.Now;

			if (clsDriversData.GetDriverInfoByID(DriverID, ref PersonID, ref CreatedByUserID, ref CreatedDate))
				return new clsDrivers(DriverID, PersonID, CreatedByUserID, CreatedDate);
			else
				return null;
		}

		public static clsDrivers FindByPersonID(int PersonID)
		{
			int DriverID = -1, CreatedByUserID = -1;
			DateTime CreatedDate = DateTime.Now;

			if (clsDriversData.GetDriverInfoByPersonID(PersonID, ref DriverID, ref CreatedByUserID, ref CreatedDate))
				return new clsDrivers(DriverID, PersonID, CreatedByUserID, CreatedDate);
			else
				return null;
		}

		private bool _AddNewDriver()
		{
			this.DriverID = clsDriversData.AddNewDriver(this.PersonID, this.CreatedByUserID, this.CreatedDate);

			return (this.DriverID != -1);
		}

		private bool _UpdateDriver()
		{
			return clsDriversData.UpdateDriver(this.DriverID, this.PersonID, this.CreatedByUserID, this.CreatedDate);
		}

		public bool Save()
		{
			switch (Mode)
			{
				case enMode.AddNew:
					if (_AddNewDriver())
					{
						Mode = enMode.Update;
						return true;
					}
					else
						return false;

				case enMode.Update:
					return _UpdateDriver();
			}

			return false;
		}

		public static bool DeleteDriver(int DriverID)
		{
			return clsDriversData.DeleteDriver(DriverID);
		}

		public static DataTable GetAllDrivers()
		{
			return clsDriversData.GetAllDrivers();
		}

		public static DataTable GetAllDriversData()
		{
			return clsDriversData.GetAllDriversData();
		}

		public static DataTable GetFilterDriversDate(string ColumnName, string StartWith)
		{
			return clsDriversData.GetFilterDriversData(ColumnName, StartWith);
		}

		public static bool IsDriverExist(int DriverID)
		{
			return clsDriversData.IsDriverExist(DriverID);
		}

		public static bool IsDriverExistByPersonID(int PersonID)
		{
			return clsDriversData.IsDriverExistByPersonID(PersonID);
		}
	}
}