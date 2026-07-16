using System;
using System.Data;
using DVLD_Business_Tier;
using DVLD_DataAccess_Tier;

namespace DVLD_Business_Tier
{
    public class clsCountry
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }


        public clsCountry()
        {
            this.CountryID = -1;
            this.CountryName = "";
        }

        private clsCountry(int countryID, string countryName)
        {
            this.CountryID = countryID;
            this.CountryName = countryName;
        }


        public static clsCountry Find(int CountryID)
        {
            string CountryName = "";

            bool isFound = clsCountryData.GetCountryInfoByID(CountryID, ref CountryName);

            if (isFound)
            {
               return new clsCountry(CountryID, CountryName);
            }
            else
            {
                return null;
            }
        }


        public static clsCountry Find(string CountryName)
        {
            int CountryID = -1;

            bool isFound = clsCountryData.GetCountryInfoByCountryname(ref CountryID,  CountryName);

            if (isFound)
            {
                return new clsCountry(CountryID, CountryName);
            }
            else
            {
                return null;
            }
        }


        public static DataTable GetAllCountries()
        {
            return clsCountryData.GetAllCountries();
        }
    }
}
