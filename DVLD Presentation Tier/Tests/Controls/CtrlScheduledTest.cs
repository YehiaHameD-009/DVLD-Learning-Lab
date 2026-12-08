using DVLD_Business_Tier;
using DVLD_SELF_Version.Global;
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

namespace DVLD_SELF_Version.Tests.Controls
{
    public partial class CtrlScheduledTest : UserControl
    {
        private clsTestTypes.enTestType _TestType;
        public clsTestTypes.enTestType TestType
        {
            get
            {
                return _TestType;
            }
            set
            {
                _TestType = value;
                switch(_TestType)
                {
                    case clsTestTypes.enTestType.VisionTest:
                        {
                            gbTestType.Text = "Vision Test";
                            pbTestType.Image = Resources.Vision_Test_;
                            break;
                        }

                    case clsTestTypes.enTestType.WrittenTest:
                        {
                            gbTestType.Text = "Written Test";
                            pbTestType.Image = Resources.Written_Test_;
                            break;
                        }

                    case clsTestTypes.enTestType.StreetTest:
                        {
                            gbTestType.Text = "Street Test";
                            pbTestType.Image = Resources.Street_Test_Driving_;
                            break;
                        }
                }
            }
        }

        private clsTestAppointment _TestAppointment;

        private int _TestAppointmentID = -1;
        public int TestAppointmentID
        {
            get
            {
                return _TestAppointmentID;
            }
        }

        private int _TestID = -1;
        public int TestID
        {
            get
            {
                return _TestID;
            }
        }

        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        private int _LocalDrivingLicenseApplicationID = -1;


        public CtrlScheduledTest()
        {
            InitializeComponent();
            AppID.Image = IconHelper.Load("Applications.svg", 25);
            Class.Image = IconHelper.Load("License_Classes.svg", 25);
            PersonName.Image = IconHelper.Load("Name.svg", 25);
            Trail.Image = IconHelper.Load("Test_Trails.svg", 25);
            Date.Image = IconHelper.Load("Date_of_Birth.svg", 25);
            Fees.Image = IconHelper.Load("Fees.svg", 25);
            Attendence.Image = IconHelper.Load("Test_Trails.svg", 25);
        }

        public void LoadInfo(int TestAppointmentID)
        {
            _TestAppointmentID = TestAppointmentID;
            _TestAppointment = clsTestAppointment.Find(_TestAppointmentID);

            if (_TestAppointment == null) 
            {
                MessageBox.Show("Error: No Appointment ID = " + _TestAppointmentID.ToString(),
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _TestID = _TestAppointment.TestID;

            _LocalDrivingLicenseApplicationID = _TestAppointment.LocalDrivingLicenseApplicationID;

            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByID(_LocalDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplication == null) 
            {
                MessageBox.Show("Error: No Local Driving License Application with ID = " + _LocalDrivingLicenseApplicationID.ToString(),
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblClass.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.ClassName;
            lblName.Text = _LocalDrivingLicenseApplication.ApplicantFullName;
            lblTrail.Text = _LocalDrivingLicenseApplication.TotalTrialsPerTest(_TestType).ToString();
            lblDate.Text = clsFormat.DateToShort(_TestAppointment.AppointmentDate);
            lblTestFees.Text = _TestAppointment.PaidFees.ToString();
            lblTestAtt.Text = (_TestAppointment.TestID == -1) ? "Not Taken Yet" : _TestAppointment.TestID.ToString();
        }
    }
}
