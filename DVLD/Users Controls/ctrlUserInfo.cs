using DVLDBusinessLogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Users_Controls
{
    public partial class ctrlUserInfo : UserControl
    {
        public  int _PersonID { get; private set; }
        public int _UserID { get; private set; }
        public ctrlUserInfo()
        {
            InitializeComponent();
        }

        public void LoadUserInfo(int UserID)
        {
            clsUser user = clsUser.LoadUserInfo(UserID);

            if (user != null)
            {
                labelUserID.Text = user.UserID.ToString();
                labelUserName.Text = user.UserName.ToString();
                labelIsActive.Text = user.IsActive ? "YES" : "NO";
                _PersonID = user.PersonID;
                _UserID = user.UserID;
            }
            else
                MessageBox.Show("User not found", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
