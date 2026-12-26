using DVLDDataAccessLayer;
using System;
using System.Data;

namespace DVLDBusinessLogicLayer
{
	public enum enApplicationStatus
	{ New = 1, Cancelled = 2, Completed = 3 };

	public class clsApplication
	{
		private enum enMode
		{ AddNew = 0, Update = 1 };

		private enMode Mode = enMode.AddNew;

		public int ApplicationID { get; private set; }
		public int ApplicantPersonID { get; set; }
		public DateTime ApplicationDate { get; set; }
		public int ApplicationTypeID { get; set; }
		public enApplicationStatus ApplicationStatus { get; set; }
		public DateTime LastStatusDate { get; set; }
		public decimal PaidFees { get; set; }
		public int CreatedByUser { get; set; }

		public clsPerson ApplicantPersonInfo { get; private set; }
		public clsUser CreatedByUserInfo { get; private set; }
		public clsApplicationType ApplicationTypeInfo { get; private set; }
		public string LastError { get; private set; }

		public clsApplication()
		{
			this.ApplicationID = -1;
			this.ApplicantPersonID = -1;
			this.ApplicationDate = DateTime.Now;
			this.ApplicationTypeID = -1;
			this.ApplicationStatus = enApplicationStatus.New;
			this.LastStatusDate = DateTime.Now;
			this.PaidFees = 0;
			this.CreatedByUser = -1;
			this.Mode = enMode.AddNew;
			this.LastError = "";
		}

		private clsApplication(int applicationID, int applicantPersonID, DateTime applicationDate, int applicationTypeID, enApplicationStatus applicationStatus, DateTime lastStatusDate, decimal paidFees, int createdByUser)
		{
			this.ApplicationID = applicationID;
			this.ApplicantPersonID = applicantPersonID;
			this.ApplicationDate = applicationDate;
			this.ApplicationTypeID = applicationTypeID;
			this.ApplicationStatus = applicationStatus;
			this.LastStatusDate = lastStatusDate;
			this.PaidFees = paidFees;
			this.CreatedByUser = createdByUser;
			this.Mode = enMode.Update;
			this.LastError = "";
		}

		public static clsApplication Find(int ApplicationID)
		{
			int ApplicantPersonID = -1, ApplicationTypeID = -1, CreatedByUser = -1;
			short appStatus = 0;
			DateTime ApplicationDate = DateTime.Now, LastStatusDate = DateTime.Now;
			decimal PaidFees = 0;

			if (clsApplicationData.GetApplicationInfoByID(ApplicationID, ref ApplicantPersonID, ref ApplicationDate, ref ApplicationTypeID, ref appStatus, ref LastStatusDate, ref PaidFees, ref CreatedByUser))
			{
				clsApplication application = new clsApplication(ApplicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, (enApplicationStatus)appStatus, LastStatusDate, PaidFees, CreatedByUser);

				application.ApplicantPersonInfo = clsPerson.LoadPersonInfoByID(application.ApplicantPersonID);
				application.CreatedByUserInfo = clsUser.LoadUserInfo(application.CreatedByUser);
				application.ApplicationTypeInfo = clsApplicationType.LoadApplicationTypeInfo(application.ApplicationTypeID);

				return application;
			}
			else
				return null;
		}

		private bool _AddNewApplication()
		{
			this.ApplicationID = clsApplicationData.AddNewApplication(this.ApplicantPersonID, this.ApplicationDate, this.ApplicationTypeID, (short)this.ApplicationStatus, this.LastStatusDate, this.PaidFees, this.CreatedByUser);
			return (this.ApplicationID != -1);
		}

		private bool _UpdateApplication()
		{
			return clsApplicationData.UpdateApplication(this.ApplicationID, this.ApplicantPersonID, this.ApplicationDate, this.ApplicationTypeID, (short)this.ApplicationStatus, this.LastStatusDate, this.PaidFees, this.CreatedByUser);
		}

		public bool Save()
		{
			switch (Mode)
			{
				case enMode.AddNew:
					this.CreatedByUser = clsCurrentUser.CurrentUser.UserID;
					this.ApplicationDate = DateTime.Now;
					this.PaidFees = clsApplicationType.LoadApplicationTypeInfo(this.ApplicationTypeID).ApplicationFees;
					if (_AddNewApplication())
					{
						Mode = enMode.Update;
						return true;
					}
					else
					{
						this.LastError = "Failed to save the application.";
						return false;
					}

				case enMode.Update:
					{
						this.LastStatusDate = DateTime.Now;
						return _UpdateApplication();
					}
			}
			return false;
		}

		public static bool DeleteApplication(int ApplicationID)
		{
			return clsApplicationData.DeleteApplication(ApplicationID);
		}

		public bool Cancel()
		{
			return clsApplicationData.UpdateStatus(this.ApplicationID, (short)enApplicationStatus.Cancelled);
		}

		public bool SetCompleted()
		{
			return clsApplicationData.UpdateStatus(this.ApplicationID, (short)enApplicationStatus.Completed);
		}

		public static bool DoesPersonHaveOpenApplication(int PersonID, int AppTypeID)
		{
			return clsApplicationData.DoesPersonHaveOpenApplication(PersonID, AppTypeID);
		}

		public static DataTable GetAllApplications()
		{
			return clsApplicationData.GetAllApplications();
		}

		public static bool IsApplicationCompleted(int ApplicationID)
		{
			return clsApplicationData.IsApplicationCompleted(ApplicationID);
		}

		public static bool IsApplicationCompletedByLocalDrivingLicenseID(int LocalDrivingLicenseID)
		{
			clsLocalDrivingLicense localDrivingLicense = clsLocalDrivingLicense.GetLocalDrivingLicenseApplication(LocalDrivingLicenseID);

			if (localDrivingLicense == null)
			{
				return false;
			}

			return clsApplicationData.IsApplicationCompleted(localDrivingLicense.ApplicationID);
		}
	}
}