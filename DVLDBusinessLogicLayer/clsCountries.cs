using DVLDDataAccessLayer;
using System.Data;

namespace DVLDBusinessLogicLayer
{
	public class clsCountries
	{
		public int CountryID { get; set; }
		public string CountryName { get; set; }

		private clsCountries(int countryID, string countryName)
		{
			this.CountryID = countryID;
			this.CountryName = countryName;
		}

		public static clsCountries Find(int CountryID)
		{
			string CountryName = "";
			if (clsCountryData.GetCountryInfoByID(CountryID, ref CountryName))
				return new clsCountries(CountryID, CountryName);
			else
				return null;
		}

		public static DataTable GetAllCountries()
		{
			return clsCountryData.GetAllCountries();
		}
	}
}