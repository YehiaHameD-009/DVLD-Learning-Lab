using System;
using System.Collections.Generic;
using DVLD_DataAccess_Tier;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using System.Data;

namespace DVLD_Business_Tier
{
    public class clsTestAppointment
    {
        public enum enMode
        {
            AddNew = 0,
            Update = 1
        }
        public enMode Mode = enMode.AddNew;
        public int TestAppointmentID { get; set; }
        public clsTestTypes.enTestType TestTypeID { get; set; }         
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public float PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }

        public int RetakeTestApplicationID {  get; set; }
        public clsApplication RetakeTestApplicationInfo { get; set; }

        public int TestID
        {
            get { return _GetTestID(); }
        }

        public clsTestAppointment ()
        {
            this.TestAppointmentID = -1;
            this.TestTypeID = clsTestTypes.enTestType.VisionTest;            
            this.AppointmentDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;           
            this.RetakeTestApplicationID = -1;//null

            Mode = enMode.AddNew;
        }

        public clsTestAppointment(int TestAppointmentID, clsTestTypes.enTestType TestTypeID, int LocalDrivingLicenseApplicationID,
                                  DateTime AppointmentDate, float PaidFees, int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID)
        {
            this.TestAppointmentID= TestAppointmentID;
            this.TestTypeID= TestTypeID;
            this.LocalDrivingLicenseApplicationID= LocalDrivingLicenseApplicationID;
            this.AppointmentDate= AppointmentDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsLocked = IsLocked;
            this.RetakeTestApplicationID= RetakeTestApplicationID;
            //if (RetakeTestApplicationID != null)
            //{
            //    RetakeTestApplicationInfo =
            //        clsApplication.FindBaseApplication(RetakeTestApplicationID.Value);
            //}
            this.RetakeTestApplicationInfo = clsApplication.FindBaseApplication(RetakeTestApplicationID);

            Mode = enMode.Update;
        }


        private bool _AddNewTestAppointment()
        {
            this.TestAppointmentID = clsTestAppointmentData.AddNewTestAppointment((int)this.TestTypeID, this.LocalDrivingLicenseApplicationID,
                                                                                  this.AppointmentDate, this.PaidFees, this.CreatedByUserID,
                                                                                  this.IsLocked, this.RetakeTestApplicationID);
            return (this.TestAppointmentID != -1);
        }

        private bool _UpdateTestAppointment()
        {
            return clsTestAppointmentData.UpdateTestAppointment(this.TestAppointmentID, (int)this.TestTypeID, this.LocalDrivingLicenseApplicationID,
                                                                this.AppointmentDate, this.PaidFees, this.CreatedByUserID,
                                                                this.IsLocked, this.RetakeTestApplicationID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTestAppointment())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateTestAppointment();
            }

            return false;

            //more addvanced solution
            // to reduce nesting 

            //if (!_AddNewTestAppointment())
            //    return false;

            //Mode = enMode.Update;
            //return true;
        }

        public static clsTestAppointment Find(int TestAppointmentID)
        {
            int TestTypeID = -1, LocalDrivingLicenseApplicationID = -1;
            DateTime AppointmentDate = DateTime.Now;
            float PaidFees = 0;
            int CreatedByUserID = -1;
            bool IsLocked = false;
            int RetakeTestApplicationID = -1;


            bool isFound = clsTestAppointmentData.GetTestAppointmentInfoByID(TestAppointmentID, ref TestTypeID,
                                                                             ref LocalDrivingLicenseApplicationID,
                                                                             ref AppointmentDate, ref PaidFees,
                                                                             ref CreatedByUserID, ref IsLocked,
                                                                             ref RetakeTestApplicationID);
            if (isFound)
            {
                return new clsTestAppointment(TestAppointmentID, (clsTestTypes.enTestType)TestTypeID, 
                                              LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees,
                                              CreatedByUserID, IsLocked, RetakeTestApplicationID);
            }
            else
            {
                return null;
            }

            // more optimized 
            //if (!isFound)
            //    return null;

            //return new clsTestAppointment(...);
        }

        public static clsTestAppointment GetLastTestAppointment(clsTestTypes.enTestType TestTypeID, 
                                                                int LocalDrivingLicenseApplicationID)
        {
            int TestAppointmentID = -1;
            DateTime AppointmentDate = DateTime.Now;
            float PaidFees = 0;
            int CreatedByUserID = -1;
            bool IsLocked = false;
            int RetakeTestApplicationID = -1;

            bool isFound = clsTestAppointmentData.GetLastTestAppointment(ref TestAppointmentID, (int)TestTypeID,
                                                                         LocalDrivingLicenseApplicationID,
                                                                         ref AppointmentDate, ref PaidFees,
                                                                         ref CreatedByUserID, ref IsLocked,
                                                                         ref RetakeTestApplicationID);

            if (isFound)
            {
                return new clsTestAppointment(TestAppointmentID, (clsTestTypes.enTestType)TestTypeID,
                                              LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees,
                                              CreatedByUserID, IsLocked, RetakeTestApplicationID);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllTestAppointments()
        {
            return clsTestAppointmentData.GetAllTestAppointments();
        }

        public DataTable GetApplicationTestAppointmentsPerTestType(clsTestTypes.enTestType TestTypeID)
                                                                                        
        {
            return clsTestAppointmentData.GetApplicationTestAppointmentsPerTestType((int)TestTypeID,
                                                                                    this.LocalDrivingLicenseApplicationID);
        }

        public static DataTable GetApplicationTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationID, clsTestTypes.enTestType TestTypeID)
        {
            return clsTestAppointmentData.GetApplicationTestAppointmentsPerTestType((int)TestTypeID, LocalDrivingLicenseApplicationID);

        }

        private int _GetTestID()
        {
            return clsTestAppointmentData.GetTestID(TestAppointmentID);
        }

    }
}
