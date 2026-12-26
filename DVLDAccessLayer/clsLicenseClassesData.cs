using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLDDataAccessLayer
{
	public class clsLicenseClassesData
	{
		public static DataTable GetAllLicenseClasses()
		{
			DataTable dt = new DataTable();
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"SELECT * FROM LicenseClasses";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					try
					{
						connection.Open();
						using (SqlDataReader reader = command.ExecuteReader())
						{
							if (reader.HasRows)
							{
								dt.Load(reader);
							}
						}
					}
					catch (Exception ex)
					{
						throw;
					}
				}
			}
			return dt;
		}

		public static bool GetLicenseClassInfoByID(int LicenseClassID, ref string ClassName,
	ref string ClassDescription, ref byte MinimumAllowedAge, ref byte DefaultValidityLength,
	ref decimal ClassFees)
		{
			bool isFound = false;
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = "SELECT * FROM LicenseClasses WHERE LicenseClassID = @LicenseClassID";
				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
					try
					{
						connection.Open();
						using (SqlDataReader reader = command.ExecuteReader())
						{
							if (reader.Read())
							{
								isFound = true;
								ClassName = (string)reader["ClassName"];
								ClassDescription = (string)reader["ClassDescription"];
								MinimumAllowedAge = (byte)reader["MinimumAllowedAge"];
								DefaultValidityLength = (byte)reader["DefaultValidityLength"];
								ClassFees = (decimal)reader["ClassFees"];
							}
						}
					}
					catch (Exception ex)
					{
						isFound = false;
						throw;
					}
				}
			}
			return isFound;
		}

		public static bool GetLicenseClassInfoByClassName(string ClassName, ref int LicenseClassID,
			ref string ClassDescription, ref byte MinimumAllowedAge, ref byte DefaultValidityLength,
			ref decimal ClassFees)
		{
			bool isFound = false;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = "SELECT * FROM LicenseClasses WHERE ClassName = @ClassName";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@ClassName", ClassName);

					try
					{
						connection.Open();
						using (SqlDataReader reader = command.ExecuteReader())
						{
							if (reader.Read())
							{
								isFound = true;
								LicenseClassID = (int)reader["LicenseClassID"];
								ClassDescription = (string)reader["ClassDescription"];
								MinimumAllowedAge = (byte)reader["MinimumAllowedAge"];
								DefaultValidityLength = (byte)reader["DefaultValidityLength"];
								ClassFees = (decimal)reader["ClassFees"];
							}
						}
					}
					catch (Exception ex)
					{
						isFound = false;
						throw;
					}
				}
			}
			return isFound;
		}
	}
}