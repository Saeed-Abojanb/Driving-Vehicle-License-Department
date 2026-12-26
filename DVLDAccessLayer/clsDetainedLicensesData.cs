using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DVLDDataAccessLayer
{
	public class clsDetainedLicensesData
	{
		public static bool GetDetainedLicenseByID(int DetainID, ref int LicenseID, ref DateTime DetainDate,
			ref decimal FineFees, ref int CreatedByUserID, ref bool IsReleased, ref DateTime ReleaseDate,
			ref int ReleasedByUserID, ref int ReleaseApplicationID)
		{
			bool isFound = false;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"Select * From DetainedLicenses Where DetainID = @DetainID";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@DetainID", DetainID);

					try
					{
						connection.Open();

						using (SqlDataReader reader = command.ExecuteReader())
						{
							if (reader.Read())
							{
								isFound = true;

								LicenseID = (int)reader["LicenseID"];
								DetainDate = (DateTime)reader["DetainDate"];
								FineFees = (decimal)reader["FineFees"];
								CreatedByUserID = (int)reader["CreatedByUserID"];
								IsReleased = (bool)reader["IsReleased"];
								ReleaseDate = reader["ReleaseDate"] != DBNull.Value ? (DateTime)reader["ReleaseDate"] : DateTime.MinValue;
								ReleasedByUserID = reader["ReleasedByUserID"] != DBNull.Value ? (int)reader["ReleasedByUserID"] : -1;
								ReleaseApplicationID = reader["ReleaseApplicationID"] != DBNull.Value ? (int)reader["ReleaseApplicationID"] : -1;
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

		public static bool GetDetainedLicenseByLicenseID(int LicenseID, ref int DetainID, ref DateTime DetainDate,
			ref decimal FineFees, ref int CreatedByUserID, ref bool IsReleased, ref DateTime ReleaseDate,
			ref int ReleasedByUserID, ref int ReleaseApplicationID)
		{
			bool isFound = false;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"Select * From DetainedLicenses Where LicenseID = @LicenseID AND IsReleased = 0";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@LicenseID", LicenseID);

					try
					{
						connection.Open();

						using (SqlDataReader reader = command.ExecuteReader())
						{
							if (reader.Read())
							{
								isFound = true;

								DetainID = (int)reader["DetainID"];
								DetainDate = (DateTime)reader["DetainDate"];
								FineFees = (decimal)reader["FineFees"];
								CreatedByUserID = (int)reader["CreatedByUserID"];
								IsReleased = (bool)reader["IsReleased"];
								ReleaseDate = reader["ReleaseDate"] != DBNull.Value ? (DateTime)reader["ReleaseDate"] : DateTime.MinValue;
								ReleasedByUserID = reader["ReleasedByUserID"] != DBNull.Value ? (int)reader["ReleasedByUserID"] : -1;
								ReleaseApplicationID = reader["ReleaseApplicationID"] != DBNull.Value ? (int)reader["ReleaseApplicationID"] : -1;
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

		public static int AddNewDetainedLicense(int LicenseID, DateTime DetainDate, decimal FineFees, int CreatedByUserID)
		{
			int DetainID = -1;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"INSERT INTO DetainedLicenses (LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased)
                         VALUES (@LicenseID, @DetainDate, @FineFees, @CreatedByUserID, 0);
                         SELECT SCOPE_IDENTITY();";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@LicenseID", LicenseID);
					command.Parameters.AddWithValue("@DetainDate", DetainDate);
					command.Parameters.AddWithValue("@FineFees", FineFees);
					command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

					try
					{
						connection.Open();

						object result = command.ExecuteScalar();

						if (result != null && int.TryParse(result.ToString(), out int insertedID))
							DetainID = insertedID;
					}
					catch (Exception)
					{
						throw;
					}
				}
			}
			return DetainID;
		}

		public static bool ReleaseDetainedLicense(int DetainID, DateTime ReleaseDate,
										  int ReleasedByUserID, int ReleaseApplicationID)
		{
			int rowsAffected = 0;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"UPDATE DetainedLicenses
                         SET ReleaseDate = @ReleaseDate,
                             IsReleased = 1,
                             ReleasedByUserID = @ReleasedByUserID,
                             ReleaseApplicationID = @ReleaseApplicationID
                         WHERE DetainID = @DetainID;";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@DetainID", DetainID);
					command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
					command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
					command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);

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

		public static bool IsLicenseDetained(int LicenseID)
		{
			bool isDetained = false;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"SELECT 1 FROM DetainedLicenses
                         WHERE LicenseID = @LicenseID AND IsReleased = 0";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@LicenseID", LicenseID);

					try
					{
						connection.Open();
						object result = command.ExecuteScalar();
						if (result != null)
						{
							isDetained = true;
						}
					}
					catch (Exception)
					{
						isDetained = false;
						throw;
					}
				}
			}
			return isDetained;
		}

		public static DataTable GetAllDetainedLicenses()
		{
			DataTable dt = new DataTable();

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"Select * From DetainedLicenses";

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

		public static DataTable GetFilterDetainedLicense(string ColumnName, string Startwith)
		{
			var validColumns = new List<string>
	{
		"DetainID", "LicenseID", "IsReleased", "FullName", "NationalNo"
	};

			if (!validColumns.Contains(ColumnName, StringComparer.OrdinalIgnoreCase))
			{
				throw new ArgumentException("Invalid column name for filtering.");
			}

			DataTable dt = new DataTable();
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"
            SELECT
                DL.DetainID, DL.LicenseID, DL.DetainDate, DL.FineFees,
                DL.IsReleased, DL.ReleaseDate, P.NationalNo,
                FullName = CONCAT_WS(' ', P.FirstName, P.SecondName, P.ThirdName, P.LastName),
                A.ApplicationID AS ReleaseApplicationID
            FROM
                DetainedLicenses AS DL
            INNER JOIN Licenses AS L ON DL.LicenseID = L.LicenseID
            INNER JOIN Drivers AS D ON L.DriverID = D.DriverID
            INNER JOIN People AS P ON D.PersonID = P.PersonID
            LEFT JOIN Applications AS A ON DL.ReleaseApplicationID = A.ApplicationID";

				if (ColumnName == "FullName")
				{
					query += @" GROUP BY
                        DL.DetainID, DL.LicenseID, DL.DetainDate, DL.FineFees,
                        DL.IsReleased, DL.ReleaseDate, P.NationalNo,
                        P.FirstName, P.SecondName, P.ThirdName, P.LastName, A.ApplicationID
                      HAVING CONCAT_WS(' ', P.FirstName, P.SecondName, P.ThirdName, P.LastName) LIKE @Startwith + '%'";
				}
				else if (ColumnName == "IsReleased")
				{
					query += " WHERE DL.IsReleased = @Startwith";
				}
				else if (ColumnName == "NationalNo")
				{
					query += $" WHERE P.{ColumnName} LIKE @Startwith + '%'";
				}
				else
				{
					query += $" WHERE DL.{ColumnName} LIKE @Startwith + '%'";
				}

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@Startwith", Startwith);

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

		public static DataTable GetDetainedLicenseData()
		{
			DataTable dt = new DataTable();

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"SELECT
    DL.DetainID,
    DL.LicenseID,
    DL.DetainDate,
    DL.FineFees,
    DL.IsReleased,
    DL.ReleaseDate,
    P.NationalNo,
    CONCAT_WS(' ', P.FirstName, P.SecondName, P.ThirdName, P.LastName) AS FullName,
    A.ApplicationID AS ReleaseApplicationID
FROM
    DetainedLicenses AS DL
INNER JOIN
    Licenses AS L ON DL.LicenseID = L.LicenseID
INNER JOIN
    Drivers AS D ON L.DriverID = D.DriverID
INNER JOIN
    People AS P ON D.PersonID = P.PersonID
LEFT JOIN
    Applications AS A ON DL.ReleaseApplicationID = A.ApplicationID";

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
	}
}