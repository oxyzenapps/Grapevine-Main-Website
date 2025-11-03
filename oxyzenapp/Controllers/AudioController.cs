using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Mvc;

public class AudioController : Controller
{
    [HttpGet]
    public async Task<ActionResult> ExotelAudio(string url)
    {
        if (string.IsNullOrEmpty(url))
        {
            return new HttpStatusCodeResult(400, "Audio URL is required");
        }
           
     //   url = "https://recordings.exotel.com/exotelrecordings/oxyzenhomes1/df515005eb7635a017d9a8bfa40e1984.mp3";
        string username = "3a1876f7e9f085850c7619235d3dc4f0d0aecdeac71a5ef6"; //  dont share
        string password = "4149738b60a1eeead57f7d53c04314f48c56afb766b09acb"; // dont share
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

        using (var webClient = new WebClient())
        {
            string credentials = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes(username + ":" + password));
            webClient.Headers[HttpRequestHeader.Authorization] = "Basic " + credentials;

            try
            {
                byte[] audioBytes = await webClient.DownloadDataTaskAsync(url);
                return File(audioBytes, "audio/mpeg");
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, "Error fetching audio: " + ex.Message);
            }
        }
    }
   
}
