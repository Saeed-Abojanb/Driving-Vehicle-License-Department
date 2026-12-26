using System.Configuration;

namespace DVLDDataAccessLayer
{
	internal class clsDVLDDataAccessConnectionString
	{
        public static string ConnectionString =>
                    ConfigurationManager.ConnectionStrings["DVLD"].ConnectionString;
    }
}