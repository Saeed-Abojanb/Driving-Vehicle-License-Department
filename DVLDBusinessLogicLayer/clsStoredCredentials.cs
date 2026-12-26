using Microsoft.Win32;
using System;

namespace DVLDBusinessLogicLayer
{
    public class clsStoredCredentials
    {
        private static readonly string _keyPath = @"Software\DVLD";

        public static bool SaveCredentials(string username, string password)
        {
            try
            {
                // CreateSubKey سيقوم بإنشاء المفتاح إذا لم يكن موجوداً
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(_keyPath))
                {
                    if (key != null)
                    {
                        // حفظ اسم المستخدم وكلمة المرور كنص عادي
                        key.SetValue("Username", username, RegistryValueKind.String);
                        key.SetValue("Password", password, RegistryValueKind.String);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving credentials: " + ex.Message);
            }
            return false;
        }

        public static bool GetCredentials(out string username, out string password)
        {
            username = "";
            password = "";

            try
            {
                // فتح المفتاح للقراءة فقط
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(_keyPath))
                {
                    if (key != null)
                    {
                        // قراءة القيم المخزنة كنص
                        // استخدام as string آمن لأنه سيعيد null إذا لم تكن القيمة موجودة أو من نوع آخر
                        username = key.GetValue("Username") as string;
                        password = key.GetValue("Password") as string;

                        // تحقق من أن القيم ليست فارغة
                        if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
                        {
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading credentials: " + ex.Message);
            }

            return false;
        }

        public static void DeleteCredentials()
        {
            try
            {
                Registry.CurrentUser.DeleteSubKeyTree(_keyPath, false);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting credentials: " + ex.Message);
            }
        }
    }
}