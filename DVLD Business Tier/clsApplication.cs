using System;
using System.Data;
using DVLD.Business;
using DVLD_DataAccess_Tier;
 

namespace DVLD_Business_Tier
{
    public class clsApplication
    {
        public enum EnMode { AddNew =1 , Update =2};
        public EnMode Mode = EnMode.AddNew;

        public enum EnApplicationType {NewDrivingLicense = 1, RenewDrivingLicense = 2, ReplaceLostDrivingLicense = 3,
                                       ReplaceDamagedDrivingLicense = 4, ReleaseDetainedDrivingLicsense = 5,
                                       NewInternationalLicense = 6, RetakeTest = 7};
        public enum EnApplicationStatus { New = 1, Cancelled = 2, Completed = 3};
        public int ApplicationID { get; set; }
        // compostion         
        public int ApplicantPersonID { get; set; }
        public clsPerson PersonInfo { get; set; }
        public string ApplicantFullName
        {
            get
            {
                return clsPerson.Find(ApplicantPersonID).FullName;
            }
        }

        public DateTime ApplicationDate { get; set; }
        //compostion
        public int ApplicationTypeID { get; set; }
        public clsApplicationType ApplicationTypeInfo;

        public EnApplicationStatus ApplicationStatus { get; set; }
        public string ApplicationStatusText
        {
            get
            {
                switch (ApplicationStatus)
                {
                    case EnApplicationStatus.New:
                        return "New";
                    case EnApplicationStatus.Cancelled:
                        return "cancelled";
                    case EnApplicationStatus.Completed:
                        return EnApplicationStatus.Completed.ToString();
                    default:
                        return "UnKnown";

                }
            }
            // More Modern code 
            //    public string ApplicationStatusText
            //{
            //    get => ApplicationStatus.ToString();
            //}

        }

        public DateTime LastStatusDate { get; set; }

        public float PaidFees { get; set; }
        //compostion
        public int CreatedByUserID { get; set; }
        public clsUser CreatedByUserInfo;

        public clsApplication()
        {
            this.ApplicationID = -1;
            this.ApplicantPersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = -1;
            this.ApplicationStatus = EnApplicationStatus.New;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;

            Mode = EnMode.AddNew;
        }

        public clsApplication(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate,
                              int ApplicationTypeID, EnApplicationStatus ApplicationStatus, DateTime LaststatusDate,
                              float PaidFees, int CreatedByUserID)
        {
            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.PersonInfo = clsPerson.Find(ApplicantPersonID);
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationTypeInfo = clsApplicationType.FindApplicationTypeByID(ApplicationTypeID);
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LaststatusDate;
            this.PaidFees= PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedByUserInfo = clsUser.FindByUserID(CreatedByUserID);

            Mode = EnMode.Update;
        }

        public static clsApplication FindBaseApplication(int ApplicationID)
        {
            int ApplicantPersonID = -1;
            DateTime ApplicationDate = DateTime.Now;
            int ApplicationTypeID = -1;
            byte ApplicationStatus = 1;
            DateTime LaststatusDate = DateTime.Now;
            float PaidFees = 0;
            int CreatedByUserID = -1;

            bool isFound = clsApplicationData.GetApplicationInfoByID(ApplicationID, ref ApplicantPersonID,
                                                                    ref ApplicationDate, ref ApplicationTypeID,
                                                                    ref ApplicationStatus, ref LaststatusDate,
                                                                    ref PaidFees, ref CreatedByUserID);
            if (isFound)
            {
                return new clsApplication(ApplicationID, ApplicantPersonID, ApplicationDate,
                                          ApplicationTypeID, (EnApplicationStatus)ApplicationStatus, LaststatusDate,
                                          PaidFees, CreatedByUserID);
            }
            else
            {
                return null;
            }
        }

        public bool SetCompleted()
        {
            return clsApplicationData.UpdateStatus(ApplicationID, 3);

            //return clsApplicationData.UpdateStatus(this.ApplicationID, (byte)EnApplicationStatus.Completed);

            // onther Logic 
            //    public bool SetCompleted()
            //{
            //    if (clsApplicationData.UpdateStatus(  ApplicationID,(byte)EnApplicationStatus.Completed))
            //            
            //    {
            //        this.ApplicationStatus = EnApplicationStatus.Completed;

            //        this.LastStatusDate = DateTime.Now;

            //        return true;
            //    }

            //    return false;
            //}

        }

        public bool SetCancelled()
        {
            return clsApplicationData.UpdateStatus(ApplicationID, 2);
            //return clsApplicationData.UpdateStatus(ApplicationID, (byte)EnApplicationStatus.Cancelled);
        }


        private bool _AddNewApplication()
        {
            this.ApplicationID = clsApplicationData.AddNewApplication(this.ApplicantPersonID, this.ApplicationDate, 
                                                                      this.ApplicationTypeID,(byte) this.ApplicationStatus,
                                                                      this.LastStatusDate, this.PaidFees, this.CreatedByUserID);
            return (this.ApplicationID != -1);
        }

        private bool _UpdateApplication()
        {
            return clsApplicationData.UpdateApplication(this.ApplicationID, this.ApplicantPersonID, this.ApplicationDate,
                                                        this.ApplicationTypeID, (byte)this.ApplicationStatus,
                                                        this.LastStatusDate, this.PaidFees, this.CreatedByUserID);
        }

        public bool  Save()
        {
            switch (Mode)
            {
                case EnMode.AddNew:
                    if (_AddNewApplication())
                    {

                        Mode = EnMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case EnMode.Update:

                    return _UpdateApplication();

            }

            return false;
        }

      
        public bool DeleteApplication()
        {
            return clsApplicationData.DeleteApplication(ApplicationID);
        }

      

        public bool IsApplicationExist()
        {
            return clsApplicationData.IsApplicationExist(ApplicationID);
        }

        public static int GetActiveApplicationID(int ApplicantPersonID , clsApplication.EnApplicationType ApplicationTypeID)
        {
            return clsApplicationData.GetActiveApplicationID(ApplicantPersonID,(byte)ApplicationTypeID);
        }

        public static int GetActiveApplicationIDForLicenseClass(int PersonID, clsApplication.EnApplicationType ApplicationTypeID, int LicenseClassID)
        {
            return clsApplicationData.GetActiveApplicationIDForLicenseClass(PersonID, (int)ApplicationTypeID, LicenseClassID);
        }


        public static bool DoesPersonHaveActiveApplication (int PersonID , int ApplicationTypeID)
        {
            return clsApplicationData.DoesPersonHaveActiveApplication(PersonID,(byte)ApplicationTypeID);
        }

        public bool DoesPersonHaveActiveApplication(int ApplicationTypeID)
        {
            return DoesPersonHaveActiveApplication(this.ApplicantPersonID, ApplicationTypeID);
        }
    }
}
