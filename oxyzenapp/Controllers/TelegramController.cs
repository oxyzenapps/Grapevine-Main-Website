using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Services.Protocols;
using TL;
using WTelegram;
using oxyzenapp.Models;

namespace oxyzenapp.Controllers
{
    public class TelegramController : ApiController
    {
        static Client client;

        public async void GetClient()
        {
            client = new Client(Config);

            var user = await client.LoginUserIfNeeded();
            Console.WriteLine($"Logged in as {user.username ?? user.first_name}");

            var peer = await client.Contacts_ResolveUsername("target_username");
            //await client.Messages_SendMessage(peer.Chat, "Hello from C# MTProto!", random_id: Helpers.RandomLong());
        }
        static string Config(string what)
        {
            switch (what)
            {
                case "api_id":
                    return null;
                case "api_hash":
                    return null;
                case "phone_number":
                    return null;
                default:
                    return null;
            }

        }

    }
}