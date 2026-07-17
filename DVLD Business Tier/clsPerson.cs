using System;
using System.Data;
using DVLD_Business_Tier;
using DVLD_DataAccess_Tier;

namespace DVLD.Business
{
    public class clsPerson
    {
        public enum EnMode { AddNew = 0, Update = 1 };
        public EnMode Mode = EnMode.AddNew;
        public int PersonID { get; set; }
        public string NationalNo{ get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }       

        // to Get FullName without data redundancy ITs a derived Composite Attribute 
        public string FullName =>

          $"{FirstName} {SecondName} {ThirdName} {LastName}";

        // Public string FullName 
        // {
        //  get
        //    {
        //    return $"{FirstName} {SecondName} {ThirdName} {LastName}";
        //    }
        // }

        public DateTime DateOfBirth { get; set; }
        public short Gendor { get; set; }
        public int NationalityCountryID { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        // For Composition Case
        public clsCountry CountryInfo;

        private string _ImagePath;
        public string ImagePath
        {
            get { return _ImagePath; }
            set { _ImagePath = value; }
        }


        public clsPerson()
        {
            this.PersonID = -1;
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.NationalityCountryID = -1;
            this.Address = "";
            this.Email = "";
            this.Phone = "";
            this.ImagePath = "";

            Mode = EnMode.AddNew;
        }


        public clsPerson(int PersonID, string NationalNo, string FirstName, string SecondName,
            string ThirdName, string LastName, DateTime DateOfBirth, short Gendor,
            int NationalityCountryID, string Address, string Email, string Phone, string ImagePath)
        {

            this.PersonID = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.NationalityCountryID = NationalityCountryID;
            this.Address = Address;
            this.Email = Email;
            this.Phone = Phone;
            this.CountryInfo = clsCountry.Find(NationalityCountryID);
            this.ImagePath = ImagePath;

            Mode = EnMode.Update;
        }


        public bool Save()
        {
            switch (Mode)
            {
                case EnMode.AddNew:
                    if (_AddNewPerson())
                    {
                        Mode = EnMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case EnMode.Update:
                    return _UpdatePerson();
            }
            return false;
        }

        private bool _AddNewPerson()
        {
            this.PersonID = clsPersonData.AddNewPerson(this.NationalNo, this.FirstName, this.SecondName, 
                                                       this.ThirdName, this.LastName, this.DateOfBirth, 
                                                       this.Gendor, this.NationalityCountryID, this.Address, 
                                                       this.Email, this.Phone, this.ImagePath);


            return (this.PersonID != -1);
        }

        public static clsPerson Find(int PersonID)
        {
            string NationalNo = "", FirstName = "", SecondName = "", ThirdName = "", LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            short Gendor = 0;
            int NationalityCountryID = -1;
            string Address = "", Email = "", Phone = "", ImagePath = "";

            bool isFound = clsPersonData.GetPersonInfoByID(PersonID, ref NationalNo, ref FirstName, ref SecondName,
                                         ref ThirdName, ref LastName, ref DateOfBirth, ref Gendor,
                                         ref NationalityCountryID, ref Address, ref Email, ref Phone, ref ImagePath);
            if (isFound)
            {
                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName,
                    LastName, DateOfBirth, Gendor, NationalityCountryID, Address, Email, Phone, ImagePath);
            }
            else
            {
                return null;
            }
        }

        public static clsPerson Find(string NationalNo)
        {
            int PersonID = -1;
            string FirstName = "", SecondName = "", ThirdName = "",
                LastName = "";
            DateTime DateOfBirth =DateTime.Now;
            short Gendor = 0;
            int NationalityCountryID = -1;
            string Address = "", Email = "", Phone = "", ImagePath = "";

            bool isFound = clsPersonData.GetPersonInfoByNationalNumber(ref PersonID, NationalNo, ref FirstName, ref SecondName,
                                         ref ThirdName, ref LastName, ref DateOfBirth, ref Gendor,
                                         ref NationalityCountryID, ref Address, ref Email, ref Phone, ref ImagePath);
            if (isFound)
            {
                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName,
                    LastName, DateOfBirth, Gendor, NationalityCountryID, Address, Email, Phone, ImagePath);
            }
            else 
            { 
                return null;
            }   
        }

        private bool _UpdatePerson()
        {
            return clsPersonData.UpdatePerson(this.PersonID, this.NationalNo, this.FirstName, this.SecondName,
                                              this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor,
                                              this.NationalityCountryID, this.Address, this.Email, this.Phone,
                                              this.ImagePath);
        }


        //Utility Style For Educational Case
        public static bool DeletePerson(int PersonID)
        {

            return clsPersonData.DeletePerson(PersonID);

        }


        public static bool IsPersonExists(int PersonID)
        {
            return clsPersonData.IsPersonExists(PersonID);
        }


        public static bool IsPersonExists(string NationalNo)
        {
            return clsPersonData.IsPersonExists(NationalNo);
        }


        public static DataTable GetAllPeople()
        {
            return clsPersonData.GetAllPeople();
        }



    }
}
