using DVLDDataAccessLayer;
using System.Data;

namespace DVLDBusinessLogicLayer
{
	public class clsApplicationType
	{
		public int ApplicationTypeID { get; set; }
		public string ApplicationTypeTitle { get; set; }
		public decimal ApplicationFees { get; set; }

		private clsApplicationType(int applicationTypeID, string applicationTypeTitle, decimal applicationFees)
		{
			this.ApplicationTypeID = applicationTypeID;
			this.ApplicationTypeTitle = applicationTypeTitle;
			this.ApplicationFees = applicationFees;
		}

		public static clsApplicationType LoadApplicationTypeInfo(int ApplicationTypeID)
		{
			string ApplicationTypeTitle = "";
			decimal ApplicationFees = 0;
			if (clsApplicationTypesData.GetApplicationTypeByID(ApplicationTypeID, ref ApplicationTypeTitle, ref ApplicationFees))
				return new clsApplicationType(ApplicationTypeID, ApplicationTypeTitle, ApplicationFees);
			else
				return null;
		}

		public bool UpdateApplicationType()
		{
			return clsApplicationTypesData.UpdateApplicationType(this.ApplicationTypeID, this.ApplicationTypeTitle, this.ApplicationFees);
		}

		public static DataTable GetApplicationTypeInfo()
		{
			return clsApplicationTypesData.GetApplicationTypes();
		}
	}
}