using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccess_Tier;

namespace DVLD_Business_Tier
{
    public class clsApplicationType
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int ApplicationTypeID { set; get; }
        public string ApplicationTypeTitle { set; get; }
        public float ApplicationTypeFees { set; get; }


        public clsApplicationType()
        {
            this.ApplicationTypeID = -1;
            this.ApplicationTypeTitle = "";
            this.ApplicationTypeFees = 0;

            Mode = enMode.AddNew;
        }


        public clsApplicationType(int ApplicationTypeID,string ApplicationTypeTitle,float ApplicationTypeFees)
        {
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationTypeTitle = ApplicationTypeTitle;
            this.ApplicationTypeFees = ApplicationTypeFees; 

            Mode = enMode.Update;
        }


        public static clsApplicationType FindApplicationTypeByID(int ApplicationTypeID)
        {
            string ApplicationTitle = "";
            float ApplicationTypeFees = 0;

            bool isFound = clsApplicationTypesData.GetApplicationTypeInfoByID((int)ApplicationTypeID,ref ApplicationTitle,
                                                                              ref ApplicationTypeFees);
            if (isFound)
            {
                return new clsApplicationType(ApplicationTypeID,ApplicationTitle,ApplicationTypeFees);
            }
            else
            {
                return null;
            }
        }


        private bool _AddNewApplicationType()
        {
            this.ApplicationTypeID = clsApplicationTypesData.AddNewApplicationtype(this.ApplicationTypeTitle, 
                                                                                   this.ApplicationTypeFees);

            return (this.ApplicationTypeID != -1);
        }

        private bool _UpdateApplicationType()
        {
            return clsApplicationTypesData.UpdateApplicationType(this.ApplicationTypeID, this.ApplicationTypeTitle,this.ApplicationTypeFees);
        }

        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if(_AddNewApplicationType())
                    {
                        
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:

                    return _UpdateApplicationType();

            }
            return false;   
        }

        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypesData.GetAllApplicationTypes();
        }

    }
}
