//using Microsoft.AspNetCore.Mvc;
using OxyzenHomes;
using System.Drawing;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace oxyzenapp.Controllers
{
   
    public class InstagramWebhookController : ApiController
    {
        private const string VERIFY_TOKEN = "grapevine-insta-webhook-123456";
        private ConnnectionMaster con = new ConnnectionMaster();

        [HttpGet]
        public async Task<HttpResponseMessage> Get(
              [FromUri(Name = "hub.mode")] string hub_mode,
            [FromUri(Name = "hub.challenge")] string hub_challenge,
            [FromUri(Name = "hub.verify_token")] string hub_verify_token)
        {
            if (hub_mode == "subscribe" && hub_verify_token == VERIFY_TOKEN)
            {
                //return new HttpResponseMessage(HttpStatusCode.OK);

                var response = Request.CreateResponse(HttpStatusCode.OK);
                response.Content = new StringContent(hub_challenge);
                return response;
            }

            return Request.CreateResponse(HttpStatusCode.Forbidden);
        }
        [HttpPost]
        public HttpResponseMessage Post([FromBody] object payload)
        {
            con.InsertUpdateCommand(@"insert into ode.dbo.ZiperLog(Data,CreatedDate,LeadType) select '" + payload + "',getdate(),'Instagram'");
            // Just return OK for now
            return Request.CreateResponse(HttpStatusCode.OK);
        }
    }
}
