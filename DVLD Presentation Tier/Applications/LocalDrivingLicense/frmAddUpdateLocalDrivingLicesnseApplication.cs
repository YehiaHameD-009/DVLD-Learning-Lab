using DVLD_Business_Tier;
using DVLD_SELF_Version.Global;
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
    public partial class frmAddUpdateLocalDrivingLicesnseApplication : Form
    {
        //First: I will create an enum to determine the mode of the form,
        //whether it is in AddNew mode or Update mode
        public enum EnMode { AddNew = 0, Update = 1 };
        public EnMode _Mode;

        //Second: I will create a variable to hold the LocalDrivingLicenseApplicationID
        private int _LocalDrivingLicenseApplicationID = -1;

        //Third: I will create a variable to hold the selected person ID
        private int _SelectedPersonID = -1;

        //Fourth: I will create a variable to hold the LocalDrivingLicenseApplication object
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;


        public frmAddUpdateLocalDrivingLicesnseApplication()
        {
            //This constructor is used when the form is opened in AddNew mode
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                btnClose.Image = IconHelper.Load("Close_Button.svg", 20);
                btnNxt.Image = IconHelper.Load("Next_Button.svg", 20); 
                btnSave.Image = IconHelper.Load("Save_Button.svg", 20);
                ApplicationID.Image = IconHelper.Load("Applications.svg", 20);
                AppDate.Image = IconHelper.Load("Date_of_Birth.svg", 20);
                Classes.Image = IconHelper.Load("License_Classes.svg", 20);
                Fees.Image = IconHelper.Load("Fees.svg", 20);
                Creator.Image = IconHelper.Load("Person_ID.svg", 20);
            }

                _Mode = EnMode.AddNew;
        }

        public frmAddUpdateLocalDrivingLicesnseApplication(int LocalDrivingLicenseApplicationID)
        {
            //This constructor is used when the form is opened in Update mode
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                btnClose.Image = IconHelper.Load("Close_Button.svg", 20);
                btnNxt.Image = IconHelper.Load("Next_Button.svg", 20);
                btnSave.Image = IconHelper.Load("Save_Button.svg", 20);
                ApplicationID.Image = IconHelper.Load("Applications.svg", 20);
                AppDate.Image = IconHelper.Load("Date_of_Birth.svg", 20);
                Classes.Image = IconHelper.Load("License_Classes.svg", 20);
                Fees.Image = IconHelper.Load("Fees.svg", 20);
                Creator.Image = IconHelper.Load("Person_ID.svg", 20);
            }

            _Mode = EnMode.Update;
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
        }

        private void _FillLicenseClassesInComboBox()
        {
            DataTable dtLicenseClasses = clsLicenseClass.GetAllLicenseClasses();

            foreach (DataRow row in dtLicenseClasses.Rows)
            {
                cbLicenseClasses.Items.Add(row["ClassName"]);
            }
        }

        private void _ResetDefaultValues()
        {           

            _FillLicenseClassesInComboBox();

            if (_Mode == EnMode.AddNew) 
            {
                lblTitle.Text = "New Local Driving License Application"; //Set the title label to indicate a new application
                this.Text = "New Local Driving License Application";

                _LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplication(); //Create a new instance of the LocalDrivingLicenseApplication class

                ctrlPersonCardWithFilter1.FilterFocus(); //Set focus to the person card control to select a person

                tpApplicationInfo.Enabled = false; //Disable the Application Info tab until a person is selected

                cbLicenseClasses.SelectedIndex = 2; //Default to Class C
                lblApplicationDate.Text = DateTime.Now.ToString("dd/MM/yyyy"); //Set the application date to today
                lblApplicationFees.Text = clsApplicationType.FindApplicationTypeByID //Get the application fees for New Driving License
                ((int)clsApplication.EnApplicationType.NewDrivingLicense).ApplicationTypeFees.ToString();
                lblCreatedBy.Text = clsGlobal.CurrentUser.UserName; //Set the created by label to the current user
            }
            else
            {
                lblTitle.Text = "Update Local Driving License Application"; //Set the title label to indicate an update
                this.Text = "Update Local Driving License Application";

                tpApplicationInfo.Enabled = true; //Enable the Application Info tab
                btnSave.Enabled = true; //Enable the Save button

            }
        }

        private void _LoadData()
        {
            ctrlPersonCardWithFilter1.FilterEnabled = false; //Disable the person card filter to prevent changing the person

            _LocalDrivingLicenseApplication = // Load the LocalDrivingLicenseApplication object from the database using the provided ID
            clsLocalDrivingLicenseApplication.FindByID(_LocalDrivingLicenseApplicationID);

            if(_LocalDrivingLicenseApplication == null) //If the application is not found, show a message and close the form
            {
                MessageBox.Show("No Application with ID = " + _LocalDrivingLicenseApplicationID, "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }

            //Fill the form controls with the data from the LocalDrivingLicenseApplication object
            ctrlPersonCardWithFilter1.LoadPersonInfo(_LocalDrivingLicenseApplication.ApplicantPersonID);
            lblApplicationID.Text = _LocalDrivingLicenseApplication.ApplicationID.ToString();
            lblApplicationDate.Text = clsFormat.DateToShort(_LocalDrivingLicenseApplication.ApplicationDate);
            cbLicenseClasses.SelectedIndex = cbLicenseClasses.FindString(clsLicenseClass.Find(_LocalDrivingLicenseApplication.LicenseClassID).ClassName);
            lblApplicationFees.Text = _LocalDrivingLicenseApplication.PaidFees.ToString();
            lblCreatedBy.Text = clsUser.FindByUserID(_LocalDrivingLicenseApplication.CreatedByUserID).UserName;

        }

        private void frmAddUpdateLocalDrivingLicesnseApplication_Load(object sender, EventArgs e)
        {
            
            _ResetDefaultValues();
            if (_Mode == EnMode.Update) 
            {
                _LoadData();
            }
        }

        private void DataBackEvent(object sender, int PersonID)
        {
            _SelectedPersonID = PersonID;
            ctrlPersonCardWithFilter1.LoadPersonInfo(PersonID);
        }

        private void ctrlPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            _SelectedPersonID = obj;
        }

        private void btnNxt_Click(object sender, EventArgs e)
        {
            if (_Mode == EnMode.Update)
            {
                btnSave.Enabled = true; //Enable the Save button in Update mode
                tpApplicationInfo.Enabled = true; //Enable the Application Info tab in Update mode
                tcApplicationinfo.SelectedTab = tcApplicationinfo.TabPages["tpApplicationInfo"];
                //Switch to the Application Info tab in Update mode

                return;
                //In Update mode,
                //we don't need to check if a person has been selected,
                //as the person is already associated with the application
            }

            //In AddNew mode, check if a person has been selected before proceeding
            if (ctrlPersonCardWithFilter1.PersonID != -1) 
            {
                btnSave.Enabled = true; 
                tpApplicationInfo.Enabled = true; 
                tcApplicationinfo.SelectedTab = tcApplicationinfo.TabPages["tpApplicationInfo"];
            }
            else
            {
                MessageBox.Show("Please Select a Person", "Choose Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlPersonCardWithFilter1.FilterFocus();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int LicenseClassID = clsLicenseClass.Find(cbLicenseClasses.Text).LicenseClassID;
            int ActiveApplicationID = clsApplication.GetActiveApplicationIDForLicenseClass(ctrlPersonCardWithFilter1.PersonID, clsApplication.EnApplicationType.NewDrivingLicense,LicenseClassID);
            if (ActiveApplicationID != -1)
            {
                MessageBox.Show("Choose another License Class, " +
                    "the selected Person Already have an active application for the selected class with ID = " + ActiveApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClasses.Focus();
                return;
            }

            if (clsLicense.IsLicenseExistByPersonID(ctrlPersonCardWithFilter1.PersonID, LicenseClassID))
            {
                MessageBox.Show("Person already have a license with the same applied driving class," +
                    " Choose diffrent driving class", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LocalDrivingLicenseApplication.ApplicantPersonID = ctrlPersonCardWithFilter1.PersonID;
            _LocalDrivingLicenseApplication.ApplicationDate = DateTime.Now;
            _LocalDrivingLicenseApplication.LicenseClassID = LicenseClassID;
            _LocalDrivingLicenseApplication.ApplicationStatus = clsApplication.EnApplicationStatus.New;
            _LocalDrivingLicenseApplication.LastStatusDate = DateTime.Now;
            _LocalDrivingLicenseApplication.PaidFees = Convert.ToSingle(lblApplicationFees.Text);
            _LocalDrivingLicenseApplication.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            _LocalDrivingLicenseApplication.ApplicationTypeID = 1; //New Driving License Application Type

            if (_LocalDrivingLicenseApplication.Save()) 
            {
                lblApplicationID.Text = _LocalDrivingLicenseApplication.ApplicationID.ToString();
                _Mode = EnMode.Update; //Switch to Update mode after saving
                lblTitle.Text = "Update Local Driving License Application"; //Update the title label
                this.Text = "Update Local Driving License Application";

                MessageBox.Show("Application Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error Saving Application", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void frmAddUpdateLocalDrivingLicesnseApplication_Activated(object sender, EventArgs e)
        {
            ctrlPersonCardWithFilter1.FilterFocus();
        }
    }
}
