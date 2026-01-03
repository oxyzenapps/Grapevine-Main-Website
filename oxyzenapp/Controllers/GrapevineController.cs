
using System.Web.Mvc;
using System.Data;
using OxyzenHomes;
using OxyzenHomes.Models;
using OxyzenHomes.Framework;

using oxyzenapp.Framework;
using L4sms;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Microsoft.Ajax.Utilities;
using System.Text.RegularExpressions;
using System.Net.Http;
using System.Net.Http.Headers;
using oxyzenapp.Models;
using Newtonsoft.Json;
using System.Text;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using iTextSharp.tool.xml.html.head;
using System.Net;
using iTextSharp.text.pdf.parser.clipper;
using PubnubApi;
using static Google.Apis.YouTube.v3.YouTubeService;
using Tweetinvi.Core.Events;
using System.IO;

namespace oxyzenapp.Controllers
{
    public class GrapevineController : Controller
    {
        public smslabella _objsms = new smslabella();
        public const string Oxyzenapplicant_id = "Oxyzen.Applicant_id";
        public const string OxyzenUserType = "Oxyzen.UserType";
        public const string OxyzenUserTypeID = "Oxyzen.UserTypeID";
        public const string OxyzenUserEntityFeedChannelID = "Oxyzen.UserEntityFeedChannelID";
        private cookies _cookies = new cookies();
        private ConnnectionMaster con = new ConnnectionMaster();
        AmazonUploader myUploader = new AmazonUploader();
        CustomerEntity obj = new CustomerEntity();
        workplaceController _workplace = new workplaceController();
        YouTubeController _youTube = new YouTubeController();
        ThreadsService _threadsService = new ThreadsService();
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly InstagramBusinessApi _instagramService = new InstagramBusinessApi();
        public ActionResult Index(string ContactID, string AgencyID, string DeveloperID)
        {

            Feed_Channel_List Feed_Channel_List = new Feed_Channel_List();
            List<Feed_Channel_List> _Feed_Channel_List = new List<Feed_Channel_List>();
            List<AllFeeds> _AllFeeds = new List<AllFeeds>();
            List<EntityList> _List_EntityList = new List<EntityList>();
            
            var EntityID1 = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenUserType));
            var ssn = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id));
            var EntityFeedChannelID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenUserEntityFeedChannelID));
            
            if (EntityID1 == null)
            {
                EntityID1 = "";
            }
            if (ssn == null || ssn == "null" || ssn == "" || ssn == "undefined")
            {
                return RedirectToAction("GrapevineLogin");
            }
            List<Feed_By> _List_FeedBy = new List<Feed_By>();
            string FeedBy = "";
            string FeedID = "0";
            string ObjectTypeID = "0";

            //if (ssn == "APL-5")
            //{
            //    // ContactID = "APL-5";
            //    //FeedID = "278225";
            //    ObjectTypeID = "50";
            //}

            if (ssn == "APL-82901")
            {
                ObjectTypeID = "20";
            }
            
            //UserPreferences _UserPreference = new UserPreferences();
            //_UserPreference = _workplace.GetUserSavedPreferences();
            //Feed_Channel_List._UserPreferences = _UserPreference;
            //DataTable dt = con.GetRecordWithDataTable("select * from glivebooks.dbo.crm_feedby");
            //if (dt.Rows.Count > 0)
            //{
            //    for (int i = 0; i < dt.Rows.Count; i++)
            //    {
            //        _List_FeedBy.Add(new Feed_By()
            //        {
            //            FeedBy_ID = dt.Rows[i]["FeedBy_ID"].ToString(),
            //            FeedByDescription = dt.Rows[i]["FeedByDescription"].ToString(),
            //            FeedChannelID = "0",
            //        });
            //        if (dt.Rows[i]["FeedBy_ID"].ToString() == _UserPreference.FeedByID)
            //        {
            //            FeedBy = dt.Rows[i]["FeedByDescription"].ToString();
            //        }
            //    }
            //}
            //Feed_Channel_List._UserPreferences.FeedByDescription = FeedBy;
            //Feed_Channel_List.EntityFeedChannelID = _UserPreference.LastUsedEntityFeedChannelID;
            Feed_Channel_List.EntityID = EntityID1;
            //Feed_Channel_List._List_Feed_By = _List_FeedBy;
            //Feed_Channel_List._UserPreferences = _UserPreference;
            Feed_Channel_List._crm_FeedChannelParticipantType = _workplace.GetGroupEntityCount(ssn, EntityFeedChannelID, "0", "0");

            Feed_Channel_List._List_Crm_FeedVisiblity = _workplace.Get_Crm_FeedVisiblity();
            Feed_Channel_List._Currency = _workplace.bind_Currency_Country();

            List<Framework.loginInfo> loginInfo = new List<Framework.loginInfo>();
            loginInfo = obj.retrivelogininfo();
            Feed_Channel_List.loginInfo = loginInfo;
            if(loginInfo.Count == 0)
            {
                return RedirectToAction("GrapevineLogin", "workplace", new { area = "" });
            }
            else  if ( loginInfo.Count > 0 && (loginInfo[0].email.Trim() == "" || loginInfo[0].name.Trim() == "" || loginInfo[0].image.Trim() == ""))
            {
                return RedirectToAction("GrapevineLogin", "workplace", new { area = "" });
            }

            else
            {
                return View(Feed_Channel_List);
            }
        }

        public async Task<ActionResult> GoogleLogin(string LoginType)
        {
            string result = GetClientSecrets("6");
            string[] obj = result.Split('|');

            var clientId = obj[0];
            var clientSecret = obj[1];

            var redirectUri = GoogleAuthConfig.redirectUri; // Your app's redirect URI

            var scope = GoogleAuthConfig.scope;
            var responseType = GoogleAuthConfig.responseType;
            var accessType = GoogleAuthConfig.accessType; // Important to get a refresh token

            if (LoginType == "Google Profile")
            {
                redirectUri = GoogleProfileAuthConfig.redirectUri; // Your app's redirect URI

                scope = GoogleProfileAuthConfig.scope;
                responseType = GoogleProfileAuthConfig.responseType;
                accessType = GoogleProfileAuthConfig.accessType; // Important to get a refresh token
            }

            var authUrl = $"https://accounts.google.com/o/oauth2/v2/auth?" +
                          $"client_id={clientId}&" +
                          $"redirect_uri={Uri.EscapeDataString(redirectUri)}&" +
                          $"response_type={responseType}&" +
                          $"scope={Uri.EscapeDataString(scope)}&" +
                          $"access_type={accessType}&" +
                          $"prompt=consent";

            //return Redirect(authUrl);
            return Json(authUrl, JsonRequestBehavior.AllowGet);
        }

        public string GetClientSecrets(string Social_Media_Id)
        {
            string result = "";
            DataTable dt = con.GetRecordWithDataTable("select AppSecret,APPID from Websites_SocialMedia_ID where website_id=9 and Social_Media_Id='" + Social_Media_Id + "' ");
            if (dt.Rows.Count > 0)
            {
                result = dt.Rows[0]["APPID"].ToString() + "|" + dt.Rows[0]["AppSecret"].ToString();
            }
            return result;
        }

        public async Task<ActionResult> AuthCallback(string code,string LoginType)
        {
            string result = GetClientSecrets("6");
            string[] obj = result.Split('|');

            var clientId = obj[0];
            var clientSecret = obj[1];
            var redirectUri = GoogleAuthConfig.redirectUri;

            if (LoginType == "Google Profile")
            {
                redirectUri = GoogleProfileAuthConfig.redirectUri; 
            }
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var tokenResponse = await httpClient.PostAsync("https://oauth2.googleapis.com/token", new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    {"code", code},
                    {"client_id", clientId},
                    {"client_secret", clientSecret},
                    {"redirect_uri", redirectUri},
                    {"grant_type", "authorization_code"}
                }));

                    var content = await tokenResponse.Content.ReadAsStringAsync();
                    return Json(content, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }

            // Parse access_token and refresh_token here

            //return Content($"OAuth response: {content}");
        }

        public async Task<ActionResult> GetGoogleUserInfo(string accessToken)
        {
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await httpClient.GetAsync("https://www.googleapis.com/oauth2/v3/userinfo");
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                return Json(content, JsonRequestBehavior.AllowGet);
            }

        }

        public async Task<ActionResult> PostOnSocialMediaGroup(string SocialMediaPostID)
        {
            string PostID = "";
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.[crm_insert_update_crm_social_media_social_posts] @ActionType = 'Get',
                                                @SocialPostID = '" + SocialMediaPostID + "'");
            if (dt.Rows.Count > 0)
            {
                //int GroupID = Convert.ToInt32(dt.Rows[0]["GroupID"].ToString());
                string FeedID = dt.Rows[0]["GrapevineFeedID"].ToString();
                string LoginContactID = dt.Rows[0]["FeedByContactid"].ToString();
                Feed_Channel_List _Feed_Channel_List = new Feed_Channel_List();
                _Feed_Channel_List = _workplace.GetAllFeedsDetails("", "0", "9", LoginContactID, "", "",
                    "", "1", FeedID, "", "", "", "", "",
                    "", "0", "", "", "", "", "");
                
                //if (GroupID > 0)
                //{
                //    DataTable dtGroup = insert_update_crm_social_media_group_connections("Get", "0", "0", GroupID.ToString(),
                //                                                      "0", "");
                //    PostID = await ShareToSocialMedia(dtGroup, _Feed_Channel_List._AllFeeds[0], SocialMediaPostID);
                //}
                //else
                //{
                    PostID = await ShareToSocialMedia(dt, _Feed_Channel_List._AllFeeds[0], SocialMediaPostID);
                //}


            }
            return Json(PostID, JsonRequestBehavior.AllowGet);
        }


        public async Task<string> ShareToSocialMedia(DataTable SocialApps, AllFeeds _allFeeds, string SocialPostID)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            string PostID = "";
            var FeedObjectType = "";
            var MediaLink = "";
            var FeedText = "";
            var FBApi = "/me/feed";
            string IgMediaType = "";
            var obj = _allFeeds;
            FeedText = obj.FeedText;
            FeedObjectType = obj.FeedObjectType;
            if (obj.MediaShow)
            {
                if (FeedObjectType == "Photo" || FeedObjectType == "Media")
                {
                    
                    if (obj._FeedObjectFilePath[0].FeedObjectType == "Photo"
                        || FeedObjectType == "Photo"
                        || obj._FeedObjectFilePath[0].FeedObjectType == "Video Clip"
                        || obj._FeedObjectFilePath[0].FeedObjectType == "Short Videos")
                    {
                        MediaLink = obj._FeedObjectFilePath[0].FeedObjectFilePath;
                        FeedObjectType = obj._FeedObjectFilePath[0].FeedObjectType;
                        if (FeedObjectType == "Video Clip" || FeedObjectType == "Short Videos")
                        {
                            IgMediaType = "Video";
                            MediaLink = obj._FeedObjectFilePath[0].OriginalFeedObjectFilePath;
                        }
                        else if(FeedObjectType == "Photo") 
                        {
                            IgMediaType = "Image";
                        }
                    }

                    FBApi = "/me/photos";
                }
                else if (FeedObjectType == "Doc")
                {
                    FBApi = "/me/photos";
                    MediaLink = obj._FeedObjectFilePath[0].FeedObjectFilePath;
                }
                else if (FeedObjectType == "Video Clip" || FeedObjectType == "Short Videos")
                {
                    FBApi = "/me/photos";
                    IgMediaType = "Video";
                    MediaLink = obj._FeedObjectFilePath[0].FeedObjectFilePath;
                }
            }


            if (SocialApps.Rows.Count > 0)
            {
                for (int i = 0; i < SocialApps.Rows.Count; i++)
                {
                    string access_token = "";
                    
                    string PageID = SocialApps.Rows[i]["Page_ID"].ToString();
                    string social_media_name = SocialApps.Rows[i]["social_media_name"].ToString();
                    string SocialMediaID = SocialApps.Rows[i]["SocialMediaID"].ToString();
                    string FeedChannelID = SocialApps.Rows[i]["FeedChannelID"].ToString();
                    var SocialMediaSystemID = SocialApps.Rows[i]["socialmediasystemid"].ToString();
                    if (social_media_name == "Facebook")
                    {
                        PostID = "";
                        access_token = SocialApps.Rows[i]["access_token"].ToString();
                        if (FeedObjectType == "Video Clip" || FeedObjectType == "Short Videos")
                        {
                            IgMediaType = "Video";
                            PostID = await UploadLargeVideoAsync(PageID, access_token, MediaLink, FeedText);
                            //PostID = await PostVideoOnFacebookPage(PageID, access_token, MediaLink, FeedText);
                        }
                        else if (FeedObjectType == "Doc" || FeedObjectType == "Photo")
                        {
                            if(FeedObjectType == "Photo")
                            {
                                IgMediaType = "Image";
                            }                            
                            PostID = await PostPhotoToFacebookPage(PageID, access_token, FeedText, MediaLink);
                        }
                        else
                        {
                            PostID = await PostTextToFacebookPage(PageID, access_token, FeedText);
                        }
                        string[] res = PostID.Split('!');
                        string responseMsg = "Success";
                        int response = Convert.ToInt16(res[0]);
                        PostID = res[1];
                        if (response == 0)
                        {
                            responseMsg = PostID;
                            if (String.IsNullOrEmpty(responseMsg))
                            {
                                responseMsg = "Error";
                            }
                            response = -1;
                        }
                        crm_insert_update_crm_social_media_social_posts("Post Update", FeedChannelID, "0", "", SocialMediaID, SocialMediaSystemID,
                                            _allFeeds.FeedID, "", SocialPostID, PostID, response.ToString(), responseMsg);
                    }
                    else if (social_media_name == "Linkedin")
                    {
                        var accessToken = SocialApps.Rows[i]["contact_social_access_token"].ToString();
                        
                        var author = "urn:li:person:" + SocialMediaSystemID;
                        PostID = "";
                        if (FeedObjectType == "Text")
                        {
                            PostID = await TextPostLinkedIn(accessToken, FeedText, author);
                        }
                        else if (FeedObjectType == "Photo")
                        {
                            PostID = await PostImageToLinkedIn(accessToken, MediaLink, author, FeedText);
                        }
                        else if (FeedObjectType == "Video Clip" || FeedObjectType == "Short Videos")
                        {
                            PostID = await PostVideoToLinkedIn(accessToken, MediaLink, author, FeedText);
                        }
                        string[] res = PostID.Split('!');
                        string responseMsg = "Success";
                        int response = Convert.ToInt16(res[0]);
                        PostID = res[1];
                        if (response == 0)
                        {
                            responseMsg = PostID;
                            if (String.IsNullOrEmpty(responseMsg))
                            {
                                responseMsg = "Error";
                            }
                            response = -1;
                        }
                        crm_insert_update_crm_social_media_social_posts("Post Update", FeedChannelID, "0", "", SocialMediaID, SocialMediaSystemID,
                                            _allFeeds.FeedID, "", SocialPostID, PostID, response.ToString(), responseMsg);
                    }
                    else if (social_media_name == "YouTube")
                    {
                        var accessToken = SocialApps.Rows[i]["contact_social_access_token"].ToString();
                        
                         PostID = "";
                        string response = "-1";
                        string responseMsg = "Success";
                        if (FeedObjectType == "Video Clip" || FeedObjectType == "Short Videos")
                        {
                            
                            response = await _youTube.UploadYouTubeVideoAsync(accessToken, MediaLink, FeedText, FeedText);
                            try
                            {
                                var json = JObject.Parse(response);
                                PostID = json["id"]?.ToString();
                                response = "1";
                                responseMsg = PostID;
                                if (String.IsNullOrEmpty(responseMsg))
                                {
                                    responseMsg = "Error";
                                }
                            }
                            catch(Exception ex)
                            {
                                response = "-1";
                                responseMsg = ex.Message;
                            }
                            
                        }

                        crm_insert_update_crm_social_media_social_posts("Post Update", FeedChannelID, "0", "", SocialMediaID, SocialMediaSystemID,
                                            _allFeeds.FeedID, "", SocialPostID, PostID, response, responseMsg);
                    }
                    else if (social_media_name == "X (Twitter)")
                    {
                        var accessToken = SocialApps.Rows[i]["contact_social_access_token"].ToString();
                        
                        PostID = "";
                        //if (FeedObjectType == "Text")
                        //{
                           PostID = await PostTextTweetWithOAuth2(FeedText, accessToken);
                        //}
                        string[] res = PostID.Split('!');
                        string responseMsg = "";
                        int response = Convert.ToInt16(res[0]);
                        PostID = res[1];
                        if (response == 0)
                        {
                            responseMsg = PostID;
                            if (String.IsNullOrEmpty(responseMsg))
                            {
                                responseMsg = "Error";
                            }
                            response = -1;
                        }
                        crm_insert_update_crm_social_media_social_posts("Post Update", FeedChannelID, "0", "", SocialMediaID, SocialMediaSystemID,
                                             _allFeeds.FeedID, "", SocialPostID, PostID, response.ToString(), responseMsg);
                    }
                    else if(social_media_name == "Instagram")
                    {
                        var accessToken = SocialApps.Rows[i]["contact_social_access_token"].ToString();
                        PostID = await _instagramService.CreatePostAsync(SocialMediaSystemID, accessToken, MediaLink, FeedText, IgMediaType);
                        string[] res = PostID.Split('!');
                        string responseMsg = "Success";
                        int response = Convert.ToInt16(res[0]);
                        PostID = res[1];
                        if (response == 0)
                        {
                            responseMsg = PostID;
                            if (String.IsNullOrEmpty(responseMsg))
                            {
                                responseMsg = "Error";
                            }
                            response = -1;
                        }
                        crm_insert_update_crm_social_media_social_posts("Post Update", FeedChannelID, "0", "", SocialMediaID, SocialMediaSystemID,
                                             _allFeeds.FeedID, "", SocialPostID, PostID, response.ToString(), responseMsg);
                    }
                    else if(social_media_name == "Threads")
                    {
                        var accessToken = SocialApps.Rows[i]["contact_social_access_token"].ToString();

                        
                        PostID = "";
                        if (FeedObjectType == "Text")
                        {
                            PostID = await _threadsService.PostTextThreadAsync(SocialMediaSystemID,accessToken, FeedText);
                        }
                        else if (FeedObjectType == "Photo")
                        {
                            PostID = await _threadsService.PostImageThreadAsync(SocialMediaSystemID,accessToken, MediaLink, FeedText);
                        }
                        else if (FeedObjectType == "Video Clip" || FeedObjectType == "Short Videos")
                        {
                            PostID = await _threadsService.PostVideoThreadAsync(SocialMediaSystemID,accessToken, MediaLink, FeedText);
                        }
                        string[] res = PostID.Split('!');
                        string responseMsg = "Success";
                        int response = Convert.ToInt16(res[0]);
                        PostID = res[1];
                        if (response == 0)
                        {
                            responseMsg = PostID;
                            if (String.IsNullOrEmpty(responseMsg))
                            {
                                responseMsg = "Error";
                            }
                            response = -1;
                        }
                        crm_insert_update_crm_social_media_social_posts("Post Update", FeedChannelID, "0", "", SocialMediaID, SocialMediaSystemID,
                                            _allFeeds.FeedID, "", SocialPostID, PostID, response.ToString(), responseMsg);
                    }
                }
            }
            return PostID;
        }

        public DataTable crm_insert_update_crm_social_media_social_posts(string ActionType, string FeedChannelID, string GroupID, string SocialMediaConnectionID,
                            string SocialMediaID, string SocialMediaSystemID, string GrapevineFeedID, string SchedueledDateTime, string SocialPostID, string PostID,
                            string PostStatus, string PostStatusError)
        {
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.crm_insert_update_crm_social_media_social_posts @ActionType='" + ActionType + @"',
                            @FeedChannelID='" + FeedChannelID + "',@GroupID='" + GroupID + "',@SocialMediaConnectionID='" + SocialMediaConnectionID + @"',
                            @SocialMediaID='" + SocialMediaID + "',@SocialMediaSystemID='" + SocialMediaSystemID + "',@GrapevineFeedID ='" + GrapevineFeedID + @"',
                            @SchedueledDateTime='" + SchedueledDateTime + "' ,@SocialPostID='" + SocialPostID + "',@PostID='" + PostID + @"',
                            @PostStatus ='" + PostStatus + "' ,@PostStatusError='" + PostStatusError + "'");
            return dt;
        }

        public async Task<string> PostTextToFacebookPage(string PageID, string AccessToken, string FeedText)
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string pageId = PageID;
            string pageAccessToken = AccessToken;
            string message = FeedText;
            try
            {
                using (var client = new HttpClient())
                {
                    var postUrl = $"https://graph.facebook.com/{pageId}/feed";

                    var parameters = new FormUrlEncodedContent(new[]
                    {
                new KeyValuePair<string, string>("message", message),
                new KeyValuePair<string, string>("access_token", pageAccessToken)
            });

                    var response = await client.PostAsync(postUrl, parameters);
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var json = JObject.Parse(responseContent);
                    string videoId = json["id"]?.ToString();
                    if (response.IsSuccessStatusCode)
                    {
                        return "1!" + videoId;
                    }
                    else
                    {
                        return "0!" + responseContent;
                    }
                }
            }
            catch(Exception ex)
            {
                return "0!" + ex.Message;
            }
            
        }
        public async Task<string> PostPhotoToFacebookPage(string PageID, string AccessToken, string FeedText, string FileUrl)
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string pageId = PageID;
            string pageAccessToken = AccessToken;
            string imageUrl = FileUrl;
            string caption = FeedText;

            try
            {
                using (var client = new HttpClient())
                {
                    var url = $"https://graph.facebook.com/{pageId}/photos";

                    var parameters = new FormUrlEncodedContent(new[]
                    {
                    new KeyValuePair<string, string>("url", imageUrl), // Or use "source" for binary upload
                    new KeyValuePair<string, string>("caption", caption),
                    new KeyValuePair<string, string>("access_token", pageAccessToken)
                });

                    var response = await client.PostAsync(url, parameters);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    var json = JObject.Parse(responseContent);
                    string videoId = json["id"]?.ToString();
                    if (response.IsSuccessStatusCode)
                    {
                        return "1!" + videoId;
                    }
                    else
                    {
                        return "0!"+responseContent;
                    }
                }
            }
            catch(Exception ex)
            {
                return "0!" + ex.Message;
            }
            
        }

        public async Task<string> UploadLargeVideoAsync(string pageId, string accessToken, string fileUrl, string feedText)
        {
            string tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".mp4");

            // Step 1: Download file to disk (streaming)
            using (var httpClient = new HttpClient { Timeout = TimeSpan.FromMinutes(60) })
            using (var response = await httpClient.GetAsync(fileUrl, HttpCompletionOption.ResponseHeadersRead))
            {
                response.EnsureSuccessStatusCode();
                using (var fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    await response.Content.CopyToAsync(fs);
                }
            }

            FileInfo fi = new FileInfo(tempPath);
            long fileSize = fi.Length;

            // Step 2: Start upload session
            using (var client = new HttpClient())
            {
                var startData = new MultipartFormDataContent
        {
            { new StringContent("start"), "upload_phase" },
            { new StringContent(fileSize.ToString()), "file_size" },
            { new StringContent(accessToken), "access_token" }
        };

                var startResp = await client.PostAsync($"https://graph-video.facebook.com/v20.0/{pageId}/videos", startData);
                string startJsonText = await startResp.Content.ReadAsStringAsync();
                var startJson = JObject.Parse(startJsonText);

                string sessionId = startJson["upload_session_id"]?.ToString();
                long startOffset = (long)startJson["start_offset"];
                long endOffset = (long)startJson["end_offset"];

                // Step 3: Upload chunks directly from file
                using (var fs = new FileStream(tempPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    while (true)
                    {
                        int chunkSize = (int)(endOffset - startOffset);
                        byte[] buffer = new byte[chunkSize];
                        fs.Seek(startOffset, SeekOrigin.Begin);
                        int bytesRead = await fs.ReadAsync(buffer, 0, chunkSize);

                        using (var form = new MultipartFormDataContent
        {
            { new ByteArrayContent(buffer, 0, bytesRead), "video_file_chunk", "chunk.mp4" }
        })
                        {
                            var transferResp = await client.PostAsync(
                                $"https://graph-video.facebook.com/v20.0/{pageId}/videos?upload_phase=transfer&upload_session_id={sessionId}&start_offset={startOffset}&access_token={accessToken}",
                                form);

                            var transferJson = JObject.Parse(await transferResp.Content.ReadAsStringAsync());
                            startOffset = (long)transferJson["start_offset"];
                            endOffset = (long)transferJson["end_offset"];

                            if (startOffset == endOffset)
                                break;
                        }
                    }
                } // <-- file stream closes and disposes here

                // Step 4: Finish upload (now you can safely delete)
                var finishResp = await client.PostAsync(
                    $"https://graph-video.facebook.com/v20.0/{pageId}/videos?upload_phase=finish&upload_session_id={sessionId}&title=PageVideo&description={Uri.EscapeDataString(feedText)}&access_token={accessToken}",
                    null);

                string finishJson = await finishResp.Content.ReadAsStringAsync();

                
                // Safe delete (now the temp file is closed)
                try { System.IO.File.Delete(tempPath); } catch { /* handle if still locked */ }
                return finishJson;

            }
        }


        //public async Task<string> UploadLargeVideoAsync(string pageId, string accessToken, string fileUrl, string FeedText)
        //{
        //    string tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".mp4");

        //    // Step 1: Download file to disk (streaming)
        //    using (var httpClient = new HttpClient { Timeout = TimeSpan.FromMinutes(30) })
        //    using (var response = await httpClient.GetAsync(fileUrl, HttpCompletionOption.ResponseHeadersRead))
        //    using (var fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true))
        //    {
        //        await response.Content.CopyToAsync(fs);
        //        fs.Dispose();
        //    }

        //    FileInfo fi = new FileInfo(tempPath);
        //    long fileSize = fi.Length;
        //    //long fileSize = 419430400; // 400 MB for testing
        //    // Step 2: Start upload session
        //    using (var client = new HttpClient())
        //    {
        //        var content = new MultipartFormDataContent
        //            {
        //                { new StringContent("start"), "upload_phase" },
        //                { new StringContent(fileSize.ToString()), "file_size" },
        //                { new StringContent(accessToken), "access_token" }
        //        };

        //        var response = await client.PostAsync($"https://graph-video.facebook.com/v20.0/{pageId}/videos", content);
        //        var startJson = await response.Content.ReadAsStringAsync();
        //        var json = JObject.Parse(await response.Content.ReadAsStringAsync());
        //        //return startJson;
        //        string sessionId = json["upload_session_id"]?.ToString();
        //        long startOffset = (long)json["start_offset"];
        //        long endOffset = (long)json["end_offset"];

        //        // Step 3: Upload chunks directly from file
        //        using (var fs = new FileStream(tempPath, FileMode.Open, FileAccess.Read))
        //        {
        //            while (true)
        //            {
        //                int chunkSize = (int)(endOffset - startOffset);
        //                byte[] buffer = new byte[chunkSize];
        //                fs.Seek(startOffset, SeekOrigin.Begin);
        //                int bytesRead = await fs.ReadAsync(buffer, 0, chunkSize);

        //                using (var form = new MultipartFormDataContent
        //                                {
        //                                    { new ByteArrayContent(buffer, 0, bytesRead), "video_file_chunk", "chunk.mp4" }
        //                                })
        //                {
        //                    var transferResp = await client.PostAsync(
        //                        $"https://graph-video.facebook.com/v20.0/{pageId}/videos?upload_phase=transfer&upload_session_id={sessionId}&start_offset={startOffset}&access_token={accessToken}",
        //                        form);
        //                    var transferJson = JObject.Parse(await transferResp.Content.ReadAsStringAsync());
        //                    startOffset = (long)transferJson["start_offset"];
        //                    endOffset = (long)transferJson["end_offset"];

        //                    if (startOffset == endOffset)
        //                        break;
        //                }
        //            }

        //            // Step 4: Finish upload
        //            var finishResp = await client.PostAsync(
        //                $"https://graph-video.facebook.com/v20.0/{pageId}/videos?upload_phase=finish&upload_session_id={sessionId}&title={Uri.EscapeDataString(FeedText)}&description={Uri.EscapeDataString(FeedText)}&access_token={accessToken}",
        //                null);
        //            string finishJson = await finishResp.Content.ReadAsStringAsync();

        //            // Clean up temp file
        //            System.IO.File.Delete(tempPath);

        //            return finishJson;
        //        }
        //    }
        //}


        //public async Task<string> UploadLargeVideoAsync(string PageID, string AccessToken, string FileUrl, string FeedText)
        //    //(string pageId, string accessToken, string videoUrl, string title, string description)
        //{
        //    using (var httpClient = new HttpClient())
        //    {
        //        // Step 1: Download file
        //        var fileBytes = await httpClient.GetByteArrayAsync(FileUrl);
        //        long fileSize = fileBytes.Length;

        //        // Step 2: Start session
        //        var content = new MultipartFormDataContent
        //            {
        //                { new StringContent("start"), "upload_phase" },
        //                { new StringContent(fileSize.ToString()), "file_size" },
        //                { new StringContent(AccessToken), "access_token" }
        //            };

        //        var response = await httpClient.PostAsync($"https://graph-video.facebook.com/v20.0/{PageID}/videos", content);
        //        var startJson = await response.Content.ReadAsStringAsync();
        //        var json = JObject.Parse(await response.Content.ReadAsStringAsync());
        //        return startJson;
        //        string sessionId = json["upload_session_id"]?.ToString();
        //        long startOffset = (long)json["start_offset"];
        //        long endOffset = (long)json["end_offset"];


        //        // Step 3: Transfer chunks
        //        while (true)
        //        {
        //            int chunkSize = (int)(endOffset - startOffset);
        //            byte[] chunk = new byte[chunkSize];
        //            Buffer.BlockCopy(fileBytes, (int)startOffset, chunk, 0, chunkSize);

        //            using (var form = new MultipartFormDataContent() {
        //                { new ByteArrayContent(chunk), "video_file_chunk", "chunk.mp4" }
        //              })
        //            {
        //                var transferResp = await httpClient.PostAsync(
        //                    $"https://graph-video.facebook.com/v20.0/{PageID}/videos?upload_phase=transfer&upload_session_id={sessionId}&start_offset={startOffset}&access_token={AccessToken}",
        //                    form);
        //                var transferJson = JObject.Parse(await transferResp.Content.ReadAsStringAsync());
        //                startOffset = (long)transferJson["start_offset"];
        //                endOffset = (long)transferJson["end_offset"];

        //                if (startOffset == endOffset)
        //                    break; // done uploading
        //            }
        //        }

        //        // Step 4: Finish
        //        var finishResp = await httpClient.PostAsync(
        //            $"https://graph-video.facebook.com/v20.0/{PageID}/videos?upload_phase=finish&upload_session_id={sessionId}&title={Uri.EscapeDataString(FeedText)}&description={Uri.EscapeDataString(FeedText)}&access_token={AccessToken}",
        //            null);
        //        var finishJson = await finishResp.Content.ReadAsStringAsync();

        //        return finishJson;
        //    }
        //}

        public async Task<string> PostVideoOnFacebookPage(string PageID, string AccessToken, string FileUrl, string FeedText)
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string pageId = PageID;
            string pageAccessToken = AccessToken;
            string videoUrl = FileUrl; // Replace with actual video URL
            string title = FeedText;
            string description = "Video uploaded via binary stream from URL";

            // Step 1: Download the video from the URL
            byte[] videoBytes;
            using (var httpClient = new HttpClient())
            {
                try
                {
                    videoBytes = await httpClient.GetByteArrayAsync(videoUrl);
                }
                catch (Exception ex)
                {
                    return "0!" + ex.Message;
                }
            }

            // Step 2: Upload to Facebook as binary
            using (var fbClient = new HttpClient())
            using (var content = new MultipartFormDataContent())
            {
                var byteArrayContent = new ByteArrayContent(videoBytes);
                content.Add(byteArrayContent, "source", "video.mp4"); // Give the file a name
                content.Add(new StringContent(title), "title");
                content.Add(new StringContent(description), "description");
                content.Add(new StringContent(pageAccessToken), "access_token");

                string uploadUrl = $"https://graph.facebook.com/{pageId}/videos";

                var response = await fbClient.PostAsync(uploadUrl, content);
                var responseBody = await response.Content.ReadAsStringAsync();
                var json = JObject.Parse(responseBody);
                string videoId = json["id"]?.ToString();

                if (response.IsSuccessStatusCode)
                    return "1!" + videoId;
                else
                    return "0!" + responseBody;
            }
        }

        public async Task<string> TextPostLinkedIn(string accessToken, string Text, string authorUrn)
        {
            // Prepare the payload
            var postContent = new UGCPostRequest
            {
                Author = authorUrn,
                LifecycleState = "PUBLISHED",
                SpecificContent = new SpecificContent
                {
                    ShareContent = new ShareContent
                    {
                        ShareCommentary = new ShareCommentary
                        {
                            Text = Text
                        },
                        ShareMediaCategory = "NONE",
                        media = null
                    }
                },
                Visibility = new Visibility
                {
                    MemberNetworkVisibility = "PUBLIC"
                }
            };

            try
            {
                var response = await PostToLinkedIn(accessToken, postContent);
                var json = JObject.Parse(response);
                string videoId = json["id"]?.ToString();
                return "1!"+videoId;
            }
            catch (Exception ex)
            {
                return "0!"+ ex.Message;
            }
        }

        static async Task<string> PostToLinkedIn(string accessToken, object content)
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.linkedin.com/v2/");
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                // Serialize the content with custom property names
                var jsonContent = new StringContent(JsonConvert.SerializeObject(content, new JsonSerializerSettings
                {
                    ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver
                    {
                        NamingStrategy = new Newtonsoft.Json.Serialization.CamelCaseNamingStrategy()
                    }
                }), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync("ugcPosts", jsonContent);

                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    return "0!"+ errorContent;
                }

                return  "1!"+ await response.Content.ReadAsStringAsync();
            }
        }

        public async Task<string> PostImageToLinkedIn(string accessToken, string ImagePath, string authorUrn, string postText)
        {
            //string accessToken = "YOUR_ACCESS_TOKEN"; // Replace with your LinkedIn access token
            //string authorUrn = "urn:li:person:YOUR_PERSON_ID"; // Replace with your LinkedIn Person ID
            //string imagePath = "path/to/your/image.jpg"; // Path to your local image
            //string postText = "Hello, LinkedIn! This is a post with an image using C#.";
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            try
            {
                // Step 1: Upload Image and get the Asset URN
                string assetUrn = await LinkedInImageUploader.UploadImage(accessToken, ImagePath, authorUrn);
                Console.WriteLine($"Image uploaded successfully. Asset URN: {assetUrn}");

                // Step 2: Create a post with text and image
                string postResponse = await LinkedInPostCreator.CreatePost(accessToken, authorUrn, assetUrn, postText);
                Console.WriteLine($"Post created successfully. Response: {postResponse}");
                var json = JObject.Parse(postResponse);
                string videoId = json["id"]?.ToString();
                return "1!"+videoId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return "0!" + ex.Message;
            }
        }

        public async Task<string> PostVideoToLinkedIn(string accessToken, string VideoPath, string authorUrn, string postText)
        {
            //string accessToken = "YOUR_ACCESS_TOKEN"; // Replace with your LinkedIn access token
            //string authorUrn = "urn:li:person:YOUR_PERSON_ID"; // Replace with your LinkedIn Person ID
            //string imagePath = "path/to/your/image.jpg"; // Path to your local image
            //string postText = "Hello, LinkedIn! This is a post with an image using C#.";
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            try
            {
                // Step 1: Upload Image and get the Asset URN
                string assetUrn = await LinkedInVideoUploader.UploadVideo(accessToken, VideoPath, authorUrn);
                Console.WriteLine($"Image uploaded successfully. Asset URN: {assetUrn}");

                // Step 2: Create a post with text and image
                string postResponse = await LinkedInPostWithVideo.CreatePostWithVideo(accessToken, authorUrn, assetUrn, postText);
                Console.WriteLine($"Post created successfully. Response: {postResponse}");
                var json = JObject.Parse(postResponse);
                string videoId = json["id"]?.ToString();
                return "1!" + videoId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return "0!"+ex.Message;
            }
        }
        public async Task<string> PostTextTweetWithOAuth2(string tweetText, string accessToken)
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            try
            {
                var client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                var content = new StringContent("{\"text\":\"" + tweetText + "\"}", Encoding.UTF8, "application/json");

                var response = await client.PostAsync("https://api.twitter.com/2/tweets", content);
                var responseText = await response.Content.ReadAsStringAsync();
                var json = JObject.Parse(responseText);
                string status = json["status"]?.ToString();
                if (status == "200")
                {
                    return "1!" + responseText;
                }
                else
                {
                    return "0!" + responseText;
                }
            }
            catch(Exception ex)
            {
                return "0!" + ex.Message;
            }
        }
        public DataTable insert_update_crm_social_media_group_connections(string ActionType, string Social_Media_Connection_ID, string Social_Media_ID, string GroupID,
                                                                          string FeedChannelID, string SocialMediaSystemID)
        {

            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.crm_insert_update_crm_social_media_group_connections @ActionType='" + ActionType + @"',
                                        @Social_Media_Connection_ID ='" + Social_Media_Connection_ID + "',@Social_Media_ID ='" + Social_Media_ID + "',@GroupID ='" + GroupID + @"',
                                        @FeedChannelID ='" + FeedChannelID + "',@SocialMediaSystemID='" + SocialMediaSystemID + "'");
            return dt;

        }

        public ActionResult crm_update_feed_user_preferences(string FeedChannelID,string Last_Used_Applications_Path)
        {
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.[crm_update_feed_user_preferences] @Last_Used_Applications_Path='" + Last_Used_Applications_Path + @"',
                                                    @LoginFeedChannelID='" + FeedChannelID + "'");
            return Json("", JsonRequestBehavior.AllowGet);
        }
    }
}