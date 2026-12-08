using DVLD_DataAccess_Tier;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static DVLD_Business_Tier.clsLicense;

namespace DVLD_Business_Tier
{
    public class clsLicense
    {
        public enum EnMode { AddNew = 1, Update=2 };
        EnMode Mode = EnMode.AddNew;
        public enum EnIssueReason { FirstTime = 1, Renew = 2, Damaged = 3, Lost = 4 };
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public clsDriver DriverInfo;
        public int LicenseClass {  get; set; }
        public clsLicenseClass LicenseClassInfo;
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public float PaidFees { get; set; }
        public bool IsActive { get; set; }
        public clsDetainedLicense DetainedLicenseInfo { get; set; }
        public EnIssueReason IssueReason { get; set; }
        public string IssueReasonText
        {
            get
            {
                return GetIssueReasonText(this.IssueReason);
            }
        }
        public int CreatedByUserID { get; set; }
        public bool IsDetained
        {
            get {return clsDetainedLicense.IsLicenseDetained(this.LicenseID); }
        }

        public clsLicense()
        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClass = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Notes = "";
            this.PaidFees = 0;
            this.IsActive = true;
            this.IssueReason = EnIssueReason.FirstTime;
            this.CreatedByUserID = -1;

            Mode = EnMode.AddNew;
        }

