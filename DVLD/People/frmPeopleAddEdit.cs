using System.Windows.Forms;

namespace DVLD.People
{
	public partial class frmPeopleAddEdit : Form
	{
		public delegate void SendDataBackEventHandler(int PersonID);

		public event SendDataBackEventHandler DataBack;

		public frmPeopleAddEdit()
		{
			InitializeComponent();
			ctrlAddEditPerson1.LoadData();
			DataBack?.Invoke(ctrlAddEditPerson1._PersonID);
		}

		public frmPeopleAddEdit(int PersonID)
		{
			InitializeComponent();
			ctrlAddEditPerson1.LoadData(PersonID);
		}
	}
}