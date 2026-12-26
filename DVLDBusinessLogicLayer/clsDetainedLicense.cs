using DVLDDataAccessLayer;
using System;
using System.Data;


namespace DVLDBusinessLogicLayer
{
	public class clsDetainedLicense
	{
		private enum enMode
		{ AddNew = 0, Update };

		private enMode Mode = enMode.AddNew;

		public int DetainID { get; set; }
		public int LicenseID { get; set; }
		public DateTime DetainDate { get; set; }
		public decimal FineFees { get; set; }
		public int CreatedByUserID { get; set; }
		public bool IsReleased { get; set; }
		public DateTime ReleaseDate { get; set; }
		public int ReleasedByUserID { get; set; }
		public int ReleaseApplicationID { get; set; }
		public string LastError { get; private set; }

		public clsDetainedLicense()
		{
			this.DetainID = -1;
			this.LicenseID = -1;
			this.DetainDate = DateTime.MinValue;
			this.FineFees = 0;
			this.CreatedByUserID = -1;
			this.IsReleased = false;
			this.ReleaseDate = DateTime.MinValue;
			this.ReleasedByUserID = -1;
			this.ReleaseApplicationID = -1;
			Mode = enMode.AddNew;
		}

		private clsDetainedLicense(int detainID, int licenseID, DateTime detainDate, decimal fineFees, int createdByUserID, bool isReleased, DateTime releaseDate, int releasedByUserID, int releaseApplicationID)
		{
			this.DetainID = detainID;
			this.LicenseID = licenseID;
			this.DetainDate = detainDate;
			this.FineFees = fineFees;
			this.CreatedByUserID = createdByUserID;
			this.IsReleased = isReleased;
			this.ReleaseDate = releaseDate;
			this.ReleasedByUserID = releasedByUserID;
			this.ReleaseApplicationID = releaseApplicationID;
			Mode = enMode.Update;
		}

		public static clsDetainedLicense Find(int DetainID)
		{
			int LicenseID = -1, CreatedByUserID = -1, ReleasedByUserID = -1, ReleaseApplicationID = -1;
			DateTime DetainDate = DateTime.MinValue, ReleaseDate = DateTime.MinValue;
			decimal FineFees = 0;
			bool IsReleased = false;

			if (clsDetainedLicensesData.GetDetainedLicenseByID(DetainID, ref LicenseID, ref DetainDate, ref FineFees,
				ref CreatedByUserID, ref IsReleased, ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
				return new clsDetainedLicense(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased,
					ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
			else
				return null;
		}

		public static clsDetainedLicense FindByLicenseID(int LicenseID)
		{
			int DetainID = -1, CreatedByUserID = -1, ReleasedByUserID = -1, ReleaseApplicationID = -1;
			DateTime DetainDate = DateTime.MinValue, ReleaseDate = DateTime.MinValue;
			decimal FineFees = 0;
			bool IsReleased = false;

			if (clsDetainedLicensesData.GetDetainedLicenseByLicenseID(LicenseID, ref DetainID, ref DetainDate, ref FineFees,
				ref CreatedByUserID, ref IsReleased, ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
				return new clsDetainedLicense(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased,
					ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
			else
				return null;
		}

		private bool _AddNewDetainedLicense()
		{
			this.DetainID = clsDetainedLicensesData.AddNewDetainedLicense(this.LicenseID, this.DetainDate,
				this.FineFees, this.CreatedByUserID);

			return (this.DetainID != -1);
		}

		private bool _UpdateDetainedLicense()
		{
			return clsDetainedLicensesData.ReleaseDetainedLicense(this.DetainID, this.ReleaseDate,
				this.ReleasedByUserID, this.ReleaseApplicationID);
		}

		public bool Save()
		{
			switch (Mode)
			{
				case enMode.AddNew:
					this.DetainDate = DateTime.Now;
					this.CreatedByUserID = clsCurrentUser.CurrentUser.UserID;
					if (clsDetainedLicensesData.IsLicenseDetained(this.LicenseID))
					{
						this.LastError = "This license is already detained.";
						return false;
					}

					if (_AddNewDetainedLicense())
					{
						this.Mode = enMode.Update;
						return true;
					}
					else
					{
						this.LastError = "Failed to detain the license.";
						return false;
					}

				case enMode.Update:
					{
						this.ReleaseDate = DateTime.Now;
						this.ReleasedByUserID = clsCurrentUser.CurrentUser.UserID;
						return _UpdateDetainedLicense();
					}
			}

			return false;
		}

		public static clsDetainedLicense ReleaseDetainedLicense(int LicenseID,out string ErrorMessage)
		{
			ErrorMessage = string.Empty;

			clsLicense _CurrentLicense = clsLicense.Find(LicenseID);

			if (_CurrentLicense == null)
			{
				ErrorMessage = $"Error :There is no license with ID {LicenseID}";
				return null;
			}

			if (!clsDetainedLicense.IsLicenseDetained(LicenseID))
			{
				ErrorMessage = "Error :This license was not detained";
				return null;
			}

			clsApplication NewApp = new clsApplication();

			NewApp.ApplicationTypeID = 5;
			NewApp.ApplicantPersonID = _CurrentLicense.DriverInfo.PersonID;
			NewApp.ApplicationStatus = enApplicationStatus.Completed;
			NewApp.LastStatusDate = DateTime.Now;


			if (!NewApp.Save())
			{
				ErrorMessage = "Error: Failed to create the application.";
				return null;
			}

			clsDetainedLicense releaseDetained = clsDetainedLicense.FindByLicenseID(LicenseID);

			releaseDetained.ReleaseApplicationID = NewApp.ApplicationID;

			if (!releaseDetained.Save())
			{
				clsApplication.DeleteApplication(NewApp.ApplicationID);
				return null;
			}

			if (!clsLicense.ActivateLicense(LicenseID))
			{
				ErrorMessage = "Warning: The license was released but could not be reactivated.";
			}

			return releaseDetained;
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

			// 4. Only if the detention was successfully recorded, deactivate the license.
			if (!clsLicense.DeactivateLicense(LicenseID))
			{
				ErrorMessage = "Error: Failed to deactivate the license after detaining it.";
				return null;
			}

			return NewDetainedLicense;
		}

		public static bool IsLicenseDetained(int LicenseID)
		{
			return clsDetainedLicensesData.IsLicenseDetained(LicenseID);
		}

		public static DataTable GetAllDetainedLicenses()
		{
			return clsDetainedLicensesData.GetAllDetainedLicenses();
		}

		public static DataTable GetFilterDetainedLicense(string ColumnName,string Startwith)
		{
			return clsDetainedLicensesData.GetFilterDetainedLicense(ColumnName, Startwith);
		}

		public static DataTable GetDetainedLicenseData()
		{
			return clsDetainedLicensesData.GetDetainedLicenseData();
		}
	}
}