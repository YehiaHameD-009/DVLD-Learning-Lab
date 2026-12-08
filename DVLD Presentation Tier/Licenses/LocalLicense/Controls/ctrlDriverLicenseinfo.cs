using DVLD_Business_Tier;
using DVLD_SELF_Version.Global;
using DVLD_SELF_Version.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Licenses.LocalLicense.Controls
{
    public partial class ctrlDriverLicenseinfo : UserControl
    {
        private clsLicense _License;
        private int _LicenseID = -1;
        public ctrlDriverLicenseinfo()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                lblLicenseID.Image = IconHelper.Load("Local_Driving_License.svg", 25);
                lblClass.Image = IconHelper.Load("License_Classes.svg", 25);
                lblFullName.Image = IconHelper.Load("Name.svg", 25);
                lblIssueDate.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblNationalNo.Image = IconHelper.Load("National.svg", 25);
                lblGendor.Image = IconHelper.Load("Gender.svg", 25);
                lblNotes.Image = IconHelper.Load("Notes.svg", 25);
                lblExpirationDate.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblDateOfBirth.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblDriverID.Image = IconHelper.Load("Drivers.svg", 25);
                lblIsActive.Image = IconHelper.Load("IsActive_License_Concept2.svg", 25);
                lblIsDetained.Image = IconHelper.Load("detained-driver-license.svg", 25);
                lblIssueReason.Image = IconHelper.Load("Issue_Driving_License_Alternative.svg", 25);
            }
        }
        public int LicenseID
        {
            get
            {
                return _LicenseID;
            }
        }

        public clsLicense SelectedLicenseInfo
        {
            get
            {
              return _License;
            }
        }

        private void _LoadPersonImage()
        {
            if (_License.DriverInfo.PersonInfo.Gendor == 0) 
            {
                pbPersonImage.Image = Resources.Male_512;
            }
            else
            {
                pbPersonImage.Image = Resources.Female_512;
            }

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;
            if (ImagePath != "") 
            {
                if(File.Exists(ImagePath))
                {
                    pbPersonImage.Load(ImagePath);
                }
                else
                {
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        public void LoadInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsLicense.Find(_LicenseID);
            if (_License == null) 
            {
                MessageBox.Show("Could't find License ID = " + _LicenseID.ToString(),
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
            }
            // License Identity
            lblLicenseID.Text = _License.LicenseID.ToString();
            lblDriverID.Text = _License.DriverID.ToString();
            // License Details 
            lblClass.Text = _License.LicenseClassInfo.ClassName;
            lblIssueDate.Text = clsFormat.DateToShort(_License.IssueDate);
            lblExpirationDate.Text = clsFormat.DateToShort(_License.ExpirationDate);
            lblIssueReason.Text = _License.IssueReasonText;
            lblNotes.Text = _License.Notes;
            // License Status
            lblIsActive.Text = _License.IsActive ? "Yes" : "No";
            lblIsDetained.Text = _License.IsDetained ? "Yes" : "No";
            // Personal Info                     
            lblFullName.Text = _License.DriverInfo.PersonInfo.FullName;
            lblDateOfBirth.Text = clsFormat.DateToShort(_License.DriverInfo.PersonInfo.DateOfBirth);
            lblGendor.Text = _License.DriverInfo.PersonInfo.Gendor == 0 ? "Male" : "Female";
            lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
            _LoadPersonImage();
        }
    }
}
