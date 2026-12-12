using DVLD_Business_Tier;
using DVLD_SELF_Version.Global;
using DVLD_SELF_Version.Licenses;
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

namespace DVLD_SELF_Version.Applications.ReleaseDetainLicense
{
    public partial class frmReleaseDetainedLicense : Form
    {
        private int _SelectedLicenseID = -1;
        public frmReleaseDetainedLicense()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                lblCreatedByUser.Image = IconHelper.Load("Current_User_Info_Alt.svg", 25);
                lblDetainDate.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblDetainID.Image = IconHelper.Load("Detain_License.svg", 25);
                FineFees.Image = IconHelper.Load("Fees.svg", 25);
                TotalFees.Image = IconHelper.Load("Fees.svg", 25);
                ApplicationFees.Image = IconHelper.Load("Fees.svg", 25);
                ApplicationID.Image = IconHelper.Load("Applications.svg", 25);
                lblLicenseID.Image = IconHelper.Load("Local_Driving_License.svg", 25);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 25);
                btnRelease.Image = IconHelper.Load("Release_Detained_License_Alt.svg", 25);
            }               
        }

        public frmReleaseDetainedLicense(int LicenseID)
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                lblCreatedByUser.Image = IconHelper.Load("Current_User_Info_Alt.svg", 25);
                lblDetainDate.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblDetainID.Image = IconHelper.Load("Detain_License.svg", 25);
                FineFees.Image = IconHelper.Load("Fees.svg", 25);
                TotalFees.Image = IconHelper.Load("Fees.svg", 25);
                ApplicationFees.Image = IconHelper.Load("Fees.svg", 25);
                ApplicationID.Image = IconHelper.Load("Applications.svg", 25);
                lblLicenseID.Image = IconHelper.Load("Local_Driving_License.svg", 25);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 25);
                btnRelease.Image = IconHelper.Load("Release_Detained_License_Alt.svg", 25);
            }                
            _SelectedLicenseID = LicenseID;
            ctrlDriverLicenseinfoWithFilter1.LoadLicenseInfo(_SelectedLicenseID);
            ctrlDriverLicenseinfoWithFilter1.FilterEnabled = false;
        }

        private void frmReleaseDetainedLicense_Activated(object sender, EventArgs e)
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

            if (!ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.IsDetained) 
            {
                MessageBox.Show("License U chose isn't detained, please pick another one."
                              , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //the application
            lblApplicationFees.Text = clsApplicationType.FindApplicationTypeByID((int)clsApplication.EnApplicationType.ReleaseDetainedDrivingLicsense).ApplicationTypeFees.ToString();
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;

            //Detain opperation
            lblDetainID.Text = ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.DetainedLicenseInfo.DetainID.ToString();
            lblLicenseID.Text = ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.LicenseID.ToString();
            lblCreatedByUser.Text = ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.DetainedLicenseInfo.CreatedByUserInfo.UserName;
            lblDetainDate.Text = clsFormat.DateToShort(ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.DetainedLicenseInfo.DetainDate);
            lblFineFees.Text = ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.DetainedLicenseInfo.FineFees.ToString();
            lblTotalFees.Text = (Convert.ToSingle(lblApplicationFees.Text) + Convert.ToSingle(lblFineFees.Text)).ToString();

            btnRelease.Enabled = true;
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Release this detained license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            int ApplicationID = -1;

            bool IsReleased = ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.ReleaseDetainedLicense(clsGlobal.CurrentUser.UserID, ref ApplicationID);
            this.ApplicationID.Text = ApplicationID.ToString();

            if (!IsReleased)
            {
                MessageBox.Show("Faild to to release the Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Released Successfully ", "Detained License Released", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRelease.Enabled = false;
            ctrlDriverLicenseinfoWithFilter1.FilterEnabled = false;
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
