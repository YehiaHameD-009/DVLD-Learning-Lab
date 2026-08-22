using System;
using System.IO;
using System.Windows.Forms;
using DVLD_Business_Tier;
using DVLD.Business;

internal static class clsGlobal
{

    public static clsUser CurrentUser;

    public static bool RememberUsernameAndPassword(string username, string password)
    {
        try
        {
            string CurrentDirectory = System.IO.Directory.GetCurrentDirectory();

            string FilePath = CurrentDirectory + "\\data.txt";

            if (username == "" && File.Exists(FilePath))
            {
                File.Delete(FilePath);

                return true;
            }

            string DataToSave = username + "#//#" + password;
            using (StreamWriter writer = new StreamWriter(FilePath))
            {
                writer.WriteLine(DataToSave);

                return true;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred : {ex.Message}");

            return false;
        }        
    }

    public static bool GetStoredCredential(ref string username, ref string password)
    {
        try
        {
            string CurrentDirectory = System.IO.Directory.GetCurrentDirectory();

            string FilePath = CurrentDirectory + "\\data.txt";

            if (File.Exists(FilePath))
            {
                using(StreamReader reader = new StreamReader(FilePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        Console.WriteLine(line);
                        string[] result = line.Split(new string[] { "#//#" }, StringSplitOptions.None);

                        username = result[0];
                        password = result[1];
                    }
                    return true;
                }
            }
            else
            {
                return false;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred : {ex.Message}");

            return false;
        }

    }



}