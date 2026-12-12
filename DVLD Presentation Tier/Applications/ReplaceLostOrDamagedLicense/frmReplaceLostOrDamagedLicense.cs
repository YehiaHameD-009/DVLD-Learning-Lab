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
using static DVLD_Business_Tier.clsLicense;

namespace DVLD_SELF_Version.Applications.ReplaceLostOrDamagedLicense
{
        public partial class frmReplaceLostOrDamagedLicense : Form
    {
        private int _NewLicenseID = -1;
        private DateTime _IssueDate = DateTime.Now;
        public frmReplaceLostOrDamagedLicense()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                lblApplicationID.Image = IconHelper.Load("Applications.svg", 25);
                lblRreplacedLicenseID.Image = IconHelper.Load("Replacement_Lost_or_Damaged_License.svg", 25);
                lblApplicationDate.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblOldLicenseID.Image = IconHelper.Load("Local_Driving_License.svg", 25);
                lblApplicationFees.Image = IconHelper.Load("Fees.svg", 25);
                lblCreatedByUser.Image = IconHelper.Load("Current_User_Info_Alt.svg", 25);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 25);
                btnIssueReplacement.Image = IconHelper.Load("Issue_Driving_License_Alternative.svg", 25);
            }                
        }

        private int _GetApplicationTypeID()
        {
            if (rbDamagedLicense.Checked) 
            {
                return (int)clsApplication.EnApplicationType.ReplaceDamagedDrivingLicense;
            }
            else
            {
                return (int)clsApplication.EnApplicationType.ReplaceLostDrivingLicense;
            }
        }

        private EnIssueReason _GetIssueReason()
        {
            if (rbDamagedLicense.Checked)
            {
                return clsLicense.EnIssueReason.Damaged;
            }
            else
            {
                return clsLicense.EnIssueReason.Lost;
            }
        }

        private void frmReplaceLostOrDamagedLicense_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text = clsFormat.DateToShort(_IssueDate);
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;

            rbDamagedLicense.Checked = true;
        }

        private void frmReplaceLostOrDamagedLicense_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseinfoWithFilter1.txtLicenseIDFocus();
        }

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replace Damaged License";
            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationType.FindApplicationTypeByID(_GetApplicationTypeID()).ApplicationTypeFees.ToString();
        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replace Lost License";
            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationType.FindApplicationTypeByID(_GetApplicationTypeID()).ApplicationTypeFees.ToString();
        }

        private void ctrlDriverLicenseinfoWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            lblOldLicenseID.Text = SelectedLicenseID.ToString();
            llShowLicenseHistory.Enabled = (SelectedLicenseID != -1);
            if (SelectedLicenseID == -1) 
            {
                return;
            }

            if (!ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.IsActive) 
            {
                MessageBox.Show("Selected License isn't Active, Please choose an active One."
                              , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssueReplacement.Enabled = false;
                return;
            }

            btnIssueReplacement.Enabled = true;
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Issue a Replacement for this license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            clsLicense NewLicense = 
            ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.Replace(_GetIssueReason(), clsGlobal.CurrentUser.UserID);

            if (NewLicense == null) 
            {
                MessageBox.Show("Faild to Issue The Replacement for this License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            lblApplicationID.Text = NewLicense.ApplicationID.ToString();
            _NewLicenseID = NewLicense.LicenseID;
            lblRreplacedLicenseID.Text = _NewLicenseID.ToString();
            MessageBox.Show("Replacment Successfully with ID =" + _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            gbReplacementFor.Enabled = false;
            ctrlDriverLicenseinfoWithFilter1.FilterEnabled = false;
            btnIssueReplacement.Enabled = false;
            llShowLicenseInfo.Enabled = true;
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int PersonID = ctrlDriverLicenseinfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID;
            frmShowLicensesHistory frm = new frmShowLicensesHistory(PersonID);
            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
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
