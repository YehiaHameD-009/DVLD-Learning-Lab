using DVLD_Business_Tier;
using DVLD_SELF_Version.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace DVLD_SELF_Version.Tests.Controls
{
    public partial class CtrlScheduleTest : UserControl
    {
        public enum EnMode { Addnew = 0 , Update = 1};
        private EnMode _Mode = EnMode.Addnew;

        public enum EnCreationMode { FirstTimeSchedule = 0 , RetakeTestSchedule = 1};
        private EnCreationMode _CreationMode = EnCreationMode.FirstTimeSchedule;

        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        private int _LocalDrivingLicenseApplicationID = -1;

        private clsTestAppointment _TestAppointment;
        private int _TestAppointmentID = -1;

        private clsTestTypes.enTestType _TestTypeID = clsTestTypes.enTestType.VisionTest;
        public clsTestTypes.enTestType TestTypeID
        {
            get
            {
                return _TestTypeID;
            }
            set
            {
                _TestTypeID = value;
                switch(_TestTypeID)
                {
                    case clsTestTypes.enTestType.VisionTest:
                        {
                            gbTestType.Text = "Vision Test";
                            pbTestType.Image = Resources.Vision_Test_;                            
                            break;
                        }

                    case clsTestTypes.enTestType.WrittenTest:
                        {
                            gbTestType.Text = "WrittenTest";
                            pbTestType.Image = Resources.Written_Test_;                            
                            break;
                        }

                    case clsTestTypes.enTestType.StreetTest:
                        {
                            gbTestType.Text = "StreetTest";
                            pbTestType.Image = Resources.Street_Test_Driving_;                            
                            break;
                        }
                }
            }
        }

        public CtrlScheduleTest()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                AppID.Image = IconHelper.Load("Applications.svg", 20);
                Class.Image = IconHelper.Load("License_Classes.svg", 20);
                PersonName.Image = IconHelper.Load("Name.svg", 20);
                Trail.Image = IconHelper.Load("Test_Trails.svg", 20);
                Date.Image = IconHelper.Load("Date_of_Birth.svg", 20);
                Fees.Image = IconHelper.Load("Fees.svg", 20);
                RetakeFees.Image = IconHelper.Load("Fees.svg", 20);
                RetakID.Image = IconHelper.Load("Applications.svg", 20);
                TotalFees.Image = IconHelper.Load("Fees.svg", 20);
                btnSave.Image = IconHelper.Load("Save_Button.svg", 20);
            }
        }

        public void LoadInfo(int LocalDrivingLicenseApplicationID, int TestAppointmentID = -1)
        {
            // if there is no AppointmentID so we are in Addnew Mode
            if (TestAppointmentID == -1)
            {
                _Mode = EnMode.Addnew;
            }
            else
            {
                _Mode = EnMode.Update;
            }

            //am Loading the object First
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestAppointmentID = TestAppointmentID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByID(_LocalDrivingLicenseApplicationID);



            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error: No Local Driving License Application with ID = " + _LocalDrivingLicenseApplicationID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }
           
                

            if (_LocalDrivingLicenseApplication.DoesAttendTestType(_TestTypeID))
                _CreationMode = EnCreationMode.RetakeTestSchedule;
            else
                _CreationMode = EnCreationMode.FirstTimeSchedule;


            if (_CreationMode == EnCreationMode.RetakeTestSchedule) 
            {
                lblRetakeTestFees.Text = clsApplicationType.FindApplicationTypeByID((int)clsApplication.EnApplicationType.RetakeTest).ApplicationTypeFees.ToString();
                gbRetakeTestInfo.Enabled = true;
                lblTestTypeTitle.Text = "Schedule Retake Test";
                lblRetakeTestAppID.Text = "0";
            }
            else
            {
                gbRetakeTestInfo.Enabled = false;
                lblTestTypeTitle.Text = "schedule Test";
                lblRetakeTestFees.Text = "0";
                lblRetakeTestAppID.Text = "N/A";
            }
            lblID.Text = _LocalDrivingLicenseApplication.ApplicationID.ToString();
            lblClass.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.ClassName;
            lblName.Text = _LocalDrivingLicenseApplication.ApplicantFullName;
            lblTrail.Text = _LocalDrivingLicenseApplication.TotalTrialsPerTest(_TestTypeID).ToString();


            if (_Mode == EnMode.Addnew)
            {
                lblTestFees.Text = clsTestTypes.Find(_TestTypeID).TestTypeFees.ToString();
                dtpTestDate.MinDate = DateTime.Now;
                lblRetakeTestAppID.Text = "N/A";

                _TestAppointment = new clsTestAppointment();
            }
            else
            {
                if (!_LoadTestAppointmentData())
                {
                    return;
                }
            }

            lblTotalFees.Text = (Convert.ToSingle(lblTestFees.Text) + Convert.ToSingle(lblRetakeTestFees.Text)).ToString();

            if (!_HandleActiveTestAppointmentConstraint())
            {
                return;
            }

            if (!_HandleAppointmentLockedConstraint())
            {
                return;
            }

            if (!_HandlePreviousTestConstraint())
            {
                return;
            }
        }

        private bool _LoadTestAppointmentData()
        {
            _TestAppointment = clsTestAppointment.Find(_TestAppointmentID);

            if (_TestAppointment == null)
            {
                MessageBox.Show("Error: No Appointment with ID = " + _TestAppointmentID.ToString(),
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return false;
            }
            lblTestFees.Text = _TestAppointment.PaidFees.ToString();
            if (DateTime.Compare(DateTime.Now, _TestAppointment.AppointmentDate) < 0) 
            {
                dtpTestDate.MinDate = DateTime.Now;
            }
            else
            {
                dtpTestDate.MinDate = _TestAppointment.AppointmentDate;
            }

            dtpTestDate.Value = _TestAppointment.AppointmentDate;

            if (_TestAppointment.RetakeTestApplicationID == -1) 
            {
                lblRetakeTestFees.Text = "0";
                lblRetakeTestAppID.Text = "N/A";
            }
            else
            {
                gbRetakeTestInfo.Enabled = true;
                lblRetakeTestFees.Text = _TestAppointment.RetakeTestApplicationInfo.PaidFees.ToString();
                lblRetakeTestAppID.Text = _TestAppointment.RetakeTestApplicationID.ToString();
                lblTestTypeTitle.Text = "Schedule Retake Test";
            }
            return true;
        }

        private bool _HandleActiveTestAppointmentConstraint()
        {
            if (_Mode == EnMode.Addnew && clsLocalDrivingLicenseApplication.IsThereAnActiveScheduledTest(_LocalDrivingLicenseApplicationID,_TestTypeID))
            {
                lblRule.Text = "There is an active appointment for this test";
                btnSave.Enabled = false;
                dtpTestDate.Enabled = false;
                return false;
            }

            return true;
        }

        private bool _HandleAppointmentLockedConstraint()
        {
            if (_TestAppointment.IsLocked) 
            {
                lblRule.Visible = true;
                lblRule.Text = "The Appointment is Done and Locked";
                btnSave.Enabled = false;
                dtpTestDate.Enabled = false;
                return false;
            }
            else
            {
                lblRule.Visible = false;
            }

            return true;
        }

        private bool _HandlePreviousTestConstraint()
        {
            switch(_TestTypeID)
            {
                case clsTestTypes.enTestType.VisionTest:
                    lblRule.Visible = false;
                    return true;

                case clsTestTypes.enTestType.WrittenTest:
                    if (!_LocalDrivingLicenseApplication.DoesPassTestType(clsTestTypes.enTestType.VisionTest))
                    {
                        lblRule.Visible = true;
                        lblRule.Text = "Cannot Schedule written, Vision Test should be passed first";
                        btnSave.Enabled = false;
                        dtpTestDate.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblRule.Visible = false;
                        btnSave.Enabled = true; // in success cases we prefer not to use this because we canceled the previous constraint
                        dtpTestDate.Enabled = true;
                    }
                    return true;

                case clsTestTypes.enTestType.StreetTest:
                    if (!_LocalDrivingLicenseApplication.DoesPassTestType(clsTestTypes.enTestType.WrittenTest))
                    {
                        lblRule.Visible = true;
                        lblRule.Text = "Cannot Schedule street, written Test should be passed first";
                        btnSave.Enabled = false;
                        dtpTestDate.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblRule.Visible = false;
                        btnSave.Enabled = true;
                        dtpTestDate.Enabled = true;
                    }
                    return true;

            }

            return true;
        }


        private bool _HandleRetakeApplication()
        {
            if (_Mode == EnMode.Addnew && _CreationMode == EnCreationMode.RetakeTestSchedule ) 
            {
                clsApplication Application = new clsApplication();

                Application.ApplicantPersonID = _LocalDrivingLicenseApplication.ApplicantPersonID;
                Application.ApplicationDate = DateTime.Now;
                Application.ApplicationTypeID =(int)clsApplication.EnApplicationType.RetakeTest;
                Application.ApplicationStatus = clsApplication.EnApplicationStatus.Completed;
                Application.LastStatusDate = DateTime.Now;
                Application.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                Application.PaidFees = clsApplicationType.FindApplicationTypeByID((int)clsApplication.EnApplicationType.RetakeTest).ApplicationTypeFees;

                if (!Application.Save()) 
                {
                    _TestAppointment.RetakeTestApplicationID = -1;
                    MessageBox.Show("application creation Faild", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                _TestAppointment.RetakeTestApplicationID = Application.ApplicationID;
            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandleRetakeApplication()) 
            {
                return;
            }

            _TestAppointment.TestTypeID = _TestTypeID;
            _TestAppointment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;
            _TestAppointment.AppointmentDate = dtpTestDate.Value;
            _TestAppointment.PaidFees = Convert.ToSingle(lblTestFees.Text);
            _TestAppointment.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (_TestAppointment.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _Mode = EnMode.Update;
                _TestAppointmentID = _TestAppointment.TestAppointmentID;
                lblTestTypeTitle.Text = "Edit Test Appointment";
            }
            else
            {
                MessageBox.Show("Data Isn't Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
