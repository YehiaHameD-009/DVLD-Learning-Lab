using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using DVLD.Business;
using DVLD_SELF_Version.Properties;
using DVLD_Business_Tier;

namespace DVLD_SELF_Version.People.Controls
{
    public partial class ctrlPersonCard : UserControl
    {
        private clsPerson _Person;
        private int _PersonID = -1;

        public int PersonID
        {
            get { return _PersonID; }
        }

        public clsPerson SelectedPersonInfo
        {
            get { return _Person; }
        }
        public ctrlPersonCard()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                label2.Image = IconHelper.Load("Name.svg", 25);
                label3.Image = IconHelper.Load("National.svg", 25);
                label4.Image = IconHelper.Load("Gender.svg", 25);
                label5.Image = IconHelper.Load("Email.svg", 25);
                label6.Image = IconHelper.Load("Address.svg", 25);
                label7.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                label8.Image = IconHelper.Load("Phone.svg", 25);
                label9.Image = IconHelper.Load("Country.svg", 25);
            }
        }


        public void ResetPersonInfo()
        {
            _PersonID = -1;
            lblPersonID.Text = "[?????]";
            lblName.Text = "[?????]";         
            lblNational.Text = "[?????]";
            lblGender.Text = "[?????]";
            lblEmail.Text = "[?????]";
            lblAddress.Text = "[?????]";
            lblDateOfBirth.Text = "[?????]";
            lblPhone.Text = "[?????]";
            lblCountry.Text = "[?????]";
            pbPersonImage.Image = Resources.Male_512;
        }

        private void _LoadPersonImage()
        {
            if (_Person.Gendor == 0)
                pbPersonImage.Image = Resources.Male_512;
            else
                pbPersonImage.Image = Resources.Female_512;

            string Imagepath = _Person.ImagePath;
            if (Imagepath!=null)
            {
                if (File.Exists(Imagepath))
                {
                    pbPersonImage.ImageLocation = Imagepath;
                }
                else
                {
                    MessageBox.Show("Could Not Found the " + Imagepath, "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        
        }

        private void _FillPersonInfo()
        {
            llEditPersonInfo.Enabled = true;
            _PersonID = _Person.PersonID;
            lblPersonID.Text = _Person.PersonID.ToString();
            lblName.Text = _Person.FullName;
            lblNational.Text = _Person.NationalNo;
            lblGender.Text = _Person.Gendor == 0 ? "Male" : "Female";
            lblEmail.Text = _Person.Email;
            lblAddress.Text = _Person.Address;
            lblDateOfBirth.Text = _Person.DateOfBirth.ToShortDateString();
            lblPhone.Text = _Person.Phone;
            lblCountry.Text = clsCountry.Find(_Person.NationalityCountryID).CountryName;
            _LoadPersonImage();
        }

        public void LoadPersonInfo(int PersonID)
        {
            _Person = clsPerson.Find(PersonID);
            if (_Person == null) 
            {
                ResetPersonInfo();
                MessageBox.Show("No Person Found With ID : " + PersonID.ToString(), "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillPersonInfo();
        }

        public void LoadPersonInfo(string NationalNo)
        {
            _Person = clsPerson.Find(NationalNo);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person Found With National Num : " + NationalNo, "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillPersonInfo();
        }

        private void llEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmAddUpdatePerson frm = new FrmAddUpdatePerson(_PersonID);
            frm.ShowDialog();

            LoadPersonInfo(_PersonID);
        }

       
    }
}
