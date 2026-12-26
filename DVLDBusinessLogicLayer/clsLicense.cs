using DVLDDataAccessLayer;
using System;
using System.Data;

namespace DVLDBusinessLogicLayer
{
	public enum enIssueReason
	{
		FirstTime = 1,
		Renewal = 2,
		ReplacementForDamaged = 3,
		ReplacementForLost = 4
	};

	public class clsLicense
	{
		private enum enMode
		{ AddNew = 0, Update = 1 }

		private enMode Mode = enMode.AddNew;

		

		public int LicenseID { get; set; }
		public int ApplicationID { get; set; }
		public int DriverID { get; set; }
		public int LicenseClass { get; set; }
		public DateTime IssueDate { get; set; }
		public DateTime ExpirationDate { get; set; }
		public string Notes { get; set; }
		public decimal PaidFees { get; set; }
		public bool IsActive { get; set; }
		public short IssueReason { get; set; }
		public int CreatedByUserID { get; set; }
		public string LastError { get; private set; }

		public clsDrivers DriverInfo;

		public clsLicenseClasses LicenseClassInfo;

		public bool IsExpired
		{
			get { return this.ExpirationDate < DateTime.Now; }
		}
		public clsLicense()
		{
			this.LicenseID = -1;
			this.ApplicationID = -1;
			this.DriverID = -1;
			this.LicenseClass = -1;
			this.IssueDate = DateTime.Now;
			this.ExpirationDate = DateTime.Now;
			this.Notes = "";
			this.PaidFees = 0;
			this.IsActive = true;
			this.IssueReason = -1;
			this.CreatedByUserID = -1;
			Mode = enMode.AddNew;
		}

		private clsLicense(int licenseID, int applicationID, int driverID, int licenseClass, DateTime issueDate, DateTime expirationDate, string notes, decimal paidFees, bool isActive, short issueReason, int createdByUserID)
		{
			this.LicenseID = licenseID;
			this.ApplicationID = applicationID;
			this.DriverID = driverID;
			this.LicenseClass = licenseClass;
			this.IssueDate = issueDate;
			this.ExpirationDate = expirationDate;
			this.Notes = notes;
			this.PaidFees = paidFees;
			this.IsActive = isActive;
			this.IssueReason = issueReason;
			this.CreatedByUserID = createdByUserID;
			Mode = enMode.Update;
		}

		public static clsLicense Find(int LicenseID)
		{
			int ApplicationID = -1, DriverID = -1, LicenseClass = -1, CreatedByUserID = -1;
			short IssueReason = -1;
			DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
			decimal PaidFees = 0;
			bool IsActive = false;
			string Notes = "";

			bool isFound = clsLicensesData.GetLicenseInfoByID(LicenseID, ref ApplicationID, ref DriverID, ref LicenseClass,
				ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason, ref CreatedByUserID);

			if (isFound)
			{
				clsLicense license = new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate,
					Notes, PaidFees, IsActive, IssueReason, CreatedByUserID);

				license.LicenseClassInfo = clsLicenseClasses.Find(license.LicenseClass);
				license.DriverInfo = clsDrivers.Find(license.DriverID);

				return license;
			}
			else
			{
				return null;
			}
		}

		private bool _AddNewLicense()
		{
			this.LicenseID = clsLicensesData.AddNewLicense(this.ApplicationID, this.DriverID, this.LicenseClass, this.IssueDate,
				this.ExpirationDate, this.Notes, this.PaidFees, this.IssueReason, this.CreatedByUserID);

			return (this.LicenseID != -1);
		}

		private bool _UpdateLicense()
		{
			return clsLicensesData.UpdateLicense(this.LicenseID, this.ApplicationID, this.DriverID, this.IssueDate,
				this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, this.IssueReason);
		}

		public static bool DoesDriverHaveActiveLicenseOfSameClass(int DriverID, int LicenseClassID)
		{
			return clsLicensesData.DoesDriverHaveActiveLicenseOfSameClass(DriverID, LicenseClassID);
		}

		public static bool DoesDriverHaveActiveLicenseOfSameClass(string NationalNo, string LicenseClassName)
		{
			return clsLicensesData.DoesDriverHaveActiveLicenseOfSameClass(NationalNo, LicenseClassName);
		}

