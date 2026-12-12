using DVLD_SELF_Version.Global;
using DVLD_SELF_Version.Licenses.LocalLicense;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Licenses.DetainLicense
{
    public partial class frmDetainLicense : Form
    {
        private int _SelectedLicenseID = -1;
        private int _DetaindID = -1;
        public frmDetainLicense()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                lblCreatedByUser.Image = IconHelper.Load("Current_User_Info_Alt.svg", 25);
                lblDetainDate.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblDetainID.Image = IconHelper.Load("Detain_License.svg", 25);
                lblFees.Image = IconHelper.Load("Fees.svg", 25);
                lblLicenseID.Image = IconHelper.Load("Local_Driving_License.svg", 25);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 25);
                btnDetain.Image = IconHelper.Load("detained-driver-license.svg", 25);
            }
                
        }

        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            lblDetainDate.Text = clsFormat.DateToShort(DateTime.Now);
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
        }

        private void frmDetainLicense_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseinfoWithFilter1.txtLicenseIDFocus();
        }

        private void ctrlDriverLicenseinfoWithFilter1_OnLicenseSelected(int obj)
        {
            _SelectedLicenseID = obj;
            lblLicenseID.Text = _SelectedLicenseID.ToString();
            llShowLicenseHistory.Enabled = (_SelectedLicenseID != -1);

            if (_SelectedLicenseID == -1) 
            {
                return;
            }

            if (ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.IsDetained) 
            {
                MessageBox.Show("This License is already detained, please pick another one."
                              , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtFineFees.Focus();
            btnDetain.Enabled = true;
        }

        private void txtFineFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFineFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Fees Field Must Valid");
                return;
            }
            else
            {
                errorProvider1.SetError(txtFineFees, null);
            }

            if(!clsValidation.IsNumber(txtFineFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Numbers only");
                return;
            }
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to detain this license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            _DetaindID = ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.Detain(Convert.ToSingle(txtFineFees.Text), clsGlobal.CurrentUser.UserID);
            if (_DetaindID == -1) 
            {
                MessageBox.Show("Faild to Detain this License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            lblDetainID.Text = _DetaindID.ToString();
            MessageBox.Show("License Detained Successfully with ID = " + _DetaindID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnDetain.Enabled = false;
            ctrlDriverLicenseinfoWithFilter1.FilterEnabled = false;
            txtFineFees.Enabled = false;
            llShowLicenseInfo.Enabled = true;
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_SelectedLicenseID);
            frm.ShowDialog();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicensesHistory frm = new frmShowLicensesHistory(ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
