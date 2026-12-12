using DVLD_Business_Tier;
using DVLD_SELF_Version.Global;
using DVLD_SELF_Version.Licenses;
using DVLD_SELF_Version.Licenses.InternationalLicenses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Applications.InternationalLicense
{
    public partial class frmNewInterNationalLicense : Form
    {
        private int _internationalLicenseID = -1;
        //Single Source of Truth
        private DateTime _IssueDate = DateTime.Now;
        public frmNewInterNationalLicense()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                lblLocalLicenseID.Image = IconHelper.Load("Local_Driving_License.svg", 25);
                lblInternationalLicenseID.Image = IconHelper.Load("International_License.svg", 25);
                lblApplicationDate.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblIssueDate.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblFees.Image = IconHelper.Load("Fees.svg", 25);
                lblApplicationID.Image = IconHelper.Load("International_Driving_License_Application.svg", 25);
                lblExpirationDate.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblCreatedByUser.Image = IconHelper.Load("Current_User_Info_Alt.svg", 25);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 25);
                btnIssue.Image = IconHelper.Load("Issue_Driving_License_Alternative.svg", 25);
            }
        }

        private void ctrlDriverLicenseinfoWithFilter1_OnLicenseSelected(int obj)
        {
            //Receiving data and updating the UI
            int SelectedLicenseID = obj;
            lblLocalLicenseID.Text = SelectedLicenseID.ToString();
            llShowLicenseHistory.Enabled = (SelectedLicenseID != -1);

            //Handling the absence of a license
            if (SelectedLicenseID == -1) //Guard Clauses
            {
                return;
            }

            //Business Validation (1)
            if (ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.LicenseClass != 3)
            {
                MessageBox.Show("Selected License should be Class 3, select another one.", "Not allowed",
                                                             MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int ActiveInternationalLicenseID =
                clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID
                (ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.DriverID);
            //Business Validation (2)
            if (ActiveInternationalLicenseID != -1)
            {
                MessageBox.Show("Person already has an active international license with ID = " + ActiveInternationalLicenseID.ToString(),
                                "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                llShowLicenseinfo.Enabled = true;
                _internationalLicenseID = ActiveInternationalLicenseID;
                btnIssue.Enabled = false;
                return;
            }

            btnIssue.Enabled = true;
        }

        private void frmNewInterNationalLicense_Load(object sender, EventArgs e)
        {
            
            lblApplicationDate.Text = clsFormat.DateToShort(_IssueDate);
            lblIssueDate.Text = clsFormat.DateToShort(_IssueDate);
            lblFees.Text = clsApplicationType.FindApplicationTypeByID((int)clsApplication.EnApplicationType.NewInternationalLicense).ApplicationTypeFees.ToString();
            lblExpirationDate.Text = clsFormat.DateToShort(_IssueDate.AddYears(1));
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to issue the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsInternationalLicense InternationalLicense = new clsInternationalLicense();
            //Base Application 
            InternationalLicense.ApplicantPersonID = ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID;
            InternationalLicense.ApplicationDate = _IssueDate;
            InternationalLicense.ApplicationStatus = clsApplication.EnApplicationStatus.Completed;
            InternationalLicense.LastStatusDate = _IssueDate;
            InternationalLicense.PaidFees = clsApplicationType.FindApplicationTypeByID((int)clsApplication.EnApplicationType.NewInternationalLicense).ApplicationTypeFees;
            InternationalLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;
           
            InternationalLicense.DriverID = ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.DriverID;
            InternationalLicense.IssuedUsingLocalLicenseID = ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.LicenseID;
            InternationalLicense.IssueDate = _IssueDate;
            InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);
            InternationalLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            //Saving opperation
            if (!InternationalLicense.Save()) 
            {
                MessageBox.Show("Faild To Issue the International License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            lblApplicationID.Text = InternationalLicense.ApplicationID.ToString();
            _internationalLicenseID = InternationalLicense.InternationalLicenseID;
            lblInternationalLicenseID.Text = _internationalLicenseID.ToString();
            MessageBox.Show("International License Issued Successfully with ID=" + InternationalLicense.InternationalLicenseID.ToString(), 
                            "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnIssue.Enabled = false;
            ctrlDriverLicenseinfoWithFilter1.FilterEnabled = false;
            llShowLicenseinfo.Enabled = true;
        }

        private void llShowLicenseinfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(_internationalLicenseID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int PersonID = ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID;
            frmShowLicensesHistory frm = new frmShowLicensesHistory(PersonID);
            frm.ShowDialog();
        }
    }
}
