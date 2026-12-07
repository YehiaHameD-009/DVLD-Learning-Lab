using DVLD_Business_Tier;
using DVLD_SELF_Version.Global;
using DVLD_SELF_Version.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Applications.Controls
{
    public partial class ctrlApplicationBasicInfo : UserControl
    {
        private clsApplication _Application;
        private int _ApplicationID = -1;


        public int ApplicationID
        {
            get { return _ApplicationID; }
        }



        public ctrlApplicationBasicInfo()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                id.Image = IconHelper.Load("Person_ID.svg", 20);
                status.Image = IconHelper.Load("Show_Person_Details.svg", 20);
                fees.Image = IconHelper.Load("Fees.svg", 20);
                type.Image = IconHelper.Load("Applications.svg", 20);
                applicant.Image = IconHelper.Load("Person_ID.svg", 20);
                date.Image = IconHelper.Load("Date_of_Birth.svg", 20);
                statusdate.Image = IconHelper.Load("Date_of_Birth.svg", 20);
                Creator.Image = IconHelper.Load("Person_ID.svg", 20);
            }
        }


        public void LoadApplicationInfo(int ApplicationID)
        {
            _Application = clsApplication.FindBaseApplication(ApplicationID);
            if (_Application == null) 
            {
                ResetApplicationInfo();
                MessageBox.Show("No Application with that ID :" + ApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                _FillApplicationInfo();
            }
        }


        private void _FillApplicationInfo()
        {
            _ApplicationID = _Application.ApplicationID;
            lblID.Text = _Application.ApplicationID.ToString();
            lblApplicationstatus.Text = _Application.ApplicationStatusText;
            lblFees.Text = _Application.PaidFees.ToString();
            lblApplicationType.Text = _Application.ApplicationTypeInfo.ApplicationTypeTitle;
            lblAplicantname.Text = _Application.ApplicantFullName;
            lblApplicationDate.Text = clsFormat.DateToShort(_Application.ApplicationDate);
            lblStatusDate.Text = clsFormat.DateToShort(_Application.LastStatusDate);
            lblCreator.Text = _Application.CreatedByUserInfo.UserName;
        }

        public void ResetApplicationInfo()
        {
            _ApplicationID = -1;

            lblID.Text = "[????]";
            lblApplicationstatus.Text = "[????]";
            lblFees.Text = "[$$$]";
            lblApplicationType.Text = "[????]";
            lblAplicantname.Text = "[????]";
            lblApplicationDate.Text = "[???/???/???]";
            lblStatusDate.Text = "[???/???/???]";
            lblCreator.Text = "[????]";            
        }

        private void llPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmShowPersonInfo frm = new FrmShowPersonInfo(_Application.ApplicantPersonID);
            frm.ShowDialog();

            LoadApplicationInfo(_ApplicationID);
        }
    }
}
