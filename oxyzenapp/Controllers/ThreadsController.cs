
using iTextSharp.text.pdf.qrcode;
using oxyzenapp.Models;
using OxyzenHomes;
using System.Data;
using System.Drawing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using static System.Net.Mime.MediaTypeNames;


public class ThreadsController : Controller
{
    private readonly ThreadsService _threadsService;
    private ConnnectionMaster con = new ConnnectionMaster();
    public ThreadsController()
    {

        //_instagramService = new InstagramService(new HttpClient()); // Replace with DI if you're using it
        _threadsService = new ThreadsService(); // Replace with DI if you're using it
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
        string result = GetClientSecrets("19");
        string _appId = "";
        if (!string.IsNullOrEmpty(result))
        {
            var arr = result.Split('|');
            _appId = arr[0];
        }
        var loginUrl = _threadsService.GetLoginUrl(_appId);
        return Json(loginUrl, JsonRequestBehavior.AllowGet); // Return JSON for AJAX call
        //return Redirect(loginUrl);
    }

    // Step 2: Callback from Instagram with ?code=xxxx
    public async Task<ActionResult> Callback(string code)
    {
        string result = GetClientSecrets("19");
        string _appId = "";
        string _appSecret = "";
        if (!string.IsNullOrEmpty(result))
        {
            var arr = result.Split('|');
            _appId = arr[0];
            _appSecret = arr[1];
        }
        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
        if (string.IsNullOrEmpty(code))
        {
            return RedirectToAction("Error");
        }

        var token = await _threadsService.ExchangeCodeForTokenAsync(code,_appId,_appSecret);


        return Json(token, JsonRequestBehavior.AllowGet);  // Create a view to show success or token
    }

    public async Task<ActionResult> ExchangeForLongLivedTokenAsync(string token)
    {
        string result = GetClientSecrets("19");
        string _appId = "";
        string _appSecret = "";
        if (!string.IsNullOrEmpty(result))
        {
            var arr = result.Split('|');
            _appId = arr[0];
            _appSecret = arr[1];
        }
        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Error");
        }

        token = await _threadsService.ExchangeForLongLivedTokenAsync(token, _appSecret);


        return Json(token, JsonRequestBehavior.AllowGet);  // Create a view to show success or token
    }

    public async Task<ActionResult> GetThreadsAccountDetails(string access_token)
    {
        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
        var response =await _threadsService.GetLoggedInUserAsync(access_token);
        return Json(response,JsonRequestBehavior.AllowGet);
    }
    // Step 3: Create media (Image URL + Caption)

    [HttpPost]
    public async Task<ActionResult> CreatePost(string threadsUserId, string accessToken,string message)
    {
        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
        string creationId = "";
        if (string.IsNullOrEmpty(accessToken))
            return Json(new { success = false, message = "Access token missing." });
        creationId = await _threadsService.PostTextThreadAsync(threadsUserId, accessToken, message);
        
        return Json(new { success = true, creationId });
    }

    [HttpPost]
    public async Task<ActionResult> CreateImagePost(string threadsUserId, string accessToken, string imageUrl, string caption)
    {
        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
        string creationId = "";
        if (string.IsNullOrEmpty(accessToken))
            return Json(new { success = false, message = "Access token missing." });
        creationId = await _threadsService.PostImageThreadAsync(threadsUserId, accessToken, imageUrl, caption);

        return Json(new { success = true, creationId });
    }

    [HttpPost]
    public async Task<ActionResult> CreateVideoPost(string threadsUserId, string accessToken, string videoUrl, string caption)
    {
        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
        string creationId = "";
        if (string.IsNullOrEmpty(accessToken))
            return Json(new { success = false, message = "Access token missing." });
        creationId = await _threadsService.PostVideoThreadAsync(threadsUserId, accessToken, videoUrl, caption);

        return Json(new { success = true, creationId });
    }

}
