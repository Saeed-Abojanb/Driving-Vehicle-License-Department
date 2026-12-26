using DVLDDataAccessLayer;
using System;
using System.Data;

namespace DVLDBusinessLogicLayer
{
	public class clsInternationalLicense
	{
		public enum enMode
		{ AddNew = 0, Update = 1 };

		public enMode Mode = enMode.AddNew;

		public int InternationalLicenseID { get; set; }
		public int ApplicationID { get; private set; }
		public int DriverID { get; private set; }
		public int IssuedUsingLocalLicenseID { get; set; }
		public DateTime IssueDate { get; private set; }
		public DateTime ExpirationDate { get; private set; }
		public bool IsActive { get; private set; }
		public int CreatedByUserID { get; private set; }
		public string LastError { get; set; }

		public clsInternationalLicense()
		{
			this.InternationalLicenseID = -1;
			this.ApplicationID = -1;
			this.DriverID = -1;
			this.IssuedUsingLocalLicenseID = -1;
			this.IssueDate = DateTime.Now;
			this.ExpirationDate = DateTime.Now;
			this.IsActive = true;
			this.CreatedByUserID = -1;
			this.Mode = enMode.AddNew;
		}

		private clsInternationalLicense(int internationalLicenseID, int applicationID, int driverID,
										int issuedUsingLocalLicenseID, DateTime issueDate, DateTime expirationDate,
										bool isActive, int createdByUserID)
		{
			this.InternationalLicenseID = internationalLicenseID;
			this.ApplicationID = applicationID;
			this.DriverID = driverID;
			this.IssuedUsingLocalLicenseID = issuedUsingLocalLicenseID;
			this.IssueDate = issueDate;
			this.ExpirationDate = expirationDate;
			this.IsActive = isActive;
			this.CreatedByUserID = createdByUserID;
			this.Mode = enMode.Update;
		}

		private bool _AddNewInternationalLicense()
		{
			this.InternationalLicenseID = clsInternationalLicensesData.AddNewInternationalLicense(
				this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID,
				this.IssueDate, this.ExpirationDate, this.CreatedByUserID);

			return (this.InternationalLicenseID != -1);
		}

		private bool _UpdateInternationalLicense()
		{
			return clsInternationalLicensesData.DeactivateInternationalLicense(this.InternationalLicenseID);
		}

		public static clsInternationalLicense Find(int InternationalLicenseID)
		{
			int ApplicationID = -1, DriverID = -1, IssuedUsingLocalLicenseID = -1, CreatedByUserID = -1;
			DateTime IssueDate = DateTime.MinValue, ExpirationDate = DateTime.MinValue;
			bool IsActive = false;

			bool isFound = clsInternationalLicensesData.GetInternationalInfoByID(
				InternationalLicenseID, ref ApplicationID, ref DriverID, ref IssuedUsingLocalLicenseID,
				ref IssueDate, ref ExpirationDate, ref IsActive, ref CreatedByUserID);

			if (isFound)
			{
				return new clsInternationalLicense(InternationalLicenseID, ApplicationID, DriverID,
												   IssuedUsingLocalLicenseID, IssueDate, ExpirationDate,
												   IsActive, CreatedByUserID);
			}
			else
			{
				return null;
			}
		}

		private clsApplication _CreateAndSaveApplication()
		{
			clsApplication NewApp = new clsApplication();

			NewApp.ApplicantPersonID = clsDrivers.Find(this.DriverID).PersonID;
			NewApp.ApplicationDate = DateTime.Now;
			NewApp.ApplicationTypeID = 6;
			NewApp.ApplicationStatus = enApplicationStatus.Completed;
			NewApp.LastStatusDate = DateTime.Now;
			if (NewApp.Save())
			{
				return NewApp;
			}
			else
			{
				this.LastError = NewApp.LastError;
				return null;
			}
		}

		public bool Save()
		{
			switch (Mode)
			{
				case enMode.AddNew:

					if (clsInternationalLicensesData.IsInternationalLicenseActive(this.IssuedUsingLocalLicenseID))
					{
						this.LastError = "This Person has already an active international license.";
						return false;
					}

					clsLicense license = clsLicense.Find(this.IssuedUsingLocalLicenseID);

					if (license == null)
					{
						this.LastError = "Could Not Find This License";
						return false;
					}

					this.DriverID = license.DriverID;

					clsApplication NewApp = _CreateAndSaveApplication();
					if (NewApp == null)
					{
						return false;
					}

					this.ApplicationID = NewApp.ApplicationID;
					this.IssueDate = DateTime.Now;
					this.ExpirationDate = this.IssueDate.AddYears(1);
					this.CreatedByUserID = clsCurrentUser.CurrentUser.UserID;

					if (_AddNewInternationalLicense())
					{
						this.Mode = enMode.Update;
						return true;
					}
					else
					{
						this.LastError = "Failed to save the new international license.";
						return false;
					}

				case enMode.Update:
					return _UpdateInternationalLicense();
			}

			return false;
		}

		public static DataTable GetAllInternationalLicenses()
		{
			return clsInternationalLicensesData.GetAllInternationalLicenses();
		}

		public static bool IsInternationalLicenseActive(int LocalLicenseID)
		{
			return clsInternationalLicensesData.IsInternationalLicenseActive(LocalLicenseID);
		}

		public static DataTable GetDriverInternationalLicensesInfo(int DriverID)
		{
			return clsInternationalLicensesData.GetDriverInternationalLicensesInfo(DriverID);
		}

		public static DataTable GetFilterILInfo(string ColumnName, string StartWith)
		{
			return clsInternationalLicensesData.GetFilterILInfo(ColumnName, StartWith);
		}
	}
}