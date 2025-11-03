using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using oxyzenapp.Models;
using System.Globalization;
using OxyzenHomes.Models;

namespace oxyzenapp.Helpers
{
    public static class FileHelper
    {
        public static UploadedFileResult UploadFile(HttpRequestBase Request, string SavedInFileFolderpath = "")
        {
            UploadedFileResult fileResult = new UploadedFileResult();
            if (Request.Files != null && Request.Files.Count > 0)
            {
                var file = Request.Files[0];
                string actualFileName = file.FileName;
                string fileid = Guid.NewGuid().ToString();
                string fileName = fileid + Path.GetExtension(file.FileName);
                int size = file.ContentLength;

                try
                {
                    string Filepath = "";

                    if (SavedInFileFolderpath.Length > 0)
                    {
                        if (Directory.Exists(SavedInFileFolderpath))
                        {
                            Filepath = Path.Combine(SavedInFileFolderpath, fileName);
                        }
                        else
                        {
                            Directory.CreateDirectory(SavedInFileFolderpath);
                            Filepath = Path.Combine(SavedInFileFolderpath, fileName);
                        }
                        file.SaveAs(Filepath);
                        fileResult.FilePath = Filepath;
                    }
                    else
                    {
                        BinaryReader b = new BinaryReader(file.InputStream);
                        byte[] binData = b.ReadBytes(file.ContentLength);
                        fileResult.FileBytes = binData;
                    }

                    fileResult.FileUniqueID = fileid;
                    fileResult.FileName = actualFileName;
                    fileResult.FileSize = size;
                    fileResult.UploadStatus = true;
                }
                catch (Exception ex)
                {
                    fileResult.UploadStatus = false;
                    fileResult.UploadFailedErrMsg = ex.Message;
                }

            }
            else
            {
                fileResult.UploadStatus = false;
                fileResult.UploadFailedErrMsg = "Please specify valid upload file!";
            }
            return fileResult;
        }
        public static UploadedFileResult MultipleUploadFile(HttpPostedFileBase file, string SavedInFileFolderpath = "")
        {
            UploadedFileResult fileResult = new UploadedFileResult();
            if (file.ContentLength > 0 && file != null)
            {

                string actualFileName = file.FileName;
                string fileid = Guid.NewGuid().ToString();
                string fileName = fileid + Path.GetExtension(file.FileName);
                int size = file.ContentLength;

                try
                {
                    string Filepath = "";

                    if (SavedInFileFolderpath.Length > 0)
                    {
                        if (Directory.Exists(SavedInFileFolderpath))
                        {
                            Filepath = Path.Combine(SavedInFileFolderpath, fileName);
                        }
                        else
                        {
                            Directory.CreateDirectory(SavedInFileFolderpath);
                            Filepath = Path.Combine(SavedInFileFolderpath, fileName);
                        }
                        file.SaveAs(Filepath);
                        fileResult.FilePath = Filepath;
                    }
                    else
                    {
                        BinaryReader b = new BinaryReader(file.InputStream);
                        byte[] binData = b.ReadBytes(file.ContentLength);
                        fileResult.FileBytes = binData;
                    }

                    fileResult.FileUniqueID = fileid;
                    fileResult.ActualFileName = actualFileName;
                    fileResult.FileName = fileName;
                    fileResult.FileSize = size;
                    fileResult.UploadStatus = true;
                }
                catch (Exception ex)
                {
                    fileResult.UploadStatus = false;
                    fileResult.UploadFailedErrMsg = ex.Message;
                }

            }
            else
            {
                fileResult.UploadStatus = false;
                fileResult.UploadFailedErrMsg = "Please specify valid upload file!";
            }
            return fileResult;
        }
        public static string SaGetUniqueFileName(string FileName,string salt="")
        {
             Guid gd = Guid.NewGuid();
             string timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "-" + Convert.ToString(DateTime.UtcNow.Hour) + Convert.ToString(DateTime.UtcNow.Minute) + Convert.ToString(DateTime.UtcNow.Second) + Convert.ToString(DateTime.UtcNow.Millisecond);//DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss.fff",CultureInfo.InvariantCulture);
             string uniqueFileNameTxt = (string.IsNullOrEmpty(salt)?"":Convert.ToString(salt)) + (string.IsNullOrEmpty(salt)?"":"_")+ timestamp + Convert.ToString(gd) +Convert.ToString(FileName);
             return uniqueFileNameTxt;
        }

        public static string GetUniqueFileName(string FileName, string salt = "")
        {
            Guid gd = Guid.NewGuid();
            //string timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "-" + Convert.ToString(DateTime.UtcNow.Hour) + Convert.ToString(DateTime.UtcNow.Minute) + Convert.ToString(DateTime.UtcNow.Second) + Convert.ToString(DateTime.UtcNow.Millisecond);//DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss.fff",CultureInfo.InvariantCulture);
            string uniqueFileNameTxt = (string.IsNullOrEmpty(salt) ? "" : Convert.ToString(salt)) + (string.IsNullOrEmpty(salt) ? "" : "_") + Convert.ToString(FileName);
            return uniqueFileNameTxt;
        }
    }

    public static class DataTableExtensions {
        public static void WriteToCsvFile(this DataTable dataTable, string filePath) {
            StringBuilder fileContent = new StringBuilder();

            foreach (var col in dataTable.Columns) {
                fileContent.Append(col.ToString() + ",");
            }

            fileContent.Replace(",", System.Environment.NewLine, fileContent.Length - 1, 1);

            foreach (DataRow dr in dataTable.Rows) {

                foreach (var column in dr.ItemArray) {
                    fileContent.Append("\"" + column.ToString() + "\",");
                }

                fileContent.Replace(",", System.Environment.NewLine, fileContent.Length - 1, 1);
            }
            System.IO.File.WriteAllText(filePath, fileContent.ToString());
        }
    }
}