        public clsLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClass, DateTime IssueDate,
                          DateTime ExpirationDate, string Notes, float PaidFees, bool IsActive, EnIssueReason IssueReason, 
                          int CreatedByUserID)
        {
            this.LicenseID = LicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.LicenseClass = LicenseClass;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.Notes = Notes;
            this.PaidFees = PaidFees;
            this.IsActive = IsActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID = CreatedByUserID;

            this.DriverInfo = clsDriver.FindByDriverID(this.DriverID);
            this.LicenseClassInfo = clsLicenseClass.Find(this.LicenseClass);
            this.DetainedLicenseInfo = clsDetainedLicense.FindByLicenseID(this.LicenseID);

            Mode = EnMode.Update;
        }

        public static clsLicense Find(int LicenseID)
        {
            int ApplicationID = -1, DriverID = -1,  LicenseClass = -1;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
            string Notes = "";
            float PaidFees = 0;
            bool IsActive = true; 
            int CreatedByUserID = 1;
            byte IssueReason = 1;

            bool isFound = clsLicenseData.GetLicenseInfoByID(LicenseID, ref ApplicationID, ref DriverID,
                                                             ref LicenseClass, ref IssueDate, ref ExpirationDate,
                                                             ref Notes, ref PaidFees, ref IsActive,
                                                             ref IssueReason, ref CreatedByUserID);
            if (isFound)
            {
                return new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClass, IssueDate,
                                      ExpirationDate, Notes, PaidFees, IsActive, (EnIssueReason) IssueReason, 
                                      CreatedByUserID);                
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewLicense()
        {
            this.LicenseID = clsLicenseData.AddNewLicense(this.ApplicationID, this.DriverID, this.LicenseClass,
                                                           this.IssueDate, this.ExpirationDate, this.Notes,
                                                           this.PaidFees, this.IsActive, (byte)this.IssueReason,
                                                           this.CreatedByUserID);

            return (this.LicenseID != -1);
        }

        private bool _UpdateLicense()
        {             
            return clsLicenseData.UpdateLicense( this.LicenseID, this.ApplicationID, this.DriverID, this.LicenseClass,
                                                this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees,
                                                this.IsActive, (byte)this.IssueReason, this.CreatedByUserID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case EnMode.AddNew:
                    if (_AddNewLicense())
                    {
                        Mode = EnMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case EnMode.Update:
                    return _UpdateLicense();
            }

            return false;
        }

        public static DataTable GetAllLicenses()
        {
            return clsLicenseData.GetAllLicenses();
        }

        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClass)
        {
            return clsLicenseData.GetActiveLicenseIDByPersonID(PersonID, LicenseClass);
        }

        public static bool IsLicenseExistByPersonID(int PersonID , int LicenseClass)
        {
            return (GetActiveLicenseIDByPersonID(PersonID, LicenseClass) != -1);
        }

        public static DataTable GetAllDriverLicenses(int DriverID)
        {
            return clsLicenseData.GetAllDriverLicenses(DriverID);
        }

        public bool DeactivateCurrentLicense()
        {
            return (clsLicenseData.DeactivateLicense(this.LicenseID));
        }

        public bool IsLicenseExpired()
        {
            return (this.ExpirationDate < DateTime.Now);
        }
        public static string GetIssueReasonText(EnIssueReason IssueReason)
        {
            switch (IssueReason)
            {
                case EnIssueReason.FirstTime:
                    return "FirstTime";
                case EnIssueReason.Renew:
                    return "Renew";
                case EnIssueReason.Damaged:
                    return "ReplacementForDamaged";
                case EnIssueReason.Lost:
                    return "ReplacementForLost";
                default:
                    return "FirstTime";
            }
        }

        public clsLicense RenewLicense(string Notes , int CreatedByUserID)
        {
            clsApplication Application = new clsApplication();

            Application.ApplicantPersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplication.EnApplicationType.RenewDrivingLicense;
            Application.ApplicationStatus = clsApplication.EnApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationType.
                FindApplicationTypeByID((int)clsApplication.EnApplicationType.RenewDrivingLicense).ApplicationTypeFees;
            Application.CreatedByUserID = CreatedByUserID;

            if(!Application.Save())
            {
                return null;
            }

            clsLicense NewLicense = new clsLicense();
            NewLicense.ApplicationID = Application.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClass = this.LicenseClass;
            NewLicense .IssueDate = DateTime.Now;
            int DefultDefaultValidityLength = this.LicenseClassInfo.DefaultValidityLength;
            NewLicense.ExpirationDate = DateTime.Now.AddYears(DefultDefaultValidityLength);
            NewLicense.Notes = Notes;
            NewLicense.PaidFees = this.LicenseClassInfo.ClassFees;
            NewLicense.IsActive = true;
            NewLicense.IssueReason = clsLicense.EnIssueReason.Renew;
            NewLicense.CreatedByUserID = CreatedByUserID;

            if (!NewLicense.Save())
            {
                return null;
            }

            DeactivateCurrentLicense();

            return NewLicense;
        }

        public clsLicense Replace(EnIssueReason IssueReason, int CreatedByUserID)
        {
            clsApplication Application = new clsApplication();

            Application.ApplicantPersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;

            Application.ApplicationTypeID = (IssueReason == EnIssueReason.Damaged) ?
                (int)clsApplication.EnApplicationType.ReplaceDamagedDrivingLicense :
                (int)clsApplication.EnApplicationType.ReplaceLostDrivingLicense;

            Application.ApplicationStatus = clsApplication.EnApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationType.
                FindApplicationTypeByID(Application.ApplicationTypeID).ApplicationTypeFees;
            Application.CreatedByUserID = CreatedByUserID;

            if (!Application.Save())
            {
                return null;
            }

            clsLicense NewLicense = new clsLicense();
            NewLicense.ApplicationID = Application.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClass = this.LicenseClass;
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.ExpirationDate = this.ExpirationDate;
            NewLicense.Notes = this.Notes;
            NewLicense.PaidFees = 0; //No Fees For Replacement
            NewLicense.IsActive = true;
            NewLicense.IssueReason = IssueReason;
            NewLicense.CreatedByUserID = CreatedByUserID;

            if (!NewLicense.Save())
            {
                return null;
            }

            DeactivateCurrentLicense();

            return NewLicense;
        }

        public int Detain(float FineFees , int CreatedByUserID)
        {
            clsDetainedLicense DetainedLicense = new clsDetainedLicense();

            DetainedLicense.LicenseID = this.LicenseID;
            DetainedLicense.DetainDate = DateTime.Now;
            DetainedLicense.FineFees = FineFees;
            DetainedLicense.CreatedByUserID = CreatedByUserID;

            if (!DetainedLicense.Save())
            {
                return -1;
            }

            return DetainedLicense.DetainID;
        }

        public bool ReleaseDetainedLicense(int ReleaseByUserID, ref int ApplicationID)
        {
            clsApplication Application = new clsApplication();

            Application.ApplicantPersonID = this.DriverInfo.PersonID;
            Application.ApplicationTypeID = (int)clsApplication.EnApplicationType.ReleaseDetainedDrivingLicsense;
            Application.ApplicationStatus = clsApplication.EnApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationType.
            FindApplicationTypeByID((int)clsApplication.EnApplicationType.ReleaseDetainedDrivingLicsense).ApplicationTypeFees;
            Application.CreatedByUserID = ReleaseByUserID;

            if (!Application.Save())
            {
                ApplicationID = -1;
                return false;
            }

            ApplicationID = Application.ApplicationID;

            return this.DetainedLicenseInfo.ReleaseDetainedLicense(ReleaseByUserID,ApplicationID);
        }
    }
}
