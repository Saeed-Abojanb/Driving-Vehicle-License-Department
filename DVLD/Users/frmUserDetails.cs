using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Users
{
    public partial class frmUserDetails : Form
    {
        public frmUserDetails()
        {
            InitializeComponent();
        }

        public frmUserDetails(int UserID,int PersonID)
        {
            InitializeComponent();
            ctrlPersonDetails1.LoadPersonDetails(PersonID);
            ctrlUserInfo1.LoadUserInfo(UserID);
        }
    }
}
