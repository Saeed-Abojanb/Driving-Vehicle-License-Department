using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLDDataAccessLayer
{
	public class clsApplicationTypesData
	{
		public static bool GetApplicationTypeByID(int ID, ref string ApplicationTitle, ref decimal Fees)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From ApplicationTypes Where ApplicationTypeID=@ApplicationTypeID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@ApplicationTypeID", ID);

			try
			{
				connection.Open();
				SqlDataReader reader = command.ExecuteReader();
				if (reader.Read())
				{
					isFound = true;
					ApplicationTitle = (string)reader["ApplicationTypeTitle"];
					Fees = (decimal)reader["ApplicationFees"];
				}
				reader.Close();
			}
			catch (Exception)
			{
				isFound = false;
			}
			finally
			{
				connection.Close();
			}

			return isFound;
		}

		public static bool UpdateApplicationType(int ID, string ApplicationTitle, decimal Fees)
		{
			int rowsAffected = 0;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Update ApplicationTypes set ApplicationTypeTitle=@ApplicationTypeTitle,
                         ApplicationFees=@ApplicationFees Where ApplicationTypeID=@ApplicationTypeID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@ApplicationTypeID", ID);
			command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTitle);
			command.Parameters.AddWithValue("@ApplicationFees", Fees);

			try
			{
				connection.Open();
				rowsAffected = command.ExecuteNonQuery();
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				connection.Close();
			}

			return (rowsAffected > 0);
		}

		public static DataTable GetApplicationTypes()
		{
			DataTable dt = new DataTable();

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"SELECT  ApplicationTypeID AS ID, ApplicationTypeTitle, ApplicationFees
                                FROM ApplicationTypes";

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