using oxyzenapp.Helpers;
using oxyzenapp.Models;
using OxyzenHomes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace oxyzenapp.Controllers
{
    public class FileuploadController : Controller
    {
        //       
        [HttpPost]
        public ActionResult UploadFile()
        {

            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            int userID = 0;
            try
            {
                UploadedFileResult rsltFiles = new UploadedFileResult();

                rsltFiles = FileHelper.UploadFile(Request, Server.MapPath("ExternalFiles/UserUploadedFiles"));

                if (rsltFiles.UploadFailedErrMsg != null && rsltFiles.UploadFailedErrMsg.Length > 0)
                    actionResult.ErrMsg = rsltFiles.UploadFailedErrMsg;

                if (rsltFiles.UploadStatus)
                {
                    actionResult.ErrMsgType = ErrMsgType.success;
                    actionResult.success = true;
                    if (rsltFiles.FilePath != null && rsltFiles.FilePath.Length > 0)
                    {
                        var fileName = new { FileName = rsltFiles.FilePath, OriginalFileName = rsltFiles.FileName };
                        actionResult.result.Add(fileName);
                    }
                }
                else
                {
                    
                    actionResult.ErrMsg = rsltFiles.UploadFailedErrMsg;
                    actionResult.ErrMsgType = ErrMsgType.danger;
                    actionResult.success = false;
                }
                var result = new { ActionResult = actionResult };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                
                actionResult.ErrMsg = ex.Message;
                actionResult.ErrMsgType = ErrMsgType.danger;
                actionResult.success = false;
                var result = new { ActionResult = actionResult };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult DeleteFile(string filePath)
        {
            int userID = 0;
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            try
            {
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                actionResult.success = true;
                var result = new { ActionResult = actionResult };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                
                actionResult.ErrMsg = ex.Message;
                actionResult.ErrMsgType = ErrMsgType.danger;
                actionResult.success = false;
                var result = new { ActionResult = actionResult };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
    }
}