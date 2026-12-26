using System.Windows.Forms;

namespace DVLD.People
{
	public partial class frmPersonDetails : Form
	{
		public frmPersonDetails()
		{
			InitializeComponent();
		}

		public frmPersonDetails(int PersonID)
		{
			InitializeComponent();
			ctrlPersonDetails1.LoadPersonDetails(PersonID);
		}
	}
}