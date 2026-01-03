using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace oxyzenapp.Controllers
{
    public class FTPController : Controller
    {
        string ftpUrl = "ftp://36.255.3.139";
        string ftpUser = "cdn.grapevine.work";
        string ftpPass = "11BYRV^#C!@%^#R1";

        // ---------------- UPLOAD ACTION ---------------- //
        
        public ActionResult UploadToFTP(HttpPostedFileBase FileUpload)
        {
            if (FileUpload == null || FileUpload.ContentLength == 0)
            {
                ViewBag.Message = "Please select a file.";
                return View("Upload");
            }

            string fileName = Path.GetFileName(FileUpload.FileName);
            string uploadUrl = ftpUrl + fileName;

            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uploadUrl);
                request.Method = WebRequestMethods.Ftp.UploadFile;
                request.Credentials = new NetworkCredential(ftpUser, ftpPass);
                request.UseBinary = true;
                request.UsePassive = true;

                using (Stream ftpStream = request.GetRequestStream())
                {
                    FileUpload.InputStream.CopyTo(ftpStream);
                }

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    ViewBag.Message = "Upload successful: " + response.StatusDescription;
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error: " + ex.Message;
            }

            return View("Upload");
        }

        // ---------------- DOWNLOAD ACTION ---------------- //
        public ActionResult DownloadFromFTP(string fileName)
        {
            string fileUrl = ftpUrl + fileName;

            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(fileUrl);
                request.Method = WebRequestMethods.Ftp.DownloadFile;
                request.Credentials = new NetworkCredential(ftpUser, ftpPass);

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                using (Stream ftpStream = response.GetResponseStream())
                using (MemoryStream ms = new MemoryStream())
                {
                    ftpStream.CopyTo(ms);
                    return File(ms.ToArray(), "application/octet-stream", fileName);
                }
            }
            catch (Exception ex)
            {
                return Content("Download Error: " + ex.Message);
            }
        }

        // ---------------- LIST FILES ---------------- //
        public ActionResult ListFiles()
        {
            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUrl);
                request.Method = WebRequestMethods.Ftp.ListDirectory;
                request.Credentials = new NetworkCredential(ftpUser, ftpPass);

                var files = new System.Collections.Generic.List<string>();

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                        files.Add(line);
                }

                return View(files);
            }
            catch (Exception ex)
            {
                return Content("Error: " + ex.Message);
            }
        }
    }
}