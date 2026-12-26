using System.Security.Cryptography;
using System.Text;

namespace DVLDBusinessLogicLayer
{
	public static class clsUtil
	{
		public static bool IsNullOrEmpty(string value)
		{
			return string.IsNullOrWhiteSpace(value);
		}

		public static bool IsValidEmail(string email)
		{
			try
			{
				var mail = new System.Net.Mail.MailAddress(email);
				return true;
			}
			catch
			{
				return false;
			}
		}

		public static bool IsValidPhone(string phone)
		{
			return System.Text.RegularExpressions.Regex.IsMatch(phone, @"^09\d{8}$");
		}

		public static bool IsValidNationalNo(string nationalNo)
		{
			return !string.IsNullOrWhiteSpace(nationalNo) && nationalNo.Length >= 3;
		}

		public static bool IsValidName(string name)
		{
			return !string.IsNullOrWhiteSpace(name) && name.Length >= 2;
		}

		public static string Hash(string Input)
		{
			using (SHA256 sHA256 = SHA256.Create())
			{
				byte[] hashBytes = sHA256.ComputeHash(Encoding.UTF8.GetBytes(Input));

                StringBuilder sb = new StringBuilder(hashBytes.Length * 2);

                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }

				return sb.ToString();
            }
		}
	}
}