using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLDDataAccessLayer
{
	public class clsCountryData
	{
		public static bool GetCountryInfoByID(int CountryID, ref string CountryName)
		{
			bool isFound = false;
			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);
			string query = @"Select * From Countries Where CountryID=@CountryID";
			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@CountryID", CountryID);

			try
			{
				connection.Open();
				SqlDataReader reader = command.ExecuteReader();
				if (reader.Read())
				{
					isFound = true;
					CountryName = (string)reader["CountryName"];
				}
				else
					isFound = false;
				reader.Close();
			}
			catch (Exception)
			{
				isFound = false;
				throw;
			}
			finally
			{
				connection.Close();
			}

			return isFound;
		}

		public static DataTable GetAllCountries()
		{
			DataTable dt = new DataTable();
			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From Countries";

			SqlCommand command = new SqlCommand(query, connection);

			try
			{
				connection.Open();
				SqlDataReader reader = command.ExecuteReader();
				if (reader.HasRows)
					dt.Load(reader);

				reader.Close();
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				connection.Close();
			}

			return dt;
		}
	}
}