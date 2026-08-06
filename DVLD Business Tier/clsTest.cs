using System;
using System.Data;
using DVLD_DataAccess_Tier;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business_Tier
{
    public class clsTest
    {
        enum EnMode { AddNew = 0, Update = 1 };
        EnMode Mode = EnMode.AddNew;
        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public clsTestAppointment TestAppointmentInfo { get; set; }
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }


        public clsTest()
        {
            this.TestID = -1;
            this.TestAppointmentID = -1;            
            this.TestResult = false;
            this.Notes = "";
            this.CreatedByUserID = -1;

            Mode = EnMode.AddNew;
        }

        public clsTest(int TestID, int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            this.TestID = TestID;
            this.TestAppointmentID = TestAppointmentID;
            this.TestAppointmentInfo = clsTestAppointment.Find(TestAppointmentID);
            this.TestResult = TestResult;
            this.Notes = Notes;
            this.CreatedByUserID = CreatedByUserID;

            Mode = EnMode.Update;
        }


        private bool _AddNewTest()
        {
            this.TestID = clsTestData.AddNewTest(this.TestAppointmentID, this.TestResult, this.Notes, 
                                                 this.CreatedByUserID);
            return (this.TestID != -1);
        }

        private bool _UpdateTest()
        {
            return clsTestData.UpdateTest(this.TestID,this.TestAppointmentID,this.TestResult,
                                          this.Notes, this.CreatedByUserID);    
        }

        public bool Save()
        {
            switch(Mode)
            {
                case EnMode.AddNew:
                    if (_AddNewTest())
                    {
                        Mode = EnMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                    case EnMode.Update:
                    return _UpdateTest();
            }
            return false;
        }

        public static clsTest Find(int testID)
        {
            int TestAppointmentID = -1;
            bool TestResult = false;
            string Notes = "";
            int CreatedByUserID = -1;

            bool isFound = clsTestData.GetTestInfoByID(testID, ref TestAppointmentID, ref TestResult, ref Notes,
                                                       ref CreatedByUserID);

            if (isFound)
            {
                return new clsTest(testID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllTests()
        {
            return clsTestData.GetAllTests();
        }

        public static clsTest FindLastTestByPersonIDandLicenseClassID(int PersonID, int LicenseClassID, int TestTypeID)
        {
            int TestID = -1, TestAppointmentID = -1;
            bool TestResult = false;
            string Notes = "";
            int CreatedByUserID = -1;

            bool isFound = clsTestData.GetLastTestByPersonIDandLicenseClassID(PersonID, LicenseClassID, TestTypeID,
                                                                              ref TestID, ref TestAppointmentID,
                                                                              ref TestResult, ref Notes,
                                                                              ref CreatedByUserID);
            if (isFound)
            {
                return new clsTest(TestID,TestAppointmentID,TestResult,Notes,CreatedByUserID);
            }
            else
            {
                return null ;
            }
        }

        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
            return clsTestData.GetPassedTestCount(LocalDrivingLicenseApplicationID);
        }

        public static bool IsAllTestsPassed(int LocalDrivingLicenseApplicationID)
        {
            return (GetPassedTestCount(LocalDrivingLicenseApplicationID) == 3);
        }
    }
}
