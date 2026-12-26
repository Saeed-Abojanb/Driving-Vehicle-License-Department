using DVLDDataAccessLayer;
using System.Data;

namespace DVLDBusinessLogicLayer
{
	public class clsUser
	{
		private enum enMode
		{ AddNew = 0, Update = 1 }

		private enMode Mode = enMode.AddNew;

		public int UserID { get; set; }
		public int PersonID { get; set; }
		public string UserName { get; set; }
		public string Password { get; set; }
		public bool IsActive { get; set; }

		public clsUser()
		{
			this.UserID = -1;
			this.PersonID = -1;
			this.UserName = "";
			this.Password = "";
			this.IsActive = false;
			Mode = enMode.AddNew;
		}

		private clsUser(int userID, int personID, string userName, string password, bool isActive)
		{
			this.UserID = userID;
			this.PersonID = personID;
			this.UserName = userName;
			this.Password = password;
			this.IsActive = isActive;
			Mode = enMode.Update;
		}

		public static clsUser LoadUserInfo(int UserID)
		{
			int PersonID = -1;
			string UserName = "", Password = "";
			bool IsActive = false;

			if (clsUsersData.GetUserInfoByID(UserID, ref PersonID, ref UserName, ref Password, ref IsActive))
				return new clsUser(UserID, PersonID, UserName, Password, IsActive);
			else
				return null;
		}

		public static clsUser GetUserByUserName(string userName)
		{
			int userID = -1, personID = -1;
			string password = "";
			bool isActive = false;

			if (clsUsersData.GetUserInfoByUserName(userName, ref userID, ref personID, ref password, ref isActive))
				return new clsUser(userID, personID, userName, password, isActive);
			else
				return null;
		}

		public static clsUser CheckLoginUser(string UserName, string Password)
		{
			int UserID = -1, PersonID = -1;
			bool IsActive = false;
			Password = clsUtil.Hash(Password);
			if (clsUsersData.CheckLoginUser(UserName, Password, ref UserID, ref PersonID, ref IsActive))
				return new clsUser(UserID, PersonID, UserName, Password, IsActive);
			else
				return null;
		}

		private bool _AddNewUser()
		{
			this.Password = clsUtil.Hash(this.Password);
			this.UserID = clsUsersData.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive);

			return (this.UserID != -1);
		}

		private bool _UpdateUser()
		{
			clsUser existingUser = GetUserByUserName(this.UserName);
			if (existingUser != null && existingUser.UserID != this.UserID)
				return false;
            return clsUsersData.UpdateUser(this.UserID, this.PersonID, this.UserName, this.Password, this.IsActive);
		}

		public bool Save()
		{
			switch (Mode)
			{
				case enMode.AddNew:
					if (IsUserExist(this.UserName))
					{
						return false;
					}
					if (_AddNewUser())
					{
						Mode = enMode.Update;
						return true;
					}
					else
						return false;

				case enMode.Update:
					return _UpdateUser();
			}
			return false;
		}

		public static bool DeleteUesr(int UserID)
		{
			return clsUsersData.DeleteUser(UserID);
		}

		public static bool IsUserExist(int UserID)
		{
			return clsUsersData.IsUserExist(UserID);
		}

		public static bool IsUserExist(string UserName)
		{
			return clsUsersData.IsUserExist(UserName);
		}

		public static bool IsPasswordCorrect(int UserID, string Password)
		{
            Password = clsUtil.Hash(Password);
            return clsUsersData.IsPasswordCorrect(UserID, Password);
		}

		public static DataTable GetAllUsers()
		{
			return clsUsersData.GetAllUsers();
		}

		public static DataTable GetFilterUsers(string CoulmnName, string StartWith)
		{
			return clsUsersData.GetFilterUsers(CoulmnName, StartWith);
		}

		public static DataTable GetAllUsersToShow()
		{
			return clsUsersData.GetAllUsersToShow();
		}

		public static DataTable GetFilterUsersToShow(string CoulmnName, string StartWith)
		{
			return clsUsersData.GetFilterUsersToShow(CoulmnName, StartWith);
		}

		public static bool UpdatePassword(int UserID, string NewPassword)
		{
			NewPassword = clsUtil.Hash(NewPassword);
			return clsUsersData.UpdatePassword(UserID, NewPassword);
		}

		public static string GetColumnName(string ColmnName)
		{
			switch (ColmnName)
			{
				case "User ID": return "UserID";
				case "PersonID": return "PersonID";
				case "User Name": return "UserName";
				case "Full Name": return "FullName";
				case "Is Active": return "IsActive";
				default: return "UserID";
			}
		}
	}
}