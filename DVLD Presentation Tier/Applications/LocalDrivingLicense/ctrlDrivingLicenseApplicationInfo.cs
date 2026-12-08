using DVLD_Business_Tier;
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

namespace DVLD_SELF_Version.Applications.LocalDrivingLicense
{
    public partial class ctrlDrivingLicenseApplicationInfo : UserControl
    {

        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        private int _LocalDrivingLicenseApplicationID = -1;
        private int _LicenseID;

        public int LocalDrivingLicenseApplicationID
        {
            get { return _LocalDrivingLicenseApplicationID; }
        }

        public ctrlDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                DLID.Image = IconHelper.Load("Local_Driving_License_Application.svg", 20);
                LicenseclassesType.Image = IconHelper.Load("License_Classes.svg", 20);
                numberofTests.Image = IconHelper.Load("Retake_Test.svg", 20);
                llLicenseInfo.Image = IconHelper.Load("Local_Driving_License.svg", 20);
            }
        }

        private void _ResetLocalDrivingApplicationInfo()
        {
            _LocalDrivingLicenseApplication = null; // Defult Object Status
            _LocalDrivingLicenseApplicationID = -1;
            lblDLAppID.Text = "[???]";
            lblAppliedForLicense.Text = "[???]";
            lblPassedTests.Text = "[???]";
            ctrlApplicationBasicInfo1.ResetApplicationInfo();
        }

        private void _FillLocalDrivingApplicationInfo()
        {
            _LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID; // to renew the ID correctly
            lblDLAppID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblAppliedForLicense.Text = clsLicenseClass.Find(_LocalDrivingLicenseApplication.LicenseClassID).ClassName;
            lblPassedTests.Text = _LocalDrivingLicenseApplication.GetPassedTestCount().ToString() + "/3";
            ctrlApplicationBasicInfo1.LoadApplicationInfo(_LocalDrivingLicenseApplication.ApplicationID);
        }

        public void LoadApplicationInfoByLocalDrivingLicenseApplicationID(int LocalDrivingLicenseApplicationID)
        {
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByID(LocalDrivingLicenseApplicationID);
            if (_LocalDrivingLicenseApplication == null) 
            {
                _ResetLocalDrivingApplicationInfo();
                MessageBox.Show("No Application with ApplicationID = " + LocalDrivingLicenseApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillLocalDrivingApplicationInfo();
        }

        public void LoadApplicationInfoByApplicationID(int ApplicationID)
        {
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByApplicationID(ApplicationID);
            if (_LocalDrivingLicenseApplication == null)
            {
                _ResetLocalDrivingApplicationInfo();
                MessageBox.Show("No Application with ApplicationID = " + ApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillLocalDrivingApplicationInfo();
        }

        private void llLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //int LicenseID = clsLocalDrivingLicenseApplication.FindByID(_LocalDrivingLicenseApplicationID).GetActiveLicenseID();
            //if (LicenseID != -1)
            //{
            //    frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            //    frm.ShowDialog();
            //}
            //else
            //{
            //    MessageBox.Show("There is no License To Show", "No License", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}

            frmShowLicenseInfo frm = new frmShowLicenseInfo(_LocalDrivingLicenseApplication.GetActiveLicenseID());
            frm.ShowDialog();

        }
    }
}
