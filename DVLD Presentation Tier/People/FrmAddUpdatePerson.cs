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
using DVLD_Business_Tier;
using DVLD_SELF_Version.Properties;
using DVLD_SELF_Version.Global;

namespace DVLD_SELF_Version.People
{
    public partial class FrmAddUpdatePerson : Form
    {
        public delegate void DataBackEventHandler(object sender, int PersonID);

        public event DataBackEventHandler DataBack;

        public enum EnMode { Addnew = 0, Update = 1 };
        public enum EnGender { Male = 0, Female = 1};
       
        public FrmAddUpdatePerson(int PersonID)
        {
            InitializeComponent();

            _PersonID = PersonID;
            _Mode = EnMode.Update;
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                label1.Image = IconHelper.Load("Person_ID.svg", 25);
                label2.Image = IconHelper.Load("Name.svg", 25);
                label3.Image = IconHelper.Load("National.svg", 25);
                label4.Image = IconHelper.Load("Gender.svg", 25);
                label5.Image = IconHelper.Load("Email.svg", 25);
                label6.Image = IconHelper.Load("Address.svg", 25);
                label7.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                label8.Image = IconHelper.Load("Phone.svg", 25);
                label9.Image = IconHelper.Load("Country.svg", 25);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 27);
                btnSave.Image = IconHelper.Load("Save_Button.svg", 27);
            }
        }
        public FrmAddUpdatePerson()
        {
            InitializeComponent();
            _Mode = EnMode.Addnew;
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                label1.Image = IconHelper.Load("Person_ID.svg", 25);
                label2.Image = IconHelper.Load("Name.svg", 25);
                label3.Image = IconHelper.Load("National.svg", 25);
                label4.Image = IconHelper.Load("Gender.svg", 25);
                label5.Image = IconHelper.Load("Email.svg", 25);
                label6.Image = IconHelper.Load("Address.svg", 25);
                label7.Image = IconHelper.Load("Date_of_Birth.svg", 25);
                label8.Image = IconHelper.Load("Phone.svg", 25);
                label9.Image = IconHelper.Load("Country.svg", 25);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 27);
                btnSave.Image = IconHelper.Load("Save_Button.svg", 27);
            }
        }

        private int _PersonID = -1;   
        private EnMode _Mode;
        clsPerson _Person;

        private void _FillCountriesInComoboBox()
        {
            DataTable dtCountries = clsCountry.GetAllCountries();
            foreach (DataRow row in dtCountries.Rows )
            {
                cbCountry.Items.Add(row["CountryName"]);
            }
        }

        private void _ResetDefualtValues()
        {
            _FillCountriesInComoboBox();

            if (_Mode == EnMode.Addnew)
            {
                lblTitle.Text = "Add New Person";
                _Person = new clsPerson();
            }
            else
            {
                lblTitle.Text = "Update Person";
            }

            cbCountry.SelectedIndex = cbCountry.FindString("Egypt");

            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);

            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);

            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;

            LLRemoveImage.Visible = (pbPersonImage.ImageLocation != null);


            rbMale.Checked = true;
            if (rbMale.Checked)
            {
                pbPersonImage.Image = Resources.Male_512;
            }
            else
            {
                pbPersonImage.Image = Resources.Female_512;
            }

            txtbFirstname.Text = "";
            txtbSecondName.Text = "";
            txtBThirdName.Text = "";
            txtbLastName.Text = "";
            txtBNational.Text = "";
            txtbPhone.Text = "";
            txtbEmail.Text = "";
            txtbAddress.Text = "";

        }

        private void _LoadData()
        {
            _Person = clsPerson.Find(_PersonID);
            if (_Person == null)
            {
                MessageBox.Show("No Person With ID :" +  _PersonID ,"Person Missing",MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return; 
            }

            lblPersonID.Text = _Person.PersonID.ToString();
            txtbFirstname.Text = _Person.FirstName;
            txtbSecondName.Text = _Person.SecondName;
            txtBThirdName.Text = _Person.ThirdName;
            txtbLastName.Text = _Person.LastName;
            txtBNational.Text = _Person.NationalNo;
            dtpDateOfBirth.Value = _Person.DateOfBirth;

            if (_Person.Gendor == 0)
            {
                rbMale.Checked = true;
            }
            else
            {
                rbFemale.Checked = true;
            }                
            txtbPhone.Text = _Person.Phone;
            txtbAddress.Text = _Person.Address;
            txtbEmail.Text = _Person.Email;
            cbCountry.SelectedIndex = cbCountry.FindString(_Person.CountryInfo.CountryName);

            if (_Person.ImagePath != "") 
            {
                pbPersonImage.ImageLocation = _Person.ImagePath;
            }
            LLRemoveImage.Visible = (_Person.ImagePath != "");
        }

        private bool _HandlePersonImage()
        {
            if (_Person.ImagePath != pbPersonImage.ImageLocation)
            {
                if (_Person.ImagePath != "")
                {
                    try
                    {
                        File.Delete(_Person.ImagePath);
                    }
                    catch (IOException)
                    {
                        ///////
                    }
                }
                if (pbPersonImage.ImageLocation != null) 
                {
                    string SourceImageFile = pbPersonImage.ImageLocation.ToString();
                    if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {
                        pbPersonImage.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            return true;
        }



        //Form Events >>>>>>

        private void FrmAddUpdatePerson_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == EnMode.Update) 
            {
                _LoadData();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some Fields are Not Valid , Put the mouse over the red icon(s) To See the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!_HandlePersonImage()) 
            {
                return;
            }

            _Person.FirstName = txtbFirstname.Text.Trim();
            _Person.SecondName = txtbSecondName.Text.Trim();
            _Person.ThirdName = txtBThirdName.Text.Trim();
            _Person.LastName = txtbLastName.Text.Trim();
            _Person.NationalNo = txtBNational.Text.Trim();
            _Person.Email = txtbEmail.Text.Trim();
            _Person.Address = txtbAddress.Text.Trim();
            _Person.Phone = txtbPhone.Text.Trim();
            _Person.DateOfBirth = dtpDateOfBirth.Value;

            if (rbMale.Checked) 
            {
                _Person.Gendor = (short)EnGender.Male;
            }
            else
            {
                _Person.Gendor = (short)EnGender.Female;
            }

            int NationalityCountryID = clsCountry.Find(cbCountry.Text).CountryID;
            _Person.NationalityCountryID = NationalityCountryID;

            if (pbPersonImage.ImageLocation != null)
            {
                _Person.ImagePath = pbPersonImage.ImageLocation;
            }
            else
            {
                _Person.ImagePath = "";
            }

            if (_Person.Save())
            {
               lblPersonID.Text = _Person.PersonID.ToString();
                _Mode = EnMode.Update;
                lblTitle.Text = "Update Person";
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DataBack?.Invoke(this, _Person.PersonID);
            }
            else
            {
                MessageBox.Show("Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LLSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image File|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK) 
            {
                string SelectedFilePath = openFileDialog1.FileName;
                pbPersonImage.Load(SelectedFilePath);
                LLRemoveImage.Visible = true;
            }

        }

        private void LLRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = null;
            if (rbMale.Checked) 
            {
                pbPersonImage.Image = Resources.Male_512;
            }
            else
            {
                pbPersonImage.Image = Resources.Female_512;
            }
            LLRemoveImage.Visible = false;
        }

        private void rbMale_Click(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null) 
            {
                pbPersonImage.Image = Resources.Male_512;
            }
        }

        private void rbFemale_Click(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
            {
                pbPersonImage.Image = Resources.Female_512;
            }
        }

        private void ValidateEmptyTextbox(object sender, CancelEventArgs e)
        {
            TextBox temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(temp, "this Field Is Required");
            }
            else
            {
                errorProvider1.SetError(temp, null);
            }
        }

        private void txtBNational_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrEmpty(txtBNational.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtBNational, "This field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtBNational, null);
            }

            if (txtBNational.Text.Trim() != _Person.NationalNo && clsPerson.IsPersonExists(txtBNational.Text.Trim())) 
            {
                e.Cancel= true;
                errorProvider1.SetError(txtBNational, "National Number is used For another person");
            }
            else
            {
                errorProvider1.SetError(txtBNational, null);
            }
        }

        private void txtbEmail_Validating(object sender, CancelEventArgs e)
        {
            if (txtbEmail.Text.Trim() == "") 
            {
                return;
            }

            if (!clsValidation.ValidateEmail(txtbEmail.Text)) 
            {
                e.Cancel=true;
                errorProvider1.SetError(txtbEmail, "Invalid Email Address Format!");
            }
            else
            {
                errorProvider1.SetError(txtbEmail, null);
            }

        }       
    }
}
