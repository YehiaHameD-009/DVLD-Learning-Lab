using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Global
{
    public class clsUtil
    {
        public static string GenerateGUID()
        {
            Guid newguid = Guid.NewGuid();
            
            return newguid.ToString();
        }

        public static bool CreateFolderIfDoesNotExist(string FolderPath)
        {
            if (!Directory.Exists(FolderPath))
            {
                try
                {
                    Directory.CreateDirectory(FolderPath);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("There is Error to creating Folder" + ex.Message);
                    return false;  
                }
            }

            return true;
        }


        public static string ReplaceFileNameWithGUID(string sourceFile)
        {
            string fileName = sourceFile;
            FileInfo fi = new FileInfo(fileName);
            string extn = fi.Extension;

            return GenerateGUID() + extn;
        }


        public static bool CopyImageToProjectImagesFolder(ref string sourceFile)
        {
            string DestinationFolder =
            @"E:\programming advices\C#\DVLD\DVLD SELF Version\DVLD Presentation Tier\People\Images";
            if (!CreateFolderIfDoesNotExist(DestinationFolder))
            {
                return false;
            }

            string DestinationFile = DestinationFolder + "\\" + ReplaceFileNameWithGUID(sourceFile);
            try
            {
                File.Copy(sourceFile, DestinationFile, true);
            }
            catch(IOException iox)
            {
                MessageBox.Show(iox.Message,"Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            sourceFile = DestinationFile;

            return true;
        }


    }

      
}
