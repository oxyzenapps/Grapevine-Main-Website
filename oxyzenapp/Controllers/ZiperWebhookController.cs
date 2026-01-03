using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using OxyzenHomes;
using Newtonsoft.Json;
using System.Data;
using System.IO;
using Org.BouncyCastle.Cms;
using System.Security.Policy;
using static System.Net.WebRequestMethods;
using System.Net.PeerToPeer;
//using static oxyzenapp.Controllers.workplaceController;
using oxyzenapp.Models;
using static oxyzenapp.Framework.Leads;
using Microsoft.ReportingServices.Interfaces;
using System.Management.Instrumentation;
using OxyzenHomes.Framework;
using System.Text.RegularExpressions;
using System.Threading;
using static oxyzenapp.Controllers.workplaceController;
using Microsoft.OData.Edm;
using System.Configuration;

namespace oxyzenapp.Controllers
{
    public class ZiperWebhookController : ApiController
    {
        //static string Path1 = System.Web.HttpContext.Current.Server.MapPath("~/WhatsAppAPIMedia/");
        //private static string apiUrl ="http://localhost:3000";
        private static string apiUrl = ConfigurationManager.AppSettings["WAWebApiUrl"].ToString();
        //private static string token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VybmFtZSI6ImFkbWluIiwiaWF0IjoxNzQ3OTM5ODUyLCJleHAiOjE4MTEwNTUwNTJ9.FEEWmBby83XynklcqO_KUq14Nq2TwRCcCmWQdf4VfTw";
        private static string token = ConfigurationManager.AppSettings["WAWebJWTToken"].ToString();
        private WhatsAppService _whatsAppService = new WhatsAppService(apiUrl);
        private ConnnectionMaster con = new ConnnectionMaster();
        //private workplaceController workplace = new workplaceController();
        [System.Web.Mvc.HttpGet]
        public HttpResponseMessage Get()
        {



            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(HttpContext.Current.Request.QueryString["hub.challenge"])
            };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
            return response;
        }
        // GET api/<controller>/5
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<controller>
        //public void Post([FromBody]string value)
        //{
        //}
        public async Task<HttpResponseMessage> Post([FromBody] object data)
        {
            try
            {
                //con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('InsertWhatsapp',getdate(),'WhatsApp')");
                con.InsertUpdateCommand("insert into ode.dbo.ZiperLog values('" + data + "',getdate(),'Ziper')");
                string json = JsonConvert.SerializeObject(data);
                dynamic sResponseFromServer = JsonConvert.DeserializeObject(json);
                string InstanceID = sResponseFromServer.instance_id;
                string status = sResponseFromServer.@event;
                string ActivityChannelID = "CHN-37";
                if (status == "ready" || status == "state")
                {
                   
                    if (status == "state")
                    {
                        string data1 = sResponseFromServer.data;
                        if (data1 == "logout")
                        {
                            status = data1;
                        }
                        
                    }
                    //con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + json + "," + status + "," + data1 + " after if',getdate(),'Ziper')");

                    //con.InsertUpdateCommand(@"insert into glivebooks.dbo.ExotelWebhookTestData values('exec ode.dbo.ode_insert_get_application_user_keys @applicationID ='12',
                    //            @FeedchannelID = '', @authkey = '" + InstanceID + "', @Token = 'ad1ec3672bc8b6fab5127092cf0342e5',@Status = '" + status + "'',getdate(),'Ziper Query')");
                    if (status == "ready" || status == "logout")
                    {
                        con.GetRecordWithDataTable(@" exec ode.dbo.ode_insert_get_application_user_keys @applicationID ='12',
                                @FeedchannelID ='',@authkey ='" + InstanceID + "',@Token='ad1ec3672bc8b6fab5127092cf0342e5',@Status='" + status + "'");
                    }

                }
                else if (status == "disconnected")
                {
                    con.GetRecordWithDataTable(@" exec ode.dbo.ode_insert_get_application_user_keys @applicationID ='12',
                                @FeedchannelID ='',@authkey ='" + InstanceID + "',@Token='ad1ec3672bc8b6fab5127092cf0342e5',@Status='" + status + "',@IsValid=0");
                }
                else if(status == "message_ack")
                {
                    bool fromMe = sResponseFromServer.data.msg.fromMe;
                    string MessageID = sResponseFromServer.data.msg.id.id;
                    string remote = sResponseFromServer.data.msg.id.remote;
                    if(remote == "status@broadcast")
                    {
                        return new HttpResponseMessage(HttpStatusCode.NoContent);
                    }
                    bool hasMedia = sResponseFromServer.data.msg.hasMedia;
                    string from =(string) sResponseFromServer.data.msg._data.id.remote;
                    from = from.Replace("@c.us", "");
                    string to = (string)sResponseFromServer.data.msg.to;
                    to = to.Replace("@c.us", "");
                    string Status = sResponseFromServer.data.msg.ack;
                    if (Status == "1")
                    {
                        Status = "0";
                    }
                    else if (Status == "2")
                    {
                        Status = "1";
                    }
                    else if (Status == "3")
                    {
                        Status = "2";
                    }
                    
                    string ReceipentID = "";
                    string SenderID = "";
                    string ResponseByName = (string)sResponseFromServer.data.msg._data.notifyName;
                    string ResponseByMobileNo = from;
                    string ResponseByEmail = "";
                    string AppListingID = "";
                    string FeedObjectTypeiD = "";
                    //        crm_insert_feed_message_app_reference("Update Status", ActivityChannelID, "", ack
                    //, MessageID, from, "", "", "", to, "0");
                    string ReplytoMessageID = "";
                    string StatusDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string ResponseText = "";
                    string FeedID = "";
                    crm_insert_feed_message_app_reference("Update Status", ActivityChannelID, ReceipentID, Status
                    , MessageID, SenderID, ResponseByName, ResponseByMobileNo, ResponseByEmail, AppListingID, FeedObjectTypeiD, ReplytoMessageID,StatusDateTime, ResponseText,ref FeedID,"");
                }
                else if(status == "incoming_message")
                {
                    bool fromMe = sResponseFromServer.data.message.fromMe;
                    bool hasMedia = sResponseFromServer.data.message.hasMedia;
                    string from = sResponseFromServer.data.message.from;
                    if (from == "status@broadcast")
                    {
                        return new HttpResponseMessage(HttpStatusCode.NoContent);
                    }
                    bool hasQuotedMsg = sResponseFromServer.data.message.hasQuotedMsg;
                    string SenderID = "";
                    string AppListingID = "";
                    string ResponseByName = "";
                    string FeedObjectTypeiD = "1";
                    string MessageID = "";
                    string ResponseByMobileNo = "";
                    string ResponseByEmail = "";
                    string ResponseText = "";
                    string ResponseGroupChannelName = "";
                    bool isGroup = false;
                    if (!fromMe)
                    {
                        MessageID = sResponseFromServer.data.message.id.id;
                        isGroup = sResponseFromServer.data.message.isGroup;
                        SenderID = (string)sResponseFromServer.data.message.from;
                        ResponseByMobileNo = SenderID.Replace("@c.us", "").Replace("@g.us","").Replace("@lid","");
                          
                        //AppListingID = (string) sResponseFromServer.data.message.to;
                        //AppListingID = AppListingID.Replace("@c.us", "");
                        AppListingID = InstanceID;
                        ResponseText = (string)sResponseFromServer.data.message._data.body;
                        try
                        {
                            ResponseByName = sResponseFromServer.data.message._data.notifyName;
                        }
                        catch(Exception ex)
                        {

                        }
                        if (isGroup)
                        {
                            ResponseGroupChannelName = sResponseFromServer.data.message.groupChat.name;
                        }
                        //if (SenderID.IndexOf("@lid") > 0)
                        //{
                        //    ResponseByMobileNo = (string)sResponseFromServer.data.message.contactInfo.number;
                        //    ResponseByName = (string)sResponseFromServer.data.message.contactInfo.name;
                        //}
                    }
                    string url = "";
                    string mediaUrl = "";
                    string mediaKeyBase64 = "";
                    string mediaType = "";
                    string fileSize = "";
                    string mimeType = "";
                    if (hasMedia)
                    {
                        ResponseText = "";
                        url = sResponseFromServer.data.message._data.deprecatedMms3Url;
                        FeedObjectTypeiD = "31";
                        mediaUrl = sResponseFromServer.data.message.mediaUrl;
                        mediaKeyBase64 = sResponseFromServer.data.message._data.mediaKey;
                        mediaType = sResponseFromServer.data.message.mediaType;
                        fileSize = sResponseFromServer.data.message.mediaSize;
                        mimeType = sResponseFromServer.data.message.mediaMimeType;
                        
                    }
                    //crm_insert_feed_message_app_reference("Incoming Message", ActivityChannelID, "", ""
                    //    , "", SenderID, ResponseByName, SenderID, "", AppListingID, FeedObjectTypeiD);
                    string ReceipentID = "";
                    string Status = "";
                    string ReplytoMessageID = "";
                    if (hasQuotedMsg)
                    {
                        ReplytoMessageID = sResponseFromServer.data.message._data.quotedStanzaID;
                    }
                    string StatusDateTime = "";
                    string FeedID = "";
                    crm_insert_feed_message_app_reference("Incoming Message", ActivityChannelID, ReceipentID, Status
            , MessageID, SenderID, ResponseByName, ResponseByMobileNo, ResponseByEmail, AppListingID, FeedObjectTypeiD, ReplytoMessageID,
            StatusDateTime, ResponseText,ref FeedID, ResponseGroupChannelName);

                    if (hasMedia && (FeedID != "0" && !String.IsNullOrEmpty(FeedID)))
                    {
                        string downloadsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                                                                   "Downloads"
                                                                   );

                        downloadsPath = await DownloadFile(apiUrl + mediaUrl, downloadsPath);
                        string ftpUsername = "";
                        string ftpPassword = "";
                        string ftpUrl = "";
                        DataTable dt = con.GetRecordWithDataTable("select * from ode.dbo.websites where website_id=9");
                        if (dt.Rows.Count > 0)
                        {
                            ftpUsername = dt.Rows[0]["login"].ToString();
                            ftpPassword = dt.Rows[0]["password"].ToString();
                            ftpUrl = dt.Rows[0]["CDN_Path"].ToString().Replace("https:", "ftp:");
                        }
                        //FeedID = "100000";
                        await _whatsAppService.DeleteMedia(InstanceID, mediaUrl, token);
                        UploadFileToFtp(downloadsPath, ftpUrl, ftpUsername, ftpPassword, FeedID);
                        
                        string FileName = Path.GetFileName(downloadsPath);
                        url = "/"+ FeedID + "/" + FileName;
                        crm_insert_feed_objects(9, FeedID, url, "", fileSize, "2", "0.0");
                        System.IO.File.Delete(downloadsPath);
                        //crm_insert_feed_objects(9, FeedID, url, "", ContentLength, "2", "0.0");
                    }


                    //var downloader = new WhatsAppMediaDownloader();

                    //await downloader.DownloadMediaFile("https://mmg.whatsapp.net/" + mediaUrl, mediaKeyBase64, mediaType, mimeType);

                    //await downloader.DownloadAndDecryptMediaAsync(
                    //    mediaUrl: "https://mmg.whatsapp.net/"+ mediaUrl,              // Direct Path URL
                    //    mediaKeyBase64: mediaKeyBase64, // From message
                    //    mediaType: mediaType,                                    // image, video, etc.
                    //    fileSize:int.Parse(fileSize),                                        // optional but good to have
                    //    outputPathWithoutExt: localFilePath            // output file name (extension is added)
                    //);
                    //if (hasMedia)
                    //{
                    //    string ftpUsername = "";
                    //    string ftpPassword = "";
                    //    string ftpUrl = "";
                    //    DataTable dt = con.GetRecordWithDataTable("select * from ode.dbo.websites where website_id=9");
                    //    if (dt.Rows.Count > 0)
                    //    {
                    //        ftpUsername = dt.Rows[0]["login"].ToString();
                    //        ftpPassword = dt.Rows[0]["password"].ToString();
                    //        ftpUrl = dt.Rows[0]["CDN_Path"].ToString().Replace("https:", "ftp:");
                    //    }
                    //    string downloadsPath = Path.Combine(
                    //                            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    //                        "Downloads"
                    //                        );
                    //    downloadsPath = await DownloadFile(url, downloadsPath);
                    //    byte[] fileContents = System.IO.File.ReadAllBytes(downloadsPath);
                    //    string FileName = Path.GetFileName(downloadsPath);
                    //    int ContentLength = fileContents.Length;
                    //    UploadFileToFtp(downloadsPath, ftpUrl, ftpUsername, ftpPassword, FeedID);

                    //    //crm_insert_feed_objects(9, FeedID, url, "", ContentLength, "2", "0.0");

                    //}


                }
                
                
                
            }
            catch(Exception ex)
            {
                string message = ex.Message;
                con.InsertUpdateCommand("insert into ode.dbo.ZiperLog values('" + data + "',getdate(),'Ziper')");
                con.InsertUpdateCommand("insert into ode.dbo.ZiperLog values('WhatsAppMessage:" + message + "',getdate(),'Ziper')");
            }
            

            return new HttpResponseMessage(HttpStatusCode.OK);

        }

        public void crm_insert_feed_objects(int WebsiteID, string FeedID, string FeedObjectFilePath, string FeedChannelID,
            string FileSize = "0", string ObjectSourceID = "2", string PlayDuration = "0", string VideoType = "Normal video",
            string ObjectID = "0", string AudioReference = "", string videoWidth = "0", string videoHeight = "0", string ObjectText = "")
        {
            con.InsertUpdateCommand("insert into glivebooks.dbo.Folder_testing values('Entry',getdate())");
            string ftp = "ftp://cdn.grapevine.work/grapevine.work";
            string FeedObjectTypeID = "";
            
                string exten = FeedObjectFilePath.Split('.').Last();
                string ObjectTypeID = "5";
                FileDetail _FileDetail_ID = new FileDetail();
                _FileDetail_ID = Get_crm_feed_file_object_type(exten);
                FeedObjectTypeID = _FileDetail_ID.FeedObjectTypeID;
                ObjectTypeID = _FileDetail_ID.ParentFeedObjectTypeID;

            
            if (ObjectSourceID == null || ObjectSourceID == "" || ObjectSourceID == "0")
            {
                ObjectSourceID = "2";
            }
            if (VideoType == "Spin Video")
            {
                FeedObjectTypeID = "50";
            }
            DataTable dt1 = con.GetRecordWithDataTable("select FeedObjectTypeID from glivebooks.dbo.crm_feed where FeedID='" + FeedID + "'");
            string Feed_ObjectTypeID = "0";
            if (dt1.Rows.Count > 0)
            {
                Feed_ObjectTypeID = dt1.Rows[0]["FeedObjectTypeID"].ToString();
            }
            string Filename = "";
            Filename = FeedObjectFilePath.Split('/').Last();
            string extension = Filename.Split('.').Last();
            Filename = Filename.Replace("." + extension, "");
            string VideoHLSPath = "";
            string VideoMPDPath = "";
            decimal duration = 0;
            decimal fileSize = 0;
            if (PlayDuration != null && PlayDuration != "")
            {
                duration = Convert.ToDecimal(PlayDuration);
            }
            if (FileSize != null)
            {
                fileSize = Convert.ToDecimal(FileSize);
            }
            if ("MP4,M4V,MOV,WMV,FLV,AVI,AVCHD,WebM,MKV,m3u8".ToLower().Contains(extension.ToLower()) && Feed_ObjectTypeID != "7" && (duration > 10 || fileSize > 3000000))
            {
                //VideoHLSPath = "/" + FeedID + "/" + Filename + ".m3u8";
                VideoHLSPath = "/" + FeedID + "/" + ObjectID + "/master.m3u8";
                VideoMPDPath = "/" + FeedID + "/" + ObjectID + "/" + Filename + ".mpd";
            }

            if (PlayDuration == null || PlayDuration == "")
            {
                PlayDuration = "0.0";
            }

            dt1 = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insert_feed_objects @WebsiteID='" + WebsiteID + @"',
                            @FeedID='" + FeedID + "',@FeedObjectFilePath=N'" + FeedObjectFilePath + "',@FileSize='" + FileSize + @"',
                            @ObjectSourceID='" + ObjectSourceID + "',@FeedObjectTypeID='" + FeedObjectTypeID + "',@PlayDuration='" + PlayDuration + @"',
                            @ObjectID='" + ObjectID + "',@AudioReference=N'" + AudioReference + "',@VideoHLSPath='" + VideoHLSPath + "',@VideoMPDPath='" + VideoMPDPath + "',@ObjectText='" + ObjectText + "'");
            if (dt1.Rows.Count > 0)
            {
                if (FeedObjectTypeID == "6")
                {
                    if (PlayDuration != null || fileSize > 3000000)
                    {
                        if (ObjectID == "0")
                        {
                            ObjectID = dt1.Rows[0][0].ToString();
                        }

                        if (duration > 10 || fileSize > 3000000)
                        {
                            var CDN_PATH = @"d:\\inetpub\\wwwroot\\cdn.grapevine.work\\www";
                            var ffmpegpath = @"\\ffmpeg\\ffmpeg-4.3.1-2020-10-01-full_build\\bin\\ffmpeg.exe";
                            string ffmpeg_path = CDN_PATH + ffmpegpath;
                            float ratio = 0;
                            if (videoWidth != "0" && videoWidth != null && videoWidth != "" && videoHeight != "0" && videoHeight != null && videoHeight != "")
                            {
                                ratio = crm_feed_get_video_ratio(Convert.ToInt32(videoWidth), Convert.ToInt32(videoHeight));
                            }

                            string BatchFileParametres = "'" + ffmpeg_path + "'" + " " + "'0.00'" + " " + "'" + PlayDuration + "'" + " " + "'" + CDN_PATH + "\\grapevine.work\\" + FeedID + "\\" + ObjectID + "'" + " " + "'" + Filename + ".mp4'" + " " + "'0.00'" + " " + "'0.00'" + " " + "''" + " " + "'" + ObjectID + "'" + " " + "'" + ratio.ToString() + "'";
                            BatchFileParametres = BatchFileParametres.Replace("'", "\"");
                            crm_insert_feed_video_process_jobs(FeedID, ObjectID, "SPINVIDEO.bat", BatchFileParametres, "Insert", "0");
                            string json = new WebClient().DownloadString("https://cdn.grapevine.work/BatchFileApplication/Home/ExecuteBatchFile?FeedID=" + FeedID + "&ObjectID=" + ObjectID);
                        }
                    }
                   
                    string ObjectID1 = dt1.Rows[0][0].ToString();

                    var VideoImagePath = "/" + FeedID + "/" + ObjectID + "/thumbnail.jpg";
                   
                    if (!FeedObjectFilePath.Contains(FeedID + "/" + ObjectID))
                    {
                        VideoImagePath = "";
                    }
                    con.InsertUpdateCommand("exec glivebooks.dbo.crm_insert_feed_objects @WebsiteID='9',@FeedID='" + FeedID + @"'
                                    ,@FeedObjectFilePath=N'',@FileSize='0.0',@ObjectSourceID='',@FeedObjectTypeID='',@PlayDuration='0.0',
                                    @VideoImagePath='" + VideoImagePath + "',@ObjectID='" + ObjectID1 + "',@AudioReference=N'" + AudioReference + "' ");

                }
                Crm_update_Feed_string(FeedID);
            }

            FeedObjectFilePath = FeedObjectFilePath.Replace("/" + FeedID + "/", "/" + FeedChannelID + "/");


            //con.InsertUpdateCommand("delete from glivebooks.dbo.crm_Feed_Temp_File where FeedChannelID='" + FeedChannelID + "' and WebsiteID=9 and filepath like'%" + FeedObjectFilePath + "%'");
        }

        public void Crm_update_Feed_string(string FeedID)
        {
            con.InsertUpdateCommand("exec glivebooks.dbo.Crm_update_Feed_string @WebsiteID='9',@FeedID='" + FeedID + "'");
        }


        public void crm_insert_feed_video_process_jobs(string FeedID, string ObjectID, string BacthFileName, string BatchFileParametres, string ActionType, string BatchStatus)
        {
            con.InsertUpdateCommand("exec glivebooks.dbo.crm_insert_feed_video_process_jobs @FeedID='" + FeedID + "', @ObjectID='" + ObjectID + @"',
                                    @BatchFIleName='" + BacthFileName + "',@BatchFileParameters=N'" + BatchFileParametres + "',@Action='" + ActionType + "',@BatchStatus='" + BatchStatus + "'");
            
        }

        public float crm_feed_get_video_ratio(int width, int height)
        {
            float i = 0;
            DataTable dt = con.GetRecordWithDataTable("select glivebooks.dbo.crm_feed_get_video_ratio(" + width + "," + height + ")");
            if (dt.Rows.Count > 0)
            {
                i = float.Parse(dt.Rows[0][0].ToString());
            }
            return i;
        }

        public FileDetail Get_crm_feed_file_object_type(string Extension)
        {
            FileDetail _FileDetail = new FileDetail();

            DataTable dt = con.GetRecordWithDataTable("select * from  glivebooks.dbo.crm_feed_file_object_type('" + Extension + "')");
            if (dt.Rows.Count > 0)
            {
                _FileDetail.FeedObjectTypeID = dt.Rows[0]["FeedObjectType_ID"].ToString();
                _FileDetail.ParentFeedObjectTypeID = dt.Rows[0]["ParentObjectTypeID"].ToString();
            }
            return _FileDetail;
        }

        static async Task<string> DownloadFile(string url, string outputPath)
        {
            try
            {

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0");

                    var response = await client.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Failed to download. Status: " + response.StatusCode);
                        return "";
                    }

                    byte[] fileBytes = await response.Content.ReadAsByteArrayAsync();

                    // Optional: detect content type or assume one
                    var contentType = response.Content.Headers.ContentType.MediaType;

                    string extension;

                    if (contentType == "image/jpeg" || contentType == "application/octet-stream")
                        extension = ".jpg";
                    else if (contentType == "image/png")
                        extension = ".png";
                    else if (contentType == "video/mp4")
                        extension = ".mp4";
                    else if (contentType == "application/pdf")
                        extension = ".pdf";
                    else
                        extension = ".bin";

                    string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    string localFilePath = Path.Combine(outputPath, $"whatsapp_media_{timestamp}{extension}");

                    System.IO.File.WriteAllBytes(localFilePath, fileBytes);
                    Console.WriteLine("File downloaded to: " + localFilePath);

                    //var response = await client.GetAsync(url);
                    //var contentType = response.Content.Headers.ContentType.MediaType;

                    //string extension;

                    //if (contentType == "image/jpeg" || contentType == "application/octet-stream")
                    //    extension = ".jpg";
                    //else if (contentType == "image/png")
                    //    extension = ".png";
                    //else if (contentType == "video/mp4")
                    //    extension = ".mp4";
                    //else if (contentType == "application/pdf")
                    //    extension = ".pdf";
                    //else
                    //    extension = ".bin";

                    ////string extension = contentType switch
                    ////{
                    ////    "image/jpeg" => ".jpg",
                    ////    "image/png" => ".png",
                    ////    "video/mp4" => ".mp4",
                    ////    "application/pdf" => ".pdf",
                    ////    _ => ".bin" // fallback
                    ////};
                    //string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    //string fileName = $"whatsapp_media{timestamp}" + extension;
                    //string localFilePath = Path.Combine(outputPath, fileName);

                    //var fileBytes = await response.Content.ReadAsByteArrayAsync();
                    //System.IO.File.WriteAllBytes(localFilePath, fileBytes);

                    return localFilePath;
                }
                //using (WebClient client = new WebClient())
                //{
                //    client.DownloadFile(url, outputPath);
                //    Console.WriteLine("Downloaded file successfully.");
                //}
            }
            catch (Exception ex)
            {
                return "";
                Console.WriteLine("Error downloading file: " + ex.Message);
            }
        }

        static void UploadFileToFtp(string filePath, string ftpUrl, string username, string password,string FeedID)
        {
            try
            {
                string FileName = Path.GetFileName(filePath);
                bool checkdir = DoesFtpDirectoryExistYesNo(ftpUrl, FeedID, username, password);
                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUrl + "/" + FeedID + "/" + FileName);
                    request.Method = WebRequestMethods.Ftp.UploadFile;
                    request.Credentials = new NetworkCredential(username, password);
                    request.UsePassive = true;
                    request.UseBinary = true;
                    request.EnableSsl = false;
                    byte[] fileContents = System.IO.File.ReadAllBytes(filePath);
                    request.ContentLength = fileContents.Length;

                    using (Stream requestStream = request.GetRequestStream())
                    {
                        requestStream.Write(fileContents, 0, fileContents.Length);
                    }

                    using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                    {
                        Console.WriteLine($"Upload complete: {response.StatusDescription}");
                        //System.IO.File.Delete(filePath);
                    response.Close();// Optionally delete the file after upload
                }
                //FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                //    response.Close();

                //FileInfo fileInfo = new FileInfo(filePath);
                //string uri = $"{ftpUrl}/{fileInfo.Name}";

                //FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uri);
                //request.Method = WebRequestMethods.Ftp.UploadFile;
                //request.Credentials = new NetworkCredential(username, password);

                //byte[] fileContents = System.IO.File.ReadAllBytes(filePath);
                //request.ContentLength = fileContents.Length;

                //using (Stream requestStream = request.GetRequestStream())
                //{
                //    requestStream.Write(fileContents, 0, fileContents.Length);
                //}

                //using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                //{
                //    Console.WriteLine($"Upload complete: {response.StatusDescription}");
                //    System.IO.File.Delete(filePath); // Optionally delete the file after upload
                //}
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error uploading to FTP: " + ex.Message);
            }
        }

