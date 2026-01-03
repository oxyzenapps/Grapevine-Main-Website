
using iTextSharp.text.pdf.qrcode;
using oxyzenapp.Models;
using OxyzenHomes;
using System.Data;
using System.Drawing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;


public class InstagramController : Controller
{
    private readonly InstagramBusinessApi _instagramService;
    private ConnnectionMaster con = new ConnnectionMaster();
    public InstagramController()
    {
        //_instagramService = new InstagramService(new HttpClient()); // Replace with DI if you're using it
        _instagramService = new InstagramBusinessApi(); // Replace with DI if you're using it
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
    // Step 1: Redirect to Instagram login
    public ActionResult Login()
    {
        string result = GetClientSecrets("4");
        string _appId = "";
        if (!string.IsNullOrEmpty(result))
        {
            var arr = result.Split('|');
            _appId = arr[0];
        }
        var loginUrl = _instagramService.GetLoginUrl(_appId);
        return Json(loginUrl, JsonRequestBehavior.AllowGet); // Return JSON for AJAX call
        //return Redirect(loginUrl);
    }

    // Step 2: Callback from Instagram with ?code=xxxx
    public async Task<ActionResult> Callback(string code)
    {
        string result = GetClientSecrets("4");
        string _appId = "";
        string _appSecret = "";
        if (!string.IsNullOrEmpty(result))
        {
            var arr = result.Split('|');
            _appId = arr[0];
            _appSecret = arr[1];
        }
        if (string.IsNullOrEmpty(code))
        {
            return RedirectToAction("Error");
        }

        var token = await _instagramService.ExchangeCodeForTokenAsync(code,_appId,_appSecret);
        Session["AccessToken"] = token;

        
        return Json(token, JsonRequestBehavior.AllowGet);  // Create a view to show success or token
    }

    public async Task<ActionResult> GetFacebookPageID(string access_token)
    {
        if (string.IsNullOrEmpty(access_token))
        {
            return RedirectToAction("Error");
        }

        var igId = await _instagramService.GetFacebookPageIdAsync(access_token);
        //Session["AccessToken"] = token;


        return Json(igId, JsonRequestBehavior.AllowGet);
    }

    public async Task<ActionResult> GetInstagramBusinessAccountID(string access_token,string pageId)
    {
        if (string.IsNullOrEmpty(access_token))
        {
            return RedirectToAction("Error");
        }

        var igId = await _instagramService.GetInstagramBusinessAccountIdAsync(access_token, pageId);
        //Session["AccessToken"] = token;


        return Json(igId, JsonRequestBehavior.AllowGet);
    }
    public async Task<string> DebugAccessTokenAsync(string inputToken)
    {
        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
        string result = GetClientSecrets("4");
        string appId = "";
        string appSecret = "";
        if (!string.IsNullOrEmpty(result))
        {
            var arr = result.Split('|');
            appId = arr[0];
            appSecret = arr[1];
        }
        
        // You need your app access token to debug other tokens
        string appAccessToken = $"{appId}|{appSecret}";

        string url = $"https://graph.facebook.com/debug_token?input_token={inputToken}&access_token={appAccessToken}";

        using (var client = new HttpClient())
        {
            var response = await client.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();

            return content;
        }
            
    }
    public async Task<ActionResult> GetBusinessAccountDetails(string igId,string access_token)
    {
        var response =await _instagramService.GetInstagramUserDetailsAsync(igId,access_token);
        return Json(response,JsonRequestBehavior.AllowGet);
    }
    // Step 3: Create media (Image URL + Caption)
    
    public async Task<ActionResult> CreateMedia(string mediaUrl, string caption,string Ig_User_Id,string accessToken,string MediaType)
    {
        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
        string creationId = "";
        if (string.IsNullOrEmpty(accessToken))
            return Json(new { success = false, message = "Access token missing." });
        creationId = await _instagramService.CreatePostAsync(Ig_User_Id, accessToken, mediaUrl, caption, MediaType);
        //if (!string.IsNullOrEmpty(mediaUrl))
        //{
        //    if (MediaType == "Image")
        //    {
        //        creationId = await _instagramService.CreateImageMediaObjectAsync(accessToken, Ig_User_Id, mediaUrl, caption);
        //    }
        //    else if (MediaType == "Video")
        //    {
        //        creationId = await _instagramService.CreateVideoMediaObjectAsync(accessToken, Ig_User_Id, mediaUrl, caption);
        //    }
        //}
        return Json(new { success = true, creationId });
    }

    //// Step 4: Publish media by creation ID
    [HttpPost]
    public async Task<JsonResult> PublishMedia(string creationId,string accessToken,string Ig_User_Id)
    {
        
        if (string.IsNullOrEmpty(accessToken))
            return Json(new { success = false, message = "Access token missing." });

        var result = await _instagramService.PublishMediaObjectAsync(creationId, accessToken, Ig_User_Id);
        return Json(new { success = result });
    }

    //[HttpGet]
    //public async Task<ActionResult> GetInstagramProfile(string accessToken, string userId)
    //{
    //    using (var httpClient = new HttpClient())
    //    {
    //        var response = await httpClient.GetStringAsync(
    //            $"https://graph.instagram.com/{userId}?fields=id,username,account_type&access_token={accessToken}");

    //        return Content(response, "application/json");
    //    }
    //}

    //public ActionResult Error()
    //{
    //    return View();
    //}
}
