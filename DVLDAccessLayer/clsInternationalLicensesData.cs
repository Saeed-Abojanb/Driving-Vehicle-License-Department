using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DVLDDataAccessLayer
{
	public class clsInternationalLicensesData
	{
		public static bool GetInternationalInfoByID(int InternationalLicenseID, ref int ApplicationID,
			ref int DriverID, ref int IssuedUsingLocalLicenseID, ref DateTime IssueDate, ref DateTime ExpirationDate,
			ref bool IsActive, ref int CreatedByUserID)
		{
			bool isFound = false;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"Select * From InternationalLicenses
							Where InternationalLicenseID = @InternationalLicenseID";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

					try
					{
						connection.Open();

						using (SqlDataReader reader = command.ExecuteReader())
						{
							if (reader.Read())
							{
								isFound = true;

								ApplicationID = (int)reader["ApplicationID"];
								DriverID = (int)reader["DriverID"];
								IssuedUsingLocalLicenseID = (int)reader["IssuedUsingLocalLicenseID"];
								IssueDate = (DateTime)reader["IssueDate"];
								ExpirationDate = (DateTime)reader["ExpirationDate"];
								IsActive = (bool)reader["IsActive"];
								CreatedByUserID = (int)reader["CreatedByUserID"];
							}
						}
					}
					catch (Exception)
					{
						throw;
					}
				}
			}

			return isFound;
		}

		public static int AddNewInternationalLicense(int ApplicationID, int DriverID, int IssuedUsingLocalLicenseID,
											 DateTime IssueDate, DateTime ExpirationDate, int CreatedByUserID)
		{
			int InternationalLicenseID = -1;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"INSERT INTO InternationalLicenses
                            (ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID)
                         VALUES
                            (@ApplicationID, @DriverID, @IssuedUsingLocalLicenseID, @IssueDate, @ExpirationDate, 1, @CreatedByUserID);
                         SELECT SCOPE_IDENTITY();";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
					command.Parameters.AddWithValue("@DriverID", DriverID);
					command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
					command.Parameters.AddWithValue("@IssueDate", IssueDate);
					command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
					command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

					try
					{
						connection.Open();
						object result = command.ExecuteScalar();

						if (result != null && int.TryParse(result.ToString(), out int insertedID))
						{
							InternationalLicenseID = insertedID;
						}
					}
					catch (Exception ex)
					{
						throw;
					}
				}
			}

			return InternationalLicenseID;
		}

		public static bool DeactivateInternationalLicense(int InternationalLicenseID)
		{
			int rowsAffected = 0;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"UPDATE InternationalLicenses
                         SET IsActive = 0
                         WHERE InternationalLicenseID = @InternationalLicenseID;";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

					try
					{
						connection.Open();
						rowsAffected = command.ExecuteNonQuery();
					}
					catch (Exception ex)
					{
						throw;
					}
				}
			}

			return (rowsAffected > 0);
		}

		public static bool IsInternationalLicenseActive(int LocalLicenseID)
		{
			bool isFound = false;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"Select 1 From InternationalLicenses Where
						IssuedUsingLocalLicenseID = @IssuedUsingLocalLicenseID AND IsActive = 1";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", LocalLicenseID);

					try
					{
						connection.Open();

						object result = command.ExecuteScalar();

						if (result != null)
							isFound = true;
					}
					catch (Exception)
					{
						throw;
					}
				}
			}

			return isFound;
		}

		public static DataTable GetAllInternationalLicenses()
		{
			DataTable dt = new DataTable();

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"Select * From InternationalLicenses";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					try
					{
						connection.Open();

						using (SqlDataReader reader = command.ExecuteReader())
						{
							if (reader.HasRows)
								dt.Load(reader);
						}
					}
					catch (Exception)
					{
						throw;
					}
				}
			}

			return dt;
		}

		public static bool GetInternationalLicenseInfoByLocalLicenseID(int LocalLicenseID, ref int InternationalLicenseID,
			ref int ApplicationID, ref int DriverID, ref DateTime IssueDate, ref DateTime ExpirationDate,
			ref bool IsActive, ref string NationalNo, ref string FullName,
			ref DateTime DateOfBirth, ref short Gendor, ref string ImagePath)
		{
			bool isFound = false;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"
            SELECT
                P.NationalNo, FullName = CONCAT_WS(' ', P.FirstName, P.SecondName, P.ThirdName, P.LastName), P.DateOfBirth,
                P.Gendor, P.ImagePath, IL.InternationalLicenseID, IL.ApplicationID,
                IL.DriverID, IL.IssueDate, IL.ExpirationDate, IL.IsActive
            FROM
                InternationalLicenses AS IL
            INNER JOIN
                Drivers AS D ON IL.DriverID = D.DriverID
            INNER JOIN
                People AS P ON D.PersonID = P.PersonID
            WHERE
                IL.IssuedUsingLocalLicenseID = @LocalLicenseID;";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@LocalLicenseID", LocalLicenseID);

					try
					{
						connection.Open();
						using (SqlDataReader reader = command.ExecuteReader())
						{
							if (reader.Read())
							{
								isFound = true;

								InternationalLicenseID = (int)reader["InternationalLicenseID"];
								ApplicationID = (int)reader["ApplicationID"];
								DriverID = (int)reader["DriverID"];
								IssueDate = (DateTime)reader["IssueDate"];
								ExpirationDate = (DateTime)reader["ExpirationDate"];
								IsActive = (bool)reader["IsActive"];
								NationalNo = (string)reader["NationalNo"];
								FullName = (string)reader["FullName"];
								DateOfBirth = (DateTime)reader["DateOfBirth"];
								Gendor = Convert.ToInt16(reader["Gendor"]);
								ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : "";
							}
						}
					}
					catch (Exception ex)
					{
						throw;
					}
				}
			}
			return isFound;
		}

		public static DataTable GetDriverInternationalLicensesInfo(int DriverID)
		{
			DataTable dt = new DataTable();
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"SELECT
                            IL.InternationalLicenseID,
                            IL.ApplicationID,
                            IL.IssuedUsingLocalLicenseID,
                            IL.IssueDate,
                            IL.ExpirationDate,
                            IL.IsActive
                        FROM
                            Drivers AS D
                        INNER JOIN
                            Licenses AS L ON D.DriverID = L.DriverID
                        INNER JOIN
                            InternationalLicenses AS IL ON L.LicenseID = IL.IssuedUsingLocalLicenseID
                        WHERE
                            D.DriverID = @DriverID
							Order By InternationalLicenseID Desc;";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@DriverID", DriverID);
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
					catch (Exception)
					{
						throw;
					}
				}
			}
			return dt;
		}

		public static DataTable GetFilterILInfo(string ColumnName, string StartWith)
		{
			var validColumns = new List<string>
	{
		"InternationalLicenseID",
		"ApplicationID",
		"DriverID",
		"IssuedUsingLocalLicenseID",
		"IssueDate",
		"ExpirationDate",
		"IsActive"
	};

			if (!validColumns.Contains(ColumnName, StringComparer.OrdinalIgnoreCase))
			{
				throw new ArgumentException("Invalid column name for filtering.");
			}

			DataTable dt = new DataTable();
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query;
				if (ColumnName == "IsActive")
					query = $@"Select * From InternationalLicenses Where {ColumnName} = @StartWith";
				else
					query = $@"SELECT * FROM InternationalLicenses
                          WHERE {ColumnName} LIKE @StartWith + '%'";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@StartWith", StartWith);

					try
					{
						connection.Open();
						using (SqlDataReader reader = command.ExecuteReader())
						{
							if (reader.HasRows)
								dt.Load(reader);
						}
					}
					catch (Exception)
					{
						throw;
					}
				}
			}

			return dt;
		}
	}
}