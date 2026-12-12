using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Licenses
{
    public partial class frmShowLicensesHistory : Form
    {
        private int _PersonID = -1;
        public frmShowLicensesHistory()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                frmPic.Image = IconHelper.Load("Show_Person_License_History.svg", 160);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 30);
            }
        }
        public frmShowLicensesHistory(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                frmPic.Image = IconHelper.Load("Show_Person_License_History.svg", 160);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 30);
            }
        }

        private void frmShowLicensesHistory_Load(object sender, EventArgs e)
        {
            if (_PersonID != -1) 
            {
                ctrlPersonCardWithFilter1.LoadPersonInfo(_PersonID);
                ctrlPersonCardWithFilter1.FilterEnabled = false;
                ctrlDriverLicenses1.LoadInfoByPersonID(_PersonID);
            }
            else
            {
                ctrlPersonCardWithFilter1.FilterEnabled = true;
                ctrlPersonCardWithFilter1.FilterFocus();
            }
        }

        private void ctrlPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            _PersonID = obj;
            if (_PersonID == -1) 
            {
                ctrlDriverLicenses1.Clear();
            }
            else
            {
                ctrlDriverLicenses1.LoadInfoByPersonID(_PersonID);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
