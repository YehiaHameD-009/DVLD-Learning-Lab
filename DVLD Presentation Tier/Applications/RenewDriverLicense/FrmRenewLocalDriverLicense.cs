using DVLD_Business_Tier;
using DVLD_SELF_Version.Global;
using DVLD_SELF_Version.Licenses;
using DVLD_SELF_Version.Licenses.LocalLicense;
using DVLD_SELF_Version.Licenses.LocalLicense.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Applications.RenewDriverLicense
{
    public partial class FrmRenewLocalDriverLicense : Form
    {
        private int _NewLicenseID = -1;
        //Single Source of Truth
        private DateTime _IssueDate = DateTime.Now;
        public FrmRenewLocalDriverLicense()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                lbloldLicenseID.Image = IconHelper.Load("Local_Driving_License.svg", 25);
                lblNewLicenseID.Image = IconHelper.Load("International_License.svg", 25);
                lblApplicationDate.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblIssueDate.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblApplicationFees.Image = IconHelper.Load("Fees.svg", 25);
                lblLicenseFees.Image = IconHelper.Load("Fees.svg", 25);
                lblTotalFees.Image = IconHelper.Load("Fees.svg", 25);
                lblRenewApplicationID.Image = IconHelper.Load("International_Driving_License_Application.svg", 25);
                lblExpirationDate.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblCreatedByUser.Image = IconHelper.Load("Current_User_Info_Alt.svg", 25);
                Notes.Image = IconHelper.Load("Notes.svg", 25);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 25);
                btnRenew.Image = IconHelper.Load("Renew_Driving_License.svg", 25);
            }
        }

        private void FrmRenewLocalDriverLicense_Load(object sender, EventArgs e)
        {
            ctrlDriverLicenseinfoWithFilter1.txtLicenseIDFocus();

            lblApplicationDate.Text = clsFormat.DateToShort(_IssueDate);
            lblIssueDate.Text = clsFormat.DateToShort(_IssueDate);
            //lblExpirationDate .Text = "????";
            lblApplicationFees.Text = clsApplicationType.
            FindApplicationTypeByID((int)clsApplication.EnApplicationType.RenewDrivingLicense).ApplicationTypeFees.ToString();
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
        }

        private void ctrlDriverLicenseinfoWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            lbloldLicenseID.Text = SelectedLicenseID.ToString();
            llShowLicenseHistory.Enabled = (SelectedLicenseID != -1);

            if (SelectedLicenseID == -1) 
            {
                return;
            }

            int DefaultValidtyLength = ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.LicenseClassInfo.DefaultValidityLength;
            lblExpirationDate.Text = clsFormat.DateToShort(_IssueDate.AddYears(DefaultValidtyLength));
            lblLicenseFees.Text = ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.LicenseClassInfo.ClassFees.ToString();
            lblTotalFees.Text = (Convert.ToSingle(lblApplicationFees.Text) + Convert.ToSingle(lblLicenseFees.Text)).ToString();
            txtNotes.Text = ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.Notes;

            if (!ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.IsLicenseExpired()) 
            {
                MessageBox.Show("Selected License isn't yet expired, it will expire on: " + clsFormat.DateToShort(ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.ExpirationDate)
                              , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return;
            }

            if (!ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.IsActive) 
            {
                MessageBox.Show("Selected License isn't Not Active, choose an active One."
                              , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return;
            }

            btnRenew.Enabled = true;
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Renew the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense =
            ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.RenewLicense(txtNotes.Text.Trim(), clsGlobal.CurrentUser.UserID);

            if (NewLicense == null) 
            {
                MessageBox.Show("Renew License is Faild", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            lblRenewApplicationID.Text = NewLicense.ApplicationID.ToString();
            _NewLicenseID = NewLicense.LicenseID;
            lblNewLicenseID.Text = _NewLicenseID.ToString();
            MessageBox.Show("Renew License is Successfully with ID = " + _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRenew.Enabled = false;
            ctrlDriverLicenseinfoWithFilter1.FilterEnabled = false;
            llShowLicenseinfo.Enabled = true;
        }

        private void FrmRenewLocalDriverLicense_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseinfoWithFilter1.txtLicenseIDFocus();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int PersonID = ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID;
            frmShowLicensesHistory frm = new frmShowLicensesHistory(PersonID);
            frm.ShowDialog();
        }

        private void llShowLicenseinfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_NewLicenseID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
