using DVLD_Business_Tier;
using DVLD_SELF_Version.Applications.ApplicationTypes;
using DVLD_SELF_Version.Applications.InternationalLicense;
using DVLD_SELF_Version.Applications.LocalDrivingLicense;
using DVLD_SELF_Version.Applications.ReleaseDetainLicense;
using DVLD_SELF_Version.Applications.RenewDriverLicense;
using DVLD_SELF_Version.Applications.ReplaceLostOrDamagedLicense;
using DVLD_SELF_Version.Applications.TestTypes;
using DVLD_SELF_Version.Driver;
using DVLD_SELF_Version.Licenses.DetainLicense;
using DVLD_SELF_Version.Login;
using DVLD_SELF_Version.People;
using DVLD_SELF_Version.User;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version
{
    public partial class FrmMain : Form
    {
        FrmLogin _frmLogin;
        public FrmMain(FrmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                applicationsToolStripMenuItem.Image = IconHelper.Load("Applications.svg", 60);
                drivingLicenseServicesToolStripMenuItem.Image = IconHelper.Load("Driver_License_Services.svg", 50);
                manageApplicationsToolStripMenuItem.Image = IconHelper.Load("manage_applications.svg", 50);
                manageApplicationTypesToolStripMenuItem.Image = IconHelper.Load("Manage_Application_Types.svg", 50);
                detainLicenseToolStripMenuItem.Image = IconHelper.Load("detained-driver-license.svg", 50);
                manageTestTypesToolStripMenuItem.Image = IconHelper.Load("manage_test_types.svg", 50);
                newDrivingLicenseToolStripMenuItem.Image = IconHelper.Load("New_Driving_License.svg", 45);
                replacementToolStripMenuItem.Image = IconHelper.Load("Replacement_Lost_or_Damaged_License.svg", 45);
                renewDrivingLicenseToolStripMenuItem.Image = IconHelper.Load("Renew_Driving_License.svg", 45);
                releaseDetainedToolStripMenuItem.Image = IconHelper.Load("Release_Detained_License_Alt.svg", 45);
                retakeTestsToolStripMenuItem.Image = IconHelper.Load("Retake_Test.svg", 45);
                localDrivingLicenseToolStripMenuItem.Image = IconHelper.Load("Local_Driving_License.svg", 45);
                internationalLicenseToolStripMenuItem.Image = IconHelper.Load("International_License.svg", 45);
                localDrivingLicenseApplicationToolStripMenuItem.Image = IconHelper.Load("Local_Driving_License_Application.svg", 45);
                internationalDrivingLicenseApplicationToolStripMenuItem.Image = IconHelper.Load("International_Driving_License_Application.svg", 45);
                manageDetainedLicenseToolStripMenuItem.Image = IconHelper.Load("Manage_Detained_License.svg", 45);
                detainLicenseToolStripMenuItem1.Image = IconHelper.Load("Detain_License.svg", 45);
                releaseDetainedLicenseToolStripMenuItem.Image = IconHelper.Load("Release_Detained_License_Alt.svg", 45);
                peopleToolStripMenuItem.Image = IconHelper.Load("People.svg", 60);
                driversToolStripMenuItem.Image = IconHelper.Load("Drivers.svg", 60);
                usersToolStripMenuItem.Image = IconHelper.Load("Users.svg", 60);
                accountSettingsToolStripMenuItem.Image = IconHelper.Load("Account_Settings.svg", 60);
                currentUserInfoToolStripMenuItem.Image = IconHelper.Load("Current_User_Info_Alt.svg", 45);
                changePasswordToolStripMenuItem.Image = IconHelper.Load("Change_Password.svg", 45);
                signOutToolStripMenuItem.Image = IconHelper.Load("Sign_Out_Alt.svg", 45);
            }
        }
        public FrmMain()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                applicationsToolStripMenuItem.Image = IconHelper.Load("Applications.svg", 60);
                drivingLicenseServicesToolStripMenuItem.Image = IconHelper.Load("Driver_License_Services.svg", 50);
                manageApplicationsToolStripMenuItem.Image = IconHelper.Load("manage_applications.svg", 50);
                manageApplicationTypesToolStripMenuItem.Image = IconHelper.Load("Manage_Application_Types.svg", 50);
                detainLicenseToolStripMenuItem.Image = IconHelper.Load("detained-driver-license.svg", 50);
                manageTestTypesToolStripMenuItem.Image = IconHelper.Load("manage_test_types.svg", 50);
                newDrivingLicenseToolStripMenuItem.Image = IconHelper.Load("New_Driving_License.svg", 45);
                replacementToolStripMenuItem.Image = IconHelper.Load("Replacement_Lost_or_Damaged_License.svg", 45);
                renewDrivingLicenseToolStripMenuItem.Image = IconHelper.Load("Renew_Driving_License.svg", 45);
                releaseDetainedToolStripMenuItem.Image = IconHelper.Load("Release_Detained_License_Alt.svg", 45);
                retakeTestsToolStripMenuItem.Image = IconHelper.Load("Retake_Test.svg", 45);
                localDrivingLicenseToolStripMenuItem.Image = IconHelper.Load("Local_Driving_License.svg", 45);
                internationalLicenseToolStripMenuItem.Image = IconHelper.Load("International_License.svg", 45);
                localDrivingLicenseApplicationToolStripMenuItem.Image = IconHelper.Load("Local_Driving_License_Application.svg", 45);
                internationalDrivingLicenseApplicationToolStripMenuItem.Image = IconHelper.Load("International_Driving_License_Application.svg", 45);
                manageDetainedLicenseToolStripMenuItem.Image = IconHelper.Load("Manage_Detained_License.svg", 45);
                detainLicenseToolStripMenuItem1.Image = IconHelper.Load("Detain_License.svg", 45);
                releaseDetainedLicenseToolStripMenuItem.Image = IconHelper.Load("Release_Detained_License_Alt.svg", 45);
                peopleToolStripMenuItem.Image = IconHelper.Load("People.svg", 60);
                driversToolStripMenuItem.Image = IconHelper.Load("Drivers.svg", 60);
                usersToolStripMenuItem.Image = IconHelper.Load("Users.svg", 60);
                accountSettingsToolStripMenuItem.Image = IconHelper.Load("Account_Settings.svg", 60);
                currentUserInfoToolStripMenuItem.Image = IconHelper.Load("Current_User_Info_Alt.svg", 45);
                changePasswordToolStripMenuItem.Image = IconHelper.Load("Change_Password.svg", 45);
                signOutToolStripMenuItem.Image = IconHelper.Load("Sign_Out_Alt.svg", 45);
            }
             
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.White;
            this.Refresh();
        }

        private void localDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
           Form frm1 = new frmAddUpdateLocalDrivingLicesnseApplication();
            frm1.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm1 = new FrmListUsers();
            frm1.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        { 
            clsGlobal.CurrentUser = null;
            _frmLogin.Show();
            this.Close();
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new FrmListPeople();
            frm.ShowDialog();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmUserInfo frm = new FrmUserInfo(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmChangePassword Frm1 = new FrmChangePassword(clsGlobal.CurrentUser.UserID);
            Frm1.ShowDialog();
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmListApplicationTypes frm = new FrmListApplicationTypes();
            frm.ShowDialog();
        }

        private void localDrivingLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplications frm = new frmListLocalDrivingLicenseApplications();
            frm.ShowDialog();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRenewLocalDriverLicense frm = new FrmRenewLocalDriverLicense();
            frm.ShowDialog();
        }

        private void replacementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplaceLostOrDamagedLicense frm = new frmReplaceLostOrDamagedLicense();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense();
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense();
            frm.ShowDialog();
        }

        private void manageDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDetainedLicenses frm = new frmListDetainedLicenses();
            frm.ShowDialog();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewInterNationalLicense frm = new frmNewInterNationalLicense();
            frm.ShowDialog();
        }

        private void internationalDrivingLicenseApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListinternationalLicense frm = new frmListinternationalLicense();
            frm.ShowDialog();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmListTestTypes frm = new FrmListTestTypes();
            frm.ShowDialog();
        }

        private void retakeTestsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplications frm1 = new frmListLocalDrivingLicenseApplications();
            frm1.ShowDialog();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDrivers frm = new frmListDrivers();
            frm.ShowDialog();
        }

        private void releaseDetainedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense();
            frm.ShowDialog();
        }
    }
}