		public bool Save()
		{
			switch (Mode)
			{
				case enMode.AddNew:

					this.LicenseClassInfo = clsLicenseClasses.Find(this.LicenseClass);

					if (this.LicenseClassInfo == null)
					{
						this.LastError = $"Error: License Class with ID [{this.LicenseClass}] was not found.";
						return false;
					}

					int ValidityLength = this.LicenseClassInfo.DefaultValidityLength;
					this.ExpirationDate = this.IssueDate.AddYears(ValidityLength);
					if (_AddNewLicense())
					{
						Mode = enMode.Update;
						return true;
					}
					else
					{
						this.LastError = "Error: Data was not saved due to an unspecified database issue.";
						return false;
					}

				case enMode.Update:
					return _UpdateLicense();

				default:
					return false;
			}
		}

		public static clsLicense IssueLicense(int LocalDrivingLicenseApplicationID, string ClassName, out string ErrorMessage)
		{
			ErrorMessage = "";

			clsLocalDrivingLicense localApplication = clsLocalDrivingLicense.GetLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID);

			if (localApplication == null)
			{
				ErrorMessage = "Error: Local Driving License Application with ID [" + LocalDrivingLicenseApplicationID + "] was not found.";
				return null;
			}

			int ApplicationID = localApplication.ApplicationID;

			clsApplication application = clsApplication.Find(ApplicationID);
			if (application == null)
			{
				ErrorMessage = "Application not found with ID " + ApplicationID;
				return null;
			}

			clsDrivers driver;
			int PersonID = application.ApplicantPersonID;

			if (!clsDrivers.IsDriverExistByPersonID(PersonID))
			{
				driver = new clsDrivers();
				driver.PersonID = PersonID;
				driver.CreatedByUserID = clsCurrentUser.CurrentUser.UserID;
				driver.CreatedDate = DateTime.Now;
				if (!driver.Save())
				{
					ErrorMessage = driver.LastError;
					return null;
				}
			}
			else
			{
				driver = clsDrivers.FindByPersonID(PersonID);
			}

			if (driver == null)
			{
				ErrorMessage = "Failed to find or create a driver for this person.";
				return null;
			}

			clsLicense NewLicense = new clsLicense();

			clsLicenseClasses licenseClass = clsLicenseClasses.Find(ClassName);

			if (DoesDriverHaveActiveLicenseOfSameClass(driver.DriverID, licenseClass.LicenseClassID))
			{
				ErrorMessage = $"Error: Driver with ID [{driver.DriverID}] already has an active license for class [{licenseClass.ClassName}].";
				return null;
			}

			if (licenseClass == null)
			{
				ErrorMessage = "License class '" + ClassName + "' not found!";
				return null;
			}

			NewLicense.ApplicationID = ApplicationID;
			NewLicense.DriverID = driver.DriverID;
			NewLicense.LicenseClass = licenseClass.LicenseClassID;
			NewLicense.IssueDate = DateTime.Now;
			NewLicense.Notes = "";
			NewLicense.PaidFees = licenseClass.ClassFees;
			NewLicense.IsActive = true;
			NewLicense.IssueReason = (int)enIssueReason.FirstTime;
			NewLicense.CreatedByUserID = clsCurrentUser.CurrentUser.UserID;

