using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLDDataAccessLayer
{
	public class clsLicensesData
	{
		public static bool GetLicenseInfoByID(int LicenseID, ref int ApplicationID, ref int DriverID, ref int LicenseClass,
			ref DateTime IssueDate, ref DateTime ExpirationDate, ref string Notes, ref decimal PaidFees,
			ref bool IsActive, ref short IssueReason, ref int CreatedByUserID)
		{
			bool isFound = false;

			SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString);

			string query = @"Select * From Licenses Where LicenseID = @LicenseID";

			SqlCommand command = new SqlCommand(query, connection);

			command.Parameters.AddWithValue("@LicenseID", LicenseID);

			try
			{
				connection.Open();

				SqlDataReader reader = command.ExecuteReader();

				if (reader.Read())
				{
					isFound = true;
					ApplicationID = (int)reader["ApplicationID"];
					DriverID = (int)reader["DriverID"];
					LicenseClass = (int)reader["LicenseClass"];
					IssueDate = (DateTime)reader["IssueDate"];
					ExpirationDate = (DateTime)reader["ExpirationDate"];
					Notes = (reader["Notes"] != DBNull.Value) ? (string)reader["Notes"] : string.Empty;
					PaidFees = (decimal)reader["PaidFees"];
					IsActive = (bool)reader["IsActive"];
					IssueReason = Convert.ToInt16(reader["IssueReason"]);
					CreatedByUserID = (int)reader["CreatedByUserID"];
				}

				reader.Close();
			}
			catch (Exception ex)
			{
				throw;
			}
			finally
			{
				connection.Close();
			}

			return isFound;
		}

		public static bool GetFullLicenseInfoByLocalAppID(
		int LocalDrivingLicenseApplicationID,
		out int PersonID, out string NationalNo, out string FullName,
		out string ImagePath, out DateTime DateOfBirth, out int Gender,
		out int DriverID, out int LicenseID, out DateTime IssueDate,
		out DateTime ExpirationDate, out bool IsActive, out decimal PaidFees,
		out string LicenseClassName, out short IssueReason, out string Notes)
		{
			bool isFound = false;
			PersonID = -1; NationalNo = ""; FullName = ""; ImagePath = "";
			DateOfBirth = DateTime.MinValue; Gender = 0; DriverID = -1; LicenseID = -1;
			IssueDate = DateTime.MinValue; ExpirationDate = DateTime.MinValue;
			IsActive = false; PaidFees = 0; LicenseClassName = ""; IssueReason = 0;
			Notes = "";

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"
               SELECT
    P.PersonID,
    P.NationalNo,
    FullName = CONCAT_WS(' ', P.FirstName, P.SecondName, P.ThirdName, P.LastName),
    P.ImagePath,
    P.DateOfBirth,
    P.Gendor,
    D.DriverID,
    L.LicenseID,
    L.IssueDate,
    L.ExpirationDate,
    L.IsActive,
    L.PaidFees,
    L.IssueReason,
    L.Notes,
    LC.ClassName
FROM
    LocalDrivingLicenseApplications AS LDL_App
INNER JOIN
    Applications AS A ON LDL_App.ApplicationID = A.ApplicationID
INNER JOIN
    People AS P ON A.ApplicantPersonID = P.PersonID
INNER JOIN
    LicenseClasses AS LC ON LDL_App.LicenseClassID = LC.LicenseClassID
LEFT JOIN
    Drivers AS D ON P.PersonID = D.PersonID
LEFT JOIN
    Licenses AS L ON D.DriverID = L.DriverID AND L.LicenseClass = LDL_App.LicenseClassID
WHERE
    LDL_App.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
					try
					{
						connection.Open();
						using (SqlDataReader reader = command.ExecuteReader())
						{
							if (reader.Read())
							{
								isFound = true;

								PersonID = (int)reader["PersonID"];
								NationalNo = (string)reader["NationalNo"];
								FullName = (string)reader["FullName"];
								DateOfBirth = (DateTime)reader["DateOfBirth"];
								Gender = Convert.ToInt16(reader["Gendor"]);
								LicenseClassName = (string)reader["ClassName"];
								ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : "";

								if (reader["LicenseID"] != DBNull.Value)
								{
									LicenseID = (int)reader["LicenseID"];
									DriverID = (int)reader["DriverID"];
									IssueDate = (DateTime)reader["IssueDate"];
									ExpirationDate = (DateTime)reader["ExpirationDate"];
									IsActive = (bool)reader["IsActive"];
									PaidFees = (decimal)reader["PaidFees"];
									IssueReason = Convert.ToInt16(reader["IssueReason"]);
									Notes = (string)reader["Notes"];
								}
							}
						}
					}
					catch (Exception ex)
					{
						isFound = false;
					}
				}
			}
			return isFound;
		}

		public static bool GetFullLicenseInfoByLocalLicenseID(
		int LicenseID,
		out int PersonID, out string NationalNo, out string FullName,
		out string ImagePath, out DateTime DateOfBirth, out int Gender,
		out int DriverID, out int LocalDrivingLicenseApplicationID, out DateTime IssueDate,
		out DateTime ExpirationDate, out bool IsActive, out decimal PaidFees,
		out string LicenseClassName, out short IssueReason, out string Notes)
		{
			bool isFound = false;
			PersonID = -1; NationalNo = ""; FullName = ""; ImagePath = "";
			DateOfBirth = DateTime.MinValue; Gender = 0; DriverID = -1; LocalDrivingLicenseApplicationID = -1;
			IssueDate = DateTime.MinValue; ExpirationDate = DateTime.MinValue;
			IsActive = false; PaidFees = 0; LicenseClassName = ""; IssueReason = 0;
			Notes = "";

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"
               SELECT
    P.PersonID,
    P.NationalNo,
    FullName = CONCAT_WS(' ', P.FirstName, P.SecondName, P.ThirdName, P.LastName),
    P.ImagePath,
    P.DateOfBirth,
    P.Gendor,
    D.DriverID,
    L.LicenseID,
    L.IssueDate,
    L.ExpirationDate,
    L.IsActive,
    L.PaidFees,
    L.IssueReason,
    L.Notes,
    LC.ClassName
FROM
    LocalDrivingLicenseApplications AS LDL_App
INNER JOIN
    Applications AS A ON LDL_App.ApplicationID = A.ApplicationID
INNER JOIN
    People AS P ON A.ApplicantPersonID = P.PersonID
INNER JOIN
    LicenseClasses AS LC ON LDL_App.LicenseClassID = LC.LicenseClassID
LEFT JOIN
    Drivers AS D ON P.PersonID = D.PersonID
LEFT JOIN
    Licenses AS L ON D.DriverID = L.DriverID AND L.LicenseClass = LDL_App.LicenseClassID
WHERE
    L.LicenseID = @LicenseID;";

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

								PersonID = (int)reader["PersonID"];
								NationalNo = (string)reader["NationalNo"];
								FullName = (string)reader["FullName"];
								DateOfBirth = (DateTime)reader["DateOfBirth"];
								Gender = Convert.ToInt16(reader["Gendor"]);
								LicenseClassName = (string)reader["ClassName"];
								ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : "";

								if (reader["LicenseID"] != DBNull.Value)
								{
									LicenseID = (int)reader["LicenseID"];
									DriverID = (int)reader["DriverID"];
									IssueDate = (DateTime)reader["IssueDate"];
									ExpirationDate = (DateTime)reader["ExpirationDate"];
									IsActive = (bool)reader["IsActive"];
									PaidFees = (decimal)reader["PaidFees"];
									IssueReason = Convert.ToInt16(reader["IssueReason"]);
									Notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : string.Empty;
								}
							}
						}
					}
					catch (Exception ex)
					{
						isFound = false;
					}
				}
			}
			return isFound;
		}

		public static DataTable GetDriverLicenses(int DriverID)
		{
			DataTable dt = new DataTable();
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"SELECT LicenseID, ApplicationID, LicenseClass,
                                IssueDate, ExpirationDate, IsActive
                         FROM Licenses
                         WHERE DriverID = @DriverID
                         ORDER BY IsActive DESC, ExpirationDate DESC;";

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
					catch (Exception ex)
					{
						throw;
					}
				}
			}
			return dt;
		}

		public static int AddNewLicense(int ApplicationID, int DriverID, int LicenseClass,
			 DateTime IssueDate, DateTime ExpirationDate, string Notes, decimal PaidFees,
			  int IssueReason, int CreatedByUserID)
		{
			int LicenseID = -1;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"INSERT INTO Licenses
                   (ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID)
                   VALUES
                   (@ApplicationID, @DriverID, @LicenseClass, @IssueDate, @ExpirationDate, @Notes, @PaidFees,1, @IssueReason, @CreatedByUserID);
                   SELECT SCOPE_IDENTITY();";
				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
					command.Parameters.AddWithValue("@DriverID", DriverID);
					command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
					command.Parameters.AddWithValue("@IssueDate", IssueDate);
					command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);

					if (string.IsNullOrEmpty(Notes))

						command.Parameters.AddWithValue("@Notes", DBNull.Value);
					else
						command.Parameters.AddWithValue("@Notes", Notes);

					command.Parameters.AddWithValue("@PaidFees", PaidFees);
					command.Parameters.AddWithValue("@IssueReason", IssueReason);
					command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

					try
					{
						connection.Open();

						object result = command.ExecuteScalar();

						if (result != null && int.TryParse(result.ToString(), out int insertedID))
							LicenseID = insertedID;
					}
					catch (Exception)
					{
						throw;
					}
				}
			}

			return LicenseID;
		}

		public static bool UpdateLicense(int LicenseID, int ApplicationID, int DriverID,
			 DateTime IssueDate, DateTime ExpirationDate, string Notes, decimal PaidFees,
			 bool IsActive, int IssueReason)
		{
			int rowsAffected = 0;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"UPDATE Licenses
                           SET ApplicationID = @ApplicationID,
                               DriverID = @DriverID,
                               IssueDate = @IssueDate,
                               ExpirationDate = @ExpirationDate,
                               Notes = @Notes,
                               PaidFees = @PaidFees,
                               IsActive = @IsActive,
                               IssueReason = @IssueReason
                           WHERE LicenseID = @LicenseID";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@LicenseID", LicenseID);
					command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
					command.Parameters.AddWithValue("@DriverID", DriverID);
					command.Parameters.AddWithValue("@IssueDate", IssueDate);
					command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
					if (string.IsNullOrEmpty(Notes))
						command.Parameters.AddWithValue("@Notes", DBNull.Value);
					else
						command.Parameters.AddWithValue("@Notes", Notes);
					command.Parameters.AddWithValue("@PaidFees", PaidFees);
					command.Parameters.AddWithValue("@IsActive", IsActive);
					command.Parameters.AddWithValue("@IssueReason", IssueReason);

					try
					{
						connection.Open();

						rowsAffected = command.ExecuteNonQuery();
					}
					catch (Exception)
					{
						throw;
					}
				}
			}
			return (rowsAffected > 0);
		}

		public static bool DeactivateLicense(int LicenseID)
		{
			int rowsAffected = 0;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"UPDATE Licenses
                           SET IsActive = 0
                           WHERE LicenseID = @LicenseID";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@LicenseID", LicenseID);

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

		public static bool ActivateLicense(int LicenseID)
		{
			int rowsAffected = 0;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"UPDATE Licenses
                           SET IsActive = 1
                           WHERE LicenseID = @LicenseID";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@LicenseID", LicenseID);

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

		public static DataTable GetAllLicenses()
		{
			DataTable dt = new DataTable();

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"Select * From Licenses";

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

		public static bool IsLicenseExist(int LicenseID)
		{
			bool isFound = false;
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"SELECT 1 FROM Licenses WHERE LicenseID = @LicenseID";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@LicenseID", LicenseID);
					try
					{
						connection.Open();
						object result = command.ExecuteScalar();
						if (result != null)
						{
							isFound = true;
						}
					}
					catch (Exception ex) { throw; }
				}
			}
			return isFound;
		}

		public static bool IsLicenseActive(int LicenseID)
		{
			bool isActive = false;
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"SELECT 1 FROM Licenses WHERE LicenseID = @LicenseID AND IsActive = 1";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@LicenseID", LicenseID);
					try
					{
						connection.Open();
						object result = command.ExecuteScalar();
						if (result != null)
						{
							isActive = true;
						}
					}
					catch (Exception ex) { throw; }
				}
			}
			return isActive;
		}

		public static bool DoesDriverHaveActiveLicenseOfSameClass(int DriverID, int LicenseClassID)
		{
			bool hasActiveLicense = false;
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"SELECT Found=1
                         FROM Licenses
                         WHERE DriverID = @DriverID
                           AND LicenseClassID = @LicenseClassID
                           AND IsActive = 1";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@DriverID", DriverID);
					command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

					try
					{
						connection.Open();
						object result = command.ExecuteScalar();
						if (result != null)
						{
							hasActiveLicense = true;
						}
					}
					catch (Exception ex)
					{
						hasActiveLicense = false;
					}
				}
			}
			return hasActiveLicense;
		}

		public static bool DoesDriverHaveActiveLicenseOfSameClass(string nationalNo, string licenseClassName)
		{
			bool hasActiveLicense = false;

			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"
                SELECT TOP 1 1 -- نريد فقط أن نعرف هل السجل موجود أم لا، لا نحتاج لبيانات
                FROM People
                INNER JOIN Drivers ON People.PersonID = Drivers.PersonID
                INNER JOIN Licenses ON Drivers.DriverID = Licenses.DriverID
                INNER JOIN LicenseClasses ON Licenses.LicenseClassID = LicenseClasses.LicenseClassID
                WHERE People.NationalNo = @NationalNo
                  AND LicenseClasses.ClassName = @LicenseClassName
                  AND Licenses.IsActive = 1
                  AND Licenses.ExpirationDate > GETDATE();";

				using (SqlCommand command = new SqlCommand(query, connection))
				{
					command.Parameters.AddWithValue("@NationalNo", nationalNo);
					command.Parameters.AddWithValue("@LicenseClassName", licenseClassName);

					try
					{
						connection.Open();

						object result = command.ExecuteScalar();

						if (result != null && result != DBNull.Value)
						{
							hasActiveLicense = true;
						}
					}
					catch (Exception ex)
					{
						hasActiveLicense = false;
					}
				}
			}

			return hasActiveLicense;
		}

		public static DataTable GetDriverLicensesInfo(int DriverID)
		{
			DataTable dt = new DataTable();
			using (SqlConnection connection = new SqlConnection(clsDVLDDataAccessConnectionString.ConnectionString))
			{
				string query = @"SELECT
                            L.LicenseID,
                            LC.ClassName,
                            L.IssueDate,
                            L.ExpirationDate,
                            L.IsActive
                        FROM
                            Licenses AS L
                        INNER JOIN
                            LicenseClasses AS LC ON L.LicenseClass = LC.LicenseClassID
                        WHERE
                            L.DriverID = @DriverID 
								Order By LicenseID Desc;";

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
	}
}