using DVLDDataAccessLayer;
using System.Data;

namespace DVLDBusinessLogicLayer
{
	public class clsLicenseClasses
	{
		public int LicenseClassID { get; set; }
		public string ClassName { get; set; }
		public string ClassDescription { get; set; }
		public byte MinimumAllowedAge { get; set; }
		public byte DefaultValidityLength { get; set; }
		public decimal ClassFees { get; set; }

		private clsLicenseClasses(int licenseClassID, string className, string classDescription,
								  byte minimumAllowedAge, byte defaultValidityLength, decimal classFees)
		{
			this.LicenseClassID = licenseClassID;
			this.ClassName = className;
			this.ClassDescription = classDescription;
			this.MinimumAllowedAge = minimumAllowedAge;
			this.DefaultValidityLength = defaultValidityLength;
			this.ClassFees = classFees;
		}

		public static clsLicenseClasses Find(int LicenseClassID)
		{
			string ClassName = "", ClassDescription = "";
			byte MinimumAllowedAge = 0, DefaultValidityLength = 0;
			decimal ClassFees = 0;

			if (clsLicenseClassesData.GetLicenseClassInfoByID(LicenseClassID, ref ClassName,
				ref ClassDescription, ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees))
			{
				return new clsLicenseClasses(LicenseClassID, ClassName, ClassDescription,
											MinimumAllowedAge, DefaultValidityLength, ClassFees);
			}
			else
			{
				return null;
			}
		}

		public static clsLicenseClasses Find(string ClassName)
		{
			int LicenseClassID = -1;
			string ClassDescription = "";
			byte MinimumAllowedAge = 0, DefaultValidityLength = 0;
			decimal ClassFees = 0;

			if (clsLicenseClassesData.GetLicenseClassInfoByClassName(ClassName, ref LicenseClassID,
				ref ClassDescription, ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees))

				return new clsLicenseClasses(LicenseClassID, ClassName, ClassDescription,
											MinimumAllowedAge, DefaultValidityLength, ClassFees);
			else
				return null;
		}

		public static DataTable GetAllLicenseClasses()
		{
			return clsLicenseClassesData.GetAllLicenseClasses();
		}

		public bool Update()
		{
			return false;
		}
	}
}