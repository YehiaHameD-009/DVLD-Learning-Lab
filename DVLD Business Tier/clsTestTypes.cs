using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccess_Tier;

namespace DVLD_Business_Tier
{
    public class clsTestTypes
    {
        public enum EnMode { AddNew = 0, Update = 1 };
        EnMode Mode = EnMode.AddNew;

        public enum enTestType { VisionTest = 1, WrittenTest = 2, StreetTest = 3};

        public clsTestTypes.enTestType TestTypeID { get; set; }
        public string TestTypeTitle { get; set; }

        public string TestTypeDescription { get; set; }

        public float TestTypeFees { get; set; }


        public clsTestTypes()
        {
            this.TestTypeID = clsTestTypes.enTestType.VisionTest;
            this.TestTypeTitle = "";
            this.TestTypeDescription = "";
            this.TestTypeFees = 0;

            Mode = EnMode.AddNew;
        }

        public clsTestTypes(clsTestTypes.enTestType enTestType , string TestTypeTitle , string TestTypeDescirption,
                                         float TestTypeFees)
        {
            this.TestTypeID = enTestType;
            this.TestTypeTitle = TestTypeTitle;
            this.TestTypeDescription = TestTypeDescirption;
            this.TestTypeFees = TestTypeFees;

            Mode = EnMode.Update;
        }

        private bool _AddNewTestType ()
        {
            this.TestTypeID = (clsTestTypes.enTestType)clsTestTypesData.AddNewTestType(this.TestTypeTitle, this.TestTypeDescription,
                                                                                       this.TestTypeFees);
            //this is logic mistake
            //cuz it show us if Adding success or not 
            //not the title is empty or not
            return (this.TestTypeTitle != "");
            //it can be
            //return((int)this.TestTypeID != -1);
        }

        private bool _UpdateTestType()
        {
            return clsTestTypesData.UpdateTestType((int)this.TestTypeID, this.TestTypeTitle, this.TestTypeDescription,
                                                    this.TestTypeFees);
        }

        public static clsTestTypes Find(clsTestTypes.enTestType TestTypeID)
        {
            string TestTypeTitle = "", TestTypeDescription = "";
            float TestTypeFees = 0;

            bool isFound = clsTestTypesData.GetTestTypeInfoByID((int) TestTypeID ,ref TestTypeTitle,ref TestTypeDescription,
                                                                 ref TestTypeFees);
            if (isFound)
            {
                return new clsTestTypes(TestTypeID, TestTypeTitle, TestTypeDescription, TestTypeFees);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllTestTypes()
        {
            return clsTestTypesData.GetAllTestTypes();
        }

        public bool Save()
        {
            switch(Mode)
            {
                case EnMode.AddNew:
                    if (_AddNewTestType())
                    {
                        Mode = EnMode.AddNew;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case EnMode.Update:
                       return _UpdateTestType();
            }
               return false; 
        }

    }
}