			if (NewLicense.Save())
			{
				application.SetCompleted();
				return NewLicense;
			}
			else
			{
				ErrorMessage = NewLicense.LastError;
				return null;
			}
		}

		public static clsLicense RenewLicense(int LicenseID,string Notes, out string ErrorMessage)
		{
			ErrorMessage = "";

			clsLicense CurrentLicense = clsLicense.Find(LicenseID);

			if (CurrentLicense == null)
			{
				ErrorMessage = $"Error :License with ID:{LicenseID} was not found.";
				return null;
			}

			if (!CurrentLicense.IsActive)
			{
				ErrorMessage = "Error: Cannot renew an inactive license.";
				return null;
			}

			clsApplication NewApp = new clsApplication();
			NewApp.ApplicationTypeID = 2;
			NewApp.ApplicantPersonID = CurrentLicense.DriverInfo.PersonID;
			NewApp.ApplicationStatus = enApplicationStatus.Completed;
			NewApp.LastStatusDate = DateTime.Now;

			if (!NewApp.Save())
			{
				ErrorMessage = "Error: Failed to create the renewal application.";
				return null;
			}

			clsLicense NewLicense = new clsLicense();

			NewLicense.ApplicationID = NewApp.ApplicationID;
			NewLicense.DriverID = CurrentLicense.DriverInfo.DriverID;
			NewLicense.LicenseClass = CurrentLicense.LicenseClassInfo.LicenseClassID;
			NewLicense.IssueDate = DateTime.Now;
			NewLicense.Notes = Notes;
			NewLicense.PaidFees = CurrentLicense.LicenseClassInfo.ClassFees;
			NewLicense.IsActive = true;
			NewLicense.IssueReason = (int)enIssueReason.Renewal;
			NewLicense.CreatedByUserID = clsCurrentUser.CurrentUser.UserID;

			if (!NewLicense.Save())
			{
				ErrorMessage = "Error :License was not saved.";
				clsApplication.DeleteApplication(NewApp.ApplicationID);
				return null;
			}

			clsLicense.DeactivateLicense(LicenseID);

			return NewLicense;
		}

		public static clsLicense ReplaceForLostOrDamegd(int LicenseID,enIssueReason issueReason ,out string ErrorMessage)
		{
			ErrorMessage = "";

			clsLicense CurrentLicense = clsLicense.Find(LicenseID);

			if (CurrentLicense == null)
			{
				ErrorMessage = $"Error :License with ID:{LicenseID} was not found.";
				return null;
			}

			if (!CurrentLicense.IsActive)
			{
				ErrorMessage = "Error: Cannot Replace an inactive license.";
				return null;
			}

			clsApplication NewApp = new clsApplication();
			NewApp.ApplicationTypeID = issueReason == enIssueReason.ReplacementForDamaged ? 4 : 3;
			NewApp.ApplicantPersonID = CurrentLicense.DriverInfo.PersonID;
			NewApp.ApplicationStatus = enApplicationStatus.Completed;
			NewApp.LastStatusDate = DateTime.Now;

			if (!NewApp.Save())
			{
				ErrorMessage = "Error: Failed to create the application.";
				return null;
			}

			clsLicense NewLicense = new clsLicense();

			NewLicense.ApplicationID = NewApp.ApplicationID;
			NewLicense.DriverID = CurrentLicense.DriverInfo.DriverID;
			NewLicense.LicenseClass = CurrentLicense.LicenseClassInfo.LicenseClassID;
			NewLicense.IssueDate = DateTime.Now;
			NewLicense.Notes = "";
			NewLicense.PaidFees = CurrentLicense.LicenseClassInfo.ClassFees;
			NewLicense.IsActive = true;
			NewLicense.IssueReason = Convert.ToInt16(issueReason);
			NewLicense.CreatedByUserID = clsCurrentUser.CurrentUser.UserID;

			if (!NewLicense.Save())
			{
				ErrorMessage = "Error :License was not saved.";
				clsApplication.DeleteApplication(NewApp.ApplicationID);
				return null;
			}

			clsLicense.DeactivateLicense(LicenseID);

			return NewLicense;
		}

		public static clsDetainedLicense Detain(int LicenseID, decimal FineFees, out string ErrorMessage)
		{
			ErrorMessage = "";

			clsLicense LicenseToDetain = clsLicense.Find(LicenseID);

			if (LicenseToDetain == null)
			{
				ErrorMessage = "Error: License not found.";
				return null;
			}

			if (!LicenseToDetain.IsActive)
			{
				ErrorMessage = "Error: Selected license is already inactive.";
				return null;
			}

			if (clsDetainedLicense.IsLicenseDetained(LicenseID))
			{
				ErrorMessage = "Error: This license is already detained.";
				return null;
			}

			clsDetainedLicense NewDetainedLicense = new clsDetainedLicense
			{
				LicenseID = LicenseID,
				FineFees = FineFees
			};

			if (!NewDetainedLicense.Save())
			{
				ErrorMessage = "Error: Failed to detain the license. " + NewDetainedLicense.LastError;
				return null;
			}

			if (!clsLicense.DeactivateLicense(LicenseID))
			{
				ErrorMessage = "Error: Failed to deactivate the license after detaining it.";
				return null;
			}

			return NewDetainedLicense;
		}

		public static bool ActivateLicense(int LicenseID)
		{
			return clsLicensesData.ActivateLicense(LicenseID);
		}

		public static bool DeactivateLicense(int LicenseID)
		{
			return clsLicensesData.DeactivateLicense(LicenseID);
		}

		public static DataTable GetAllLicenses()
		{
			return clsLicensesData.GetAllLicenses();
		}

		public static DataTable GetDriverLicenses(int DriverID)
		{
			return clsLicensesData.GetDriverLicenses(DriverID);
		}

		public static bool IsLicenseExist(int LicenseID)
		{
			return clsLicensesData.IsLicenseExist(LicenseID);
		}

		public static bool IsLicenseActive(int LicenseID)
		{
			return clsLicensesData.IsLicenseActive(LicenseID);
		}

		public static DataTable GetDriverLicensesInfo(int DriverID)
		{
			return clsLicensesData.GetDriverLicensesInfo(DriverID);
		}
	}
}