using DVLD_Business_Tier;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Licenses.LocalLicense.Controls
{
    public partial class ctrlDriverLicenseinfoWithFilter : UserControl
    {
        public event Action <int> OnLicenseSelected;
        protected virtual void LicenseSelected(int LicenseID)
        {
            Action<int> handler = OnLicenseSelected;
            if (handler != null) 
            {
                handler(LicenseID);
            }
        }
        private int _LicenseID = -1;
        public int LicenseID 
        {
            get
            {
                return ctrlDriverLicenseinfo1.LicenseID;
            }
        }
        public clsLicense SelectedLicenseInfo
        {
            get
            {
                return ctrlDriverLicenseinfo1.SelectedLicenseInfo;
            }
        }

        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get
            {
                return _FilterEnabled;
            }
            set
            {
                _FilterEnabled = value;
                gbFilter.Enabled = _FilterEnabled;
            }
        }
        public ctrlDriverLicenseinfoWithFilter()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                btnFind.Image = IconHelper.Load("Search_Person_30.svg", 25);
            }
        }

        public void LoadLicenseInfo(int LicenseID)
        {
            txtLicenseID.Text = LicenseID.ToString();
            ctrlDriverLicenseinfo1.LoadInfo(LicenseID);
            _LicenseID = ctrlDriverLicenseinfo1.LicenseID;
            if (OnLicenseSelected != null && FilterEnabled) 
            {
                OnLicenseSelected(_LicenseID);
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) 
            {
                MessageBox.Show("Some fields are not valid!, " +
                                "put the mouse over the red icon(s) to see the error",                                 
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLicenseID.Focus();
                return;
            }
            _LicenseID = int.Parse(txtLicenseID.Text);
            LoadLicenseInfo(_LicenseID);
        }

        private void txtLicenseID_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

            //Enter keyboard
            if (e.KeyChar == (char)13) 
            {
                btnFind.PerformClick();
            }
        }

        private void txtLicenseID_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtLicenseID.Text.Trim())) 
            {
                e.Cancel = true;
                errorProvider1.SetError(txtLicenseID, "This Field is required");
            }
            else
            {
                errorProvider1.SetError(txtLicenseID, null);
            }
        }

        public void txtLicenseIDFocus()
        {
            txtLicenseID.Focus();
        }
    }
}