        static bool DoesFtpDirectoryExistYesNo(string host, string dirPath, string UserName, string Password)
        {
            bool isexist = false;
            string[] folders = dirPath.Split('/');
            foreach (var item in folders)
            {
                try
                {
                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(host + "/" + item);

                    request.Credentials = new NetworkCredential(UserName, Password);
                    request.Method = WebRequestMethods.Ftp.ListDirectory;
                    using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                    {
                        host = host + "/" + item;
                        isexist = true;

                    }
                }
                catch (WebException ex)
                {
                    if (ex.Response != null)
                    {
                        FtpWebResponse response = (FtpWebResponse)ex.Response;
                        if (response.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
                        {
                            if (response.StatusDescription.Contains("550 Directory not found."))
                            {
                                isexist = CreateFtpFolderYes(host + "/" + item, UserName, Password);
                                host = host + "/" + item;
                            }

                        }
                    }
                }
            }
            return isexist;
        }
        static bool CreateFtpFolderYes(string path, string UserName, string Password)
        {
            bool IsCreated = true;
            try
            {
                WebRequest request = WebRequest.Create(path);
                request.Method = WebRequestMethods.Ftp.MakeDirectory;
                request.Credentials = new NetworkCredential(UserName, Password);
                using (var resp = (FtpWebResponse)request.GetResponse())
                {
                    Console.WriteLine(resp.StatusCode);
                }
            }
            catch (Exception ex)
            {
                IsCreated = false;
            }
            return IsCreated;
        }
        public void crm_insert_feed_message_app_reference(string ActionType, string ActivityChannelID,string ReceipentID,string Status
            , string MessageID,string SenderID,string ResponseByName,string ResponseByMobileNo,string ResponseByEmail, string AppListingID
            ,string FeedObjectTypeiD,string ReplytoMessageID,string StatusDateTime,string ResponseText,ref string FeedID,string ResponseGroupChannelName)
        {
            string qry = @"declare @FeedID INT = ''" + FeedID + "'';exec glivebooks.dbo.crm_insert_feed_message_app_reference @Action=''" + ActionType + "'',@ActivityChannelID=''" + ActivityChannelID + @"'',
                                    @ReceipentID=''" + ReceipentID + "'',@Status=''" + Status + "'',@MessageID=''" + MessageID + "'',@SenderID=''" + SenderID + @"'',
                                    @ResponseByName=''" + ResponseByName + "'',@ResponseByMobileNo=''" + ResponseByMobileNo + "'',@ResponseByEmail=''" + ResponseByEmail + @"'',
                                    @AppListingID=''" + AppListingID + "'',@FeedObjectTypeiD=''" + FeedObjectTypeiD + "'',@ReplytoMessageID=''" + ReplytoMessageID + @"'',
                                    @StatusDateTime=''" + StatusDateTime + "'',@ResponseText=''" + ResponseText + "'',@ResponseGroupChannelName=''"+ ResponseGroupChannelName + "'',@FeedID=@FeedID OUTPUT; Select @FeedID as FeedID";

            con.InsertUpdateCommand("insert into ode.dbo.ZiperLog values('" + qry + "',getdate(),'Ziper')");
            DataSet ds = con.GetRecordWithDataset(@"declare @FeedID INT = '"+FeedID+"';exec glivebooks.dbo.crm_insert_feed_message_app_reference @Action='" + ActionType + "',@ActivityChannelID='" + ActivityChannelID + @"',
                                    @ReceipentID='" + ReceipentID + "',@Status='" + Status + "',@MessageID='" + MessageID + "',@SenderID='" + SenderID + @"',
                                    @ResponseByName='"+ ResponseByName + "',@ResponseByMobileNo='" + ResponseByMobileNo + "',@ResponseByEmail='" + ResponseByEmail + @"',
                                    @AppListingID='" + AppListingID + "',@FeedObjectTypeiD='" + FeedObjectTypeiD + "',@ReplytoMessageID='"+ ReplytoMessageID + @"',
                                    @StatusDateTime='"+ StatusDateTime + "',@ResponseText='"+ ResponseText + "',@ResponseGroupChannelName='"+ ResponseGroupChannelName + "',@FeedID=@FeedID OUTPUT; Select @FeedID as FeedID");
            var dt = ds.Tables[ds.Tables.Count-1];
            if (dt.Rows.Count > 0)
            {
                FeedID= dt.Rows[0]["FeedID"].ToString();
            }
        }

        public class DataObject
        {
            public string url { get; set; }
            public string mime_type { get; set; }
            public string sha256 { get; set; }
            public string file_size { get; set; }
            public string id { get; set; }
            public string messaging_product { get; set; }
        }
        private static DateTime Epoch2UTCNow(int epoch)
        {
            return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(epoch).ToLocalTime();
        }

        // PUT api/<controller>/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE api/<controller>/5
        public void Delete(int id)
        {
        }
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Change
        {
            public Value value { get; set; }
            public string field { get; set; }
        }

        public class Contact
        {
            public Profile profile { get; set; }
            public string wa_id { get; set; }
        }

        public class Entry
        {
            public string id { get; set; }
            public List<Change> changes { get; set; }
        }

        public class Error
        {
            public int code { get; set; }
            public string title { get; set; }
        }

        public class Message
        {
            public string from { get; set; }
            public string id { get; set; }
            public string timestamp { get; set; }
            public List<Error> errors { get; set; }
            public string type { get; set; }
            public Texts text { get; set; }
            public Context context { get; set; }
            public Files image { get; set; }
            public Files video { get; set; }
            public Files document { get; set; }
            public Files location { get; set; }
            public List<Contacts> contacts { get; set; }
        }
        
        public class Texts
        {
            public string body { get; set; }
        }
        public class Context
        {
            public string from { get; set; }
            public string id { get; set; }
        }
        public class Files
        {
            public string caption { get; set; }
            public string id { get; set; }
            public string sha256 { get; set; }
            public string mime_type { get; set; }
            public string filename { get; set; }
            public string latitude { get; set; }
            public string longitude { get; set; }
            public string name { get; set; }
            public string url { get; set; }
            
        }
        public class ProjectDetail
        {
            public string Project_Name { get; set; }
            public string Site_Address { get; set; }
            public string Lattitude { get; set; }
            public string Longitude { get; set; }
            public string ContactID { get; set; }
            public string dob_formatted { get; set; }
            public string email { get; set; }
            public string full_name { get; set; }
            public string mobile { get; set; }

        }
        public class Contacts
        {
            public List<ContactPhone> phones { get; set; }
            public ContactName name { get; set; }
            public ContactOrg org { get; set; }
        }
        public class ContactPhone
        {
            public string phone { get; set; }
            public string wa_id { get; set; }
            public string type { get; set; }
        }
        public class ContactName
        {
            public string first_name { get; set; }
            public string last_name { get; set; }
            public string formatted_name { get; set; }
        }
        public class ContactOrg
        {
            public string company { get; set; }
        }
        public class Metadata
        {
            public string display_phone_number { get; set; }
            public string phone_number_id { get; set; }
        }

        public class Profile
        {
            public string name { get; set; }
        }

        public class JsonObj
        {
            public string instance_id { get; set; }
            public string @event { get; set; }
            public List<Entry> entry { get; set; }
        }

        public class Value
        {
            public string messaging_product { get; set; }
            public string @event { get; set; }
            public string message_template_id { get; set; }
            public string message_template_name { get; set; }
            public string message_template_language { get; set; }
            public string reason { get; set; }
            public Metadata metadata { get; set; }
            public List<Contact> contacts { get; set; }
            public List<Message> messages { get; set; }
            public List<statuses> statuses { get; set; }
        }
        public class statuses
        {
            public string id { get; set; }
            public string status { get; set; }
            public string timestamp { get; set; }
            public string recipient_id { get; set; }
        }


    }
}