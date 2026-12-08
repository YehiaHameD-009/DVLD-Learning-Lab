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
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Licenses.InternationalLicenses.Controls
{
    public partial class CtrlInternationalLicenseInfo : UserControl
    {
        private clsInternationalLicense _InternationalLicense;
        private int _InternationalLicenseID = -1;
        public CtrlInternationalLicenseInfo()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                lblLocalLicenseID.Image = IconHelper.Load("Local_Driving_License.svg", 25);
                lblInternationalLicenseID.Image = IconHelper.Load("International_License.svg", 25);
                lblFullName.Image = IconHelper.Load("Name.svg", 25);
                lblIssueDate.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblNationalNo.Image = IconHelper.Load("National.svg", 25);
                lblGendor.Image = IconHelper.Load("Gender.svg", 25);
                lblApplicationID.Image = IconHelper.Load("International_Driving_License_Application.svg", 25);
                lblExpirationDate.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblDateOfBirth.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                lblDriverID.Image = IconHelper.Load("Drivers.svg", 25);
                lblIsActive.Image = IconHelper.Load("IsActive_License_Concept2.svg", 25);
            }                
        }

        public int InternationalLicenseID
        {
            get
            {
                return _InternationalLicenseID;
            }
        }

        private void _LoadPersonImage()
        {
            if (_InternationalLicense.DriverInfo.PersonInfo.Gendor == 0)
            {
                pbPersonImage.Image = Resources.Male_512;
            }
            else
            {
                pbPersonImage.Image = Resources.Female_512;
            }

            string ImagePath = _InternationalLicense.DriverInfo.PersonInfo.ImagePath;
            if (ImagePath != "")
            {
                if (File.Exists(ImagePath))
                {
                    pbPersonImage.Load(ImagePath);
                }
                else
                {
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void LoadInfo(int InternationalLicenseID)
        {
            _InternationalLicenseID = InternationalLicenseID;
            _InternationalLicense = clsInternationalLicense.Find(_InternationalLicenseID);
            if (_InternationalLicense == null)
            {
                MessageBox.Show("Could't find License ID = " + _InternationalLicenseID.ToString(),
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _InternationalLicenseID = -1;
                return;
            }
            // License Identity
            lblInternationalLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();
            lblDriverID.Text = _InternationalLicense.DriverID.ToString();
            lblApplicationID.Text = _InternationalLicense.ApplicationID.ToString();
            lblLocalLicenseID.Text = _InternationalLicense.IssuedUsingLocalLicenseID.ToString();
            // License Details           
            lblIssueDate.Text = clsFormat.DateToShort(_InternationalLicense.IssueDate);
            lblExpirationDate.Text = clsFormat.DateToShort(_InternationalLicense.ExpirationDate);                     
            // License Status
            lblIsActive.Text = _InternationalLicense.IsActive ? "Yes" : "No";            
            // Personal Info                     
            lblFullName.Text = _InternationalLicense.DriverInfo.PersonInfo.FullName;
            lblDateOfBirth.Text = clsFormat.DateToShort(_InternationalLicense.DriverInfo.PersonInfo.DateOfBirth);
            lblGendor.Text = _InternationalLicense.DriverInfo.PersonInfo.Gendor == 0 ? "Male" : "Female";
            lblNationalNo.Text = _InternationalLicense.DriverInfo.PersonInfo.NationalNo;
            _LoadPersonImage();
        }
    }
}
