using System;
using System.Data;
using DVLD.Business;
using DVLD_DataAccess_Tier;

namespace DVLD_Business_Tier
{
    public class clsLocalDrivingLicenseApplication : clsApplication
    {
        public enum EnMode { AddNew = 1, Update = 2 };
        public EnMode Mode = EnMode.AddNew;


        public int LocalDrivingLicenseApplicationID { get; set; }

        public int LicenseClassID { get; set; }

        public string PersonFullName
        {
            get
            {
                return clsPerson.Find(ApplicantPersonID).FullName;
            }
        }

        public clsLocalDrivingLicenseApplication()//:base()
        {
            this.LocalDrivingLicenseApplicationID = -1;
            this.LicenseClassID = -1;

            Mode = EnMode.AddNew;
        }

        private clsLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID, int LicenseClassID, int ApplicationID, int ApplicantPersonID,
                                                 DateTime ApplicationDate, int ApplicationTypeID, EnApplicationStatus ApplicationStatus,
                                                 DateTime LaststatusDate, float PaidFees, int CreatedByUserID)
        {
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this.LicenseClassID = LicenseClassID;
            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = (int)ApplicationTypeID;
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LaststatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;

            Mode = EnMode.Update;
        }

        public static clsLocalDrivingLicenseApplication FindByID(int LocalDrivingLicenseApplicationID)
        {
            int ApplicationID = -1, LicenseClassID = -1;
            bool isFound = clsLocalDrivingLicenseApplicationData.GetLocalDrivingLicenseApplicationInfoByID(LocalDrivingLicenseApplicationID,
                                                                         ref LicenseClassID, ref ApplicationID);

            if (isFound)
            {
                clsApplication Application = clsApplication.FindBaseApplication(ApplicationID);
                return new clsLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID, LicenseClassID, Application.ApplicationID,
                                                             Application.ApplicantPersonID, Application.ApplicationDate,
                                                             Application.ApplicationTypeID, (EnApplicationStatus)Application.ApplicationStatus,
                                                             Application.LastStatusDate, Application.PaidFees,
                                                             Application.CreatedByUserID);
            }
            else
            {
                return null;
            }
        }

        public static clsLocalDrivingLicenseApplication FindByApplicationID(int ApplicationID)
        {
            int LocalDrivingLicenseApplicationID = -1, LicenseClassID = -1;

            bool isFound = clsLocalDrivingLicenseApplicationData.GetLocalDrivingLicenseApplicationInfoByApplicationID
                                                                 (ref LocalDrivingLicenseApplicationID, ref LicenseClassID,
                                                                   ApplicationID);
            if (isFound)
            {
                clsApplication Application = clsApplication.FindBaseApplication(ApplicationID);
                return new clsLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID, LicenseClassID, Application.ApplicationID,
                                                             Application.ApplicantPersonID, Application.ApplicationDate,
                                                             Application.ApplicationTypeID, (EnApplicationStatus)Application.ApplicationStatus,
                                                             Application.LastStatusDate, Application.PaidFees,
                                                             Application.CreatedByUserID);
            }
            else
            {
                return null;
            }

        }

        private bool _AddNewLocalDrivingLicenseApplication()
        {
            this.LocalDrivingLicenseApplicationID =
                clsLocalDrivingLicenseApplicationData.AddNewLocalDrivingLicenseApplication(
                    this.ApplicationID, this.LicenseClassID);
            return (this.LocalDrivingLicenseApplicationID != -1);
        }

        private bool _UpdateLocalDrivingLicenseApplication()
        {
            return clsLocalDrivingLicenseApplicationData.UpdateLocalDrivingLicenseApplication(
                this.LocalDrivingLicenseApplicationID, this.ApplicationID, this.LicenseClassID);
        }
        public bool Save()
        {
            base.Mode = (clsApplication.EnMode)Mode;

            if (!base.Save())
            {
                return false;
            }

            switch(Mode)
            {
                case EnMode.AddNew:
                    if (_AddNewLocalDrivingLicenseApplication()) 
                    {
                        Mode = EnMode.Update;
                        return true;                        
                    }
                    else
                    {
                        return false;
                    }
                    case EnMode.Update:
                    return _UpdateLocalDrivingLicenseApplication();
            }
            return false;
        }

        public static DataTable GetAllLocalDrivingLicenseApplication()
        {
            return clsLocalDrivingLicenseApplicationData.GetAllLocalDrivingLicenseApplications();
        }

        public bool Delete()
        {
            bool IsLocalDrivingLicenseApplicationDeleted = false;
            bool IsBaseApplicationDeleted = false;

            IsLocalDrivingLicenseApplicationDeleted = clsLocalDrivingLicenseApplicationData.DeleteLocalDrivingLicenseApplication
                                                                             (this.LocalDrivingLicenseApplicationID);
            if(!IsLocalDrivingLicenseApplicationDeleted)
                return false;
            IsBaseApplicationDeleted = base.DeleteApplication();

            return IsBaseApplicationDeleted;
        }

    }
}
