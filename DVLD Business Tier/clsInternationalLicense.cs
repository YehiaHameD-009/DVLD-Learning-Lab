using DVLD_DataAccess_Tier;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DVLD_Business_Tier.clsApplication;

namespace DVLD_Business_Tier
{
    //this class will inhert from clsApplication because its a service like localdrivinglicense and every service 
    //must have an application
    public class clsInternationalLicense:clsApplication
    {
        enum EnMode { AddNew = 1, Update = 2 };
        EnMode Mode = EnMode.AddNew;

        public int InternationalLicenseID { get; set; }

        public clsDriver DriverInfo;
        public int DriverID {  get; set; }

        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }


        public clsInternationalLicense()
        {
            this.ApplicationTypeID = (int)clsApplication.EnApplicationType.NewInternationalLicense;
            this.InternationalLicenseID = -1;
            this.DriverID = -1;
            this.IssuedUsingLocalLicenseID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.IsActive = true;

            Mode = EnMode.AddNew;
        }

       public clsInternationalLicense(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate,
                                EnApplicationStatus ApplicationStatus, DateTime LastStatusDate, float PaidFees,
                                int CreatedByUserID, int InternationalLicenseID, int DriverID, int IssuedUsingLocalLicenseID,
                                DateTime IssueDate, DateTime ExpirationDate, bool IsActive)
        {
            //filling base Application Data
            base.ApplicationID = ApplicationID;
            base.ApplicantPersonID = ApplicantPersonID;
            base.ApplicationDate = ApplicationDate;
            base.ApplicationStatus = ApplicationStatus;
            base.LastStatusDate = LastStatusDate;
            base.PaidFees = PaidFees;
            base.CreatedByUserID = CreatedByUserID;

            //filling InternationalLicense Data
            this.InternationalLicenseID = InternationalLicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.DriverInfo = clsDriver.FindByDriverID(this.DriverID);            
            this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;
            this.CreatedByUserID = CreatedByUserID;
            

            Mode = EnMode.Update;
        }

        public static clsInternationalLicense Find(int InternationalLicenseID)
        {
            int ApplicationID = -1;
            int DriverID = -1; int IssuedUsingLocalLicenseID = -1;
            DateTime IssueDate = DateTime.Now; DateTime ExpirationDate = DateTime.Now;
            bool IsActive = true; int CreatedByUserID = -1;

            bool isFound = clsInternationalLicenseData.GetInternationalLicenseInfoByID(InternationalLicenseID,
                                                                                       ref ApplicationID, ref DriverID,
                                                                                       ref IssuedUsingLocalLicenseID,
                                                                                       ref IssueDate, ref ExpirationDate,
                                                                                       ref IsActive, ref CreatedByUserID);
            if (isFound)
            {                
                clsApplication Application = clsApplication.FindBaseApplication(ApplicationID);
                return new clsInternationalLicense(Application.ApplicationID, Application.ApplicantPersonID,
                                                   Application.ApplicationDate, (EnApplicationStatus)Application.ApplicationStatus, 
                                                   Application.LastStatusDate, Application.PaidFees, Application.CreatedByUserID,
                                                   InternationalLicenseID, DriverID, IssuedUsingLocalLicenseID, IssueDate, 
                                                   ExpirationDate, IsActive);
            }
            else
            {
                return null;
            }            
        }

        private bool _AddNewInternationalLicense()
        {
            this.InternationalLicenseID = clsInternationalLicenseData.
                   AddNewInternationalLicense(this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID,
                                              this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);

            return (this.InternationalLicenseID != -1);
        }
        private bool _UpdateInternationalLicense()
        {           
            return clsInternationalLicenseData.
                UpdateInternationalLicense(this.InternationalLicenseID, this.ApplicationID, this.DriverID, 
                                           this.IssuedUsingLocalLicenseID, this.IssueDate, this.ExpirationDate,
                                           this.IsActive, this.CreatedByUserID);
        }

        public bool Save()
        {
            //Because inheritance we will save the application First,
            //then countinue to international License
            base.Mode = (clsApplication.EnMode)Mode;
            if (!base.Save())
                return false;

            switch (Mode)
            {
                case EnMode.AddNew:
                    if (_AddNewInternationalLicense())
                    {
                        Mode = EnMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case EnMode.Update:
                    return _UpdateInternationalLicense();
            }

            return false;
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            return clsInternationalLicenseData.GetActiveInternationalLicenseIDByDriverID(DriverID);
        }

        public static DataTable GetAllInternationalLicenses()
        {
            return clsInternationalLicenseData.GetAllInternationalLicenses();

        }
        public static DataTable GetDriverInternationalLicenses(int DriverID)
        {
            return clsInternationalLicenseData.GetDriverInternationalLicenses(DriverID);
        }
    }
}
