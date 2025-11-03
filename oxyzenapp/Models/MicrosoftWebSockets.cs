using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.Web.WebSockets;
using System.Timers;
using oxyzenapp.Controllers;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Data;
using OxyzenHomes;
using Newtonsoft.Json;
using System.Web.Script.Serialization;
using Newtonsoft.Json.Linq;
using System.Net;

namespace oxyzenapp.Models
{
    public class MicrosoftWebSockets : WebSocketHandler
    {
        private ConnnectionMaster con = new ConnnectionMaster();   
        private static WebSocketCollection clients = new WebSocketCollection();
        private string name;
        private int IO_Account_ID = 0;
        private string UUID = "0";
        private string AndroidDeviceID="";
        private string AppleDeviceID = "";
        private int ConnectionID = 0;
        private string CurDate;
        private string DeviceID = "";
        private int HeartBeatSent = 0;
        private bool IsLive = false;
        private string Latitude;
        private string Longitude;
        BinaryWriter bn;
        List<WebSocketUsers> _WebSocketUsers = new List<WebSocketUsers>();
        public MicrosoftWebSockets()
        {

        }
        public override void OnOpen()
        {
            this.UUID = this.WebSocketContext.QueryString["UUID"];
            this.DeviceID = this.WebSocketContext.QueryString["DeviceID"];
            //this.ConnectionID =int.Parse(this.WebSocketContext.QueryString["ConnectionID"]);
            clients.Add(this);
            
            WriteToFile(this.UUID + " has connected" + "," + this.UUID.ToString()+ ",AccountID" + this.IO_Account_ID.ToString() + "," + "10001" + "," + this.DeviceID + "," + "GPOpenConnectionOperation"+clients.Count()+"Users");
            //SendMessage(this.UUID + " has connected", "", this.UUID.ToString(), "10001", this.DeviceID, "GPOpenConnectionOperation");
            
          //  SetTimer(10000);
        }
        static string ByteArrayToStringConverted(byte[] bytes)
        {
            using (var stream = new MemoryStream(bytes))
            {
                using (var streamReader = new StreamReader(stream))
                {
                        return streamReader.ReadToEnd();
                        
                    
                }
            }
        }
        public override void OnMessage(byte[] obj)
        {            
            try
            {
                //WriteToFile("Message Came");
                //string str = ByteArrayToStringConverted(obj);
                string str = Encoding.UTF8.GetString(obj);
                WriteToFile(str + " at " + getTime());
                //WriteToFile(str);
                dynamic grapevine_io = JsonConvert.DeserializeObject(str);
                //WriteToFile(grapevine_io);
                string ProtocolID = grapevine_io.ProtocolID;
                
                //WriteToFile(obj + " at " + getTime());
                //string[] msg = obj.Split('!');
                //string ProtocolID = msg[0];.
                string Msg = "";
                string meta = "";
                if (ProtocolID =="10025" || ProtocolID =="10024" || ProtocolID  == "10031" || ProtocolID=="10026")
                {
                     Msg = JsonConvert.SerializeObject(grapevine_io.message);
                    if (grapevine_io.meta != null)
                    {
                        meta = grapevine_io.meta.uuid;
                    }
                    

                }
                else
                {
                    Msg = grapevine_io.message;
                }
                if (ProtocolID == "10001")
                {
                    //WriteToFile(Msg);
                    string AndroidDeviceID = grapevine_io.AndroidDeviceID;
                    if (AndroidDeviceID == null)
                    {
                        AndroidDeviceID = "";
                    }
                    string AppleDeviceID = grapevine_io.AndroidDeviceID;
                    if (AppleDeviceID == null)
                    {
                        AppleDeviceID = "";
                    }
                    string ConnectionID = grapevine_io.ConnectionID;
                    var TimeStamp = grapevine_io.TimeStamp;
                    if (TimeStamp == null)
                    {
                        TimeStamp = "0";
                    }
                    var Purpose = grapevine_io.Purpose;
                    if (Purpose == null)
                    {
                        Purpose = "";
                    }
                    var Latitude = grapevine_io.Latitude;
                    if (Latitude == null)
                    {
                        Latitude = "";
                    }
                    var Longitude = grapevine_io.Longitude;
                    if (Longitude == null)
                    {
                        Longitude = "";
                    }
                    //WriteToFile(ConnectionID + "ConnectionID received:Purpose"+ Purpose);
                    IO_get_IOAccountID(Msg, AndroidDeviceID, AppleDeviceID, ConnectionID, Convert.ToString(TimeStamp),Convert.ToString(Purpose), Convert.ToString(Latitude), Convert.ToString(Longitude));
                }
                else if (ProtocolID == "10012")
                {
                    bool WithPresence = grapevine_io.WithPresence;
                    IO_Subscribe_Channel(this.IO_Account_ID, this.ConnectionID, Msg, 3, this.UUID, this.UUID,"",WithPresence,"");
                }
                else if(ProtocolID == "10043")
                {
                    string deviceId = grapevine_io.deviceId;
                    if (deviceId == "")
                    {
                        deviceId = this.AndroidDeviceID;
                    }
                    //WriteToFile(Msg + ", " + this.AndroidDeviceID + ", " + this.AppleDeviceID+", provided:"+ deviceId);
                    IO_Register_Device(this.IO_Account_ID, Msg, this.UUID, deviceId, this.AppleDeviceID);
                }
                else if (ProtocolID == "10026")
                {
                    string ChannelNames = grapevine_io.channel;
                    //WriteToFile(ProtocolID + ": " + Msg);
                    IO_get_uuid_status_devices(this.IO_Account_ID, ChannelNames, Msg, this.UUID, "20026", meta);
                }
                else if (ProtocolID == "10013")
                {
                    IO_unsubscribe_Channel(this.IO_Account_ID, this.ConnectionID, Msg, 3, this.UUID, "1");
                }
                else if (ProtocolID == "10024" ||ProtocolID== "10025" || ProtocolID== "10031")
                {                    
                    string ChannelName = grapevine_io.channel;
                    string sender = grapevine_io.sender;
                    
                    if(ProtocolID== "10025")
                    {
                        ProtocolID = "20004";
                      
                    }
                    else if(ProtocolID== "10031")
                    {
                        ProtocolID = "20031";
                    }
                    else
                    {
                        ProtocolID = "20002";
                    }
                    var size = System.Text.ASCIIEncoding.ASCII.GetByteCount(Msg);
                    //WriteToFile(size.ToString() + " message size:AccountID"+ this.IO_Account_ID);
                    IO_here_now(this.IO_Account_ID, ChannelName, Msg, sender,"", ProtocolID,0, meta);
                }
                else if (ProtocolID == "10002")
                {
                    this.IsLive = true;
                    this.HeartBeatSent = 0;
                    //WriteToFile("HeartBeatSent from User");
                    this.Latitude = grapevine_io.Latitude;
                    this.Longitude = grapevine_io.Longitude;
                    string Lat = grapevine_io.Latitude;
                    string Lng = grapevine_io.Longitude;
                    if (this.IO_Account_ID!=0 && this.ConnectionID != 0)
                    {
                        IO_Heartbeat("Success", this.IO_Account_ID, this.ConnectionID,Lng,Lat, this.DeviceID);
                        SendMessage("Heartbeat", "", this.UUID, "20001", this.ConnectionID, "GPHeartBeatOperation", this.IO_Account_ID,"","","");

                    }
                
                }
                else if(ProtocolID== "10041" || ProtocolID == "10042")
                {
                    string ChannelName = grapevine_io.channels;
                    string States = grapevine_io.state;
                    //WriteToFile(States);
                    if (ProtocolID == "10041")
                    {
                        ProtocolID = "20041";
                    }
                    else
                    {
                        ProtocolID = "20042";
                    }
                    IO_setget_state(this.IO_Account_ID, this.ConnectionID, ChannelName, "", this.UUID, States, ProtocolID, this.UUID);
                }

                //clients.SingleOrDefault(r => ((MicrosoftWebSockets)r).FeedChannelID == this.FeedChannelID).Send(obj);

            }
            catch (Exception ex)
            {
                //Console.WriteLine(ex);
                WriteToFile(ex.ToString() + " at " + getTime());

            }
        }
        public class GPResponse
        {
            public StatusResponse _StatusResponse { get; set; }
            public MessageClass _MessageResponse { get; set; }
        }
        public class MessageClass
        {

            public string message { get; set; }
            public string channel { get; set; }
            public string subscribedChannel { get; set; }
            public string publisher { get; set; }
            public string uuid { get; set; }
            public string ProtocolID { get; set; }
            public string Latitude { get; set; }
            public string Longitude { get; set; }


        }

        public class StatusResponse
        {
            public bool error { get; set; }
            public string operation { get; set; }
            public int statuscode { get; set; }
        }

        public void IO_get_uuid_status_devices(int IO_Account_ID, string ChannelNames, string Message,string sender,string ProtocolID,string meta)
        {
            string qry = @"exec [grapevine-webrtc].dbo.IO_get_uuid_status_devices @IO_Account_ID='" + IO_Account_ID + "',@ChannelNames='" + ChannelNames + "',@UUID='" + meta + "'";
            WriteToFile(qry);
            DataTable dt = con.GetRecordWithDataTable(qry);
            List<Channel> _Channels = new List<Channel>();
            
            try
            {
                if (dt.Rows.Count > 0)
                {
                    if (ChannelNames == "")
                    {
                        DataView view = new DataView(dt);
                        DataTable distinctValues = view.ToTable(true, "Channel_Name");

                        if (distinctValues.Rows.Count > 0)
                        {
                            for (int i = 0; i < distinctValues.Rows.Count; i++)
                            {
                                if (ChannelNames == "")
                                {
                                    ChannelNames = distinctValues.Rows[i]["Channel_Name"].ToString();
                                }
                                else
                                {
                                    ChannelNames = ChannelNames + "," + distinctValues.Rows[i]["Channel_Name"].ToString();
                                }
                            }
                        }
                    }
                    string[] channels = ChannelNames.Split(',');
                   
                    foreach (var item in channels)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            string uuid = dt.Rows[i]["UUID"].ToString();
                            int Connection_ID = int.Parse(dt.Rows[i]["Connection_ID"].ToString());
                            int IO_ACCOUNT_ID = int.Parse(dt.Rows[i]["IO_Account_ID"].ToString());
                            int Channel_ID = int.Parse(dt.Rows[i]["Channel_ID"].ToString());
                            string Channel_Name = dt.Rows[i]["Channel_Name"].ToString();
                            string DeviceToken = dt.Rows[i]["DeviceTokens"].ToString();
                            int isLive = int.Parse(dt.Rows[i]["isLive"].ToString()); 

                            IO_insert_message("Insert", this.IO_Account_ID, Channel_ID.ToString(), this.UUID,
                   "6", Message, "1", "20");

                            //WriteToFile(Message + "-" + ChannelNames + "-" + sender + "-" + ProtocolID + "-" + sender + "-" + "GPNotificationOperation");
                            if (isLive > 0)
                            {
                                SendMessage(Message, ChannelNames, sender, ProtocolID, Connection_ID, "GPHereNowOperation", IO_ACCOUNT_ID, uuid,"","");
                            }
                            else
                            {
                                string[] _DeviceTokens = DeviceToken.Split(',');
                                foreach(var item1 in _DeviceTokens)
                                {
                                    if (item1 != "")
                                    {
                                        string[] data = item1.Split('!');
                                        string deviceid = data[0];
                                        string DeviceOSType = data[1];
                                        if (DeviceOSType == "Android")
                                        {
                                            sendnotification_Using_DataMessage(deviceid, Message);
                                        }
                                    }
                                    
                                    
                                }
                                
                            }
                            

                        }
                        
                    }

                }
            }
            catch(Exception ex)
            {

            }
            
        }

        public DataTable IO_PresenceSettings(string ActionType,int IO_Account_ID)
        {
            DataTable dt = con.GetRecordWithDataTable("exec [grapevine-webrtc].dbo.IO_PresenceSettings @action='"+ ActionType + "',@IO_Account_ID='"+ IO_Account_ID + "'");
            return dt;
        }

        public string sendnotification_Using_DataMessage(string deviceid, string data)
        {
            string result = "";
            try
            {
                DataTable dt = IO_PresenceSettings("Get", this.IO_Account_ID);
                string applicationID = dt.Rows[0]["AndroidFCMKey"].ToString();
              
                string senderId = dt.Rows[0]["SenderID"].ToString();
                result = "-1";
                var webAddr = "https://fcm.googleapis.com/fcm/send";

                

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(webAddr);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Headers.Add("Authorization:key=" + applicationID);
                httpWebRequest.Headers.Add(string.Format("Sender: id={0}", senderId));
                httpWebRequest.Method = "POST";

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = "{\"to\": \"" + deviceid + "\",\"priority\":\"high\",\"data\": "+ data + "}";
                    streamWriter.Write(json);
                    streamWriter.Flush();
                }

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                result = ex.Message;
            }
            return result;
        }

        public void IO_here_now(int IO_Account_ID, string ChannelName, string Message, string sender,string uuid,string ProtocolID,int Presence,string meta)
        {
            string qry = @"exec [grapevine-webrtc].dbo.IO_here_now @IO_Account_ID ='" + IO_Account_ID + @"'
                                ,@ChannelNames='" + ChannelName + "',@uuid='" + uuid + "'";
            WriteToFile(qry);
            DataTable dt = con.GetRecordWithDataTable(qry);
            List<Channel> _Channels = new List<Channel>();
            int Occupancy = 0;
            string JsonString = "";
            try
            {
                if (dt.Rows.Count > 0)
                {
                    
                    if (ChannelName == "")
                    {
                        DataView view = new DataView(dt);
                        DataTable distinctValues = view.ToTable(true, "Channel_Name");

                        if (distinctValues.Rows.Count > 0)
                        {
                            for(int i = 0; i < distinctValues.Rows.Count; i++)
                            {
                                if (ChannelName == "")
                                {
                                    ChannelName = distinctValues.Rows[i]["Channel_Name"].ToString();
                                }
                                else
                                {
                                    ChannelName = ChannelName + "," + distinctValues.Rows[i]["Channel_Name"].ToString();
                                }
                            }
                        }
                    }
                    string[] channels = ChannelName.Split(',');
                    string ChannelJson = "";
                    if (channels.Length > 1)
                    {
                        ChannelJson = "[";
                    }
                    foreach (var item in channels)
                    {
                        var channel = new Channel();
                        channel.name = item;
                        channel.occupants = new List<occupants>();
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            string UUID = dt.Rows[i]["UUID"].ToString();
                            int Connection_ID = int.Parse(dt.Rows[i]["Connection_ID"].ToString());
                            int Channel_ID = int.Parse(dt.Rows[i]["Channel_ID"].ToString());
                            string Channel_Name = dt.Rows[i]["Channel_Name"].ToString();
                            string status = dt.Rows[i]["states"].ToString();
                            string Latitude = dt.Rows[i]["lat"].ToString();
                            string Longitude = dt.Rows[i]["lng"].ToString();
                            if (ProtocolID == "20002" && ProtocolID != "20031")
                            {
                                IO_insert_message("Insert", this.IO_Account_ID, Channel_ID.ToString(), this.UUID,
                     "1", Message, "1", "20");
                            }
                            if (ProtocolID != "20031")
                            {
                                string Operation = "GPMessageOperation";
                                if(ProtocolID== "20012")
                                {
                                    Operation = "GPSubscribeOperation";
                                }
                                else if(ProtocolID== "20041")
                                {
                                    Operation = "GPSetOperation";
                                }
                                else if (ProtocolID == "20043")
                                {
                                    Operation = "GPRegisterOperation";
                                }
                                if (ProtocolID == "20042")
                                {
                                    Operation = "GPGetOperation";
                                }
                                //WriteToFile(Message + "," + ChannelName + "," + sender + "," + ProtocolID + "," + Connection_ID.ToString() + "," + Operation+","+ IO_Account_ID+","+ meta);
                                try
                                {
                                    SendMessage(Message, ChannelName, sender, ProtocolID, Connection_ID, Operation, IO_Account_ID, meta, Latitude, Longitude);
                                }
                                catch(Exception ex)
                                {
                                    WriteToFile(ex.Message);
                                }
                                
                            }
                            if (ProtocolID == "20031" && item == Channel_Name)
                            {
                                
                                  var occupants = new occupants();
                                occupants.uuid = UUID;
                                occupants.state = status;
                                channel.occupants.Add(occupants);
                            }
                            
                        }
               
                        if (ProtocolID == "20031")
                        {
                            channel.occupancy = channel.occupants.Count;
                            Occupancy = Occupancy + channel.occupants.Count;
                            var Occupants = new JavaScriptSerializer().Serialize(channel);
                            //WriteToFile("All Occupants:" + Occupants);
                            if (ChannelJson == "[" || ChannelJson == "")
                            {
                                ChannelJson = ChannelJson + GetDynamicOccupants(Occupants, item);
                            }
                            else
                            {
                                ChannelJson = ChannelJson + "," + GetDynamicOccupants(Occupants, item);
                            }
                        }
                        //_Channels.Add(channel);

                    }
                    if (ProtocolID == "20031")
                    {
                        if (channels.Length > 1)
                        {
                            ChannelJson = ChannelJson + "]";
                        }
                        JsonString = GetDynamicString(ChannelJson, channels.Length, Occupancy);
                        JsonString = JsonString.Replace("'", "\"");
                   
                        var json = new JavaScriptSerializer().Serialize(_Channels);
                        //WriteToFile(JsonString + " here now json");
                        //WriteToFile(JsonString + "-" + ChannelName + "-" + sender + "-" + ProtocolID + "-" + sender + "-" + "GPHereNowOperation"+ "ConnectionID:" + this.ConnectionID + ",AccountID:" + this.IO_Account_ID);
                        try
                        {
                            //for (int i = 0; i < dt.Rows.Count; i++)
                            //{
                            //    int Connection_ID = int.Parse(dt.Rows[i]["Connection_ID"].ToString());
                            //    if (this.ConnectionID == Connection_ID)
                            //    {
                                    SendMessage(JsonString, ChannelName, sender, ProtocolID, this.ConnectionID, "GPHereNowOperation", IO_Account_ID, meta, Latitude, Longitude);
                            //    }
                                
                            //}
                                
                        }
                        catch(Exception ex)
                        {
                            WriteToFile(ex.Message+"ConnectionID:"+ this.ConnectionID+",AccountID:"+this.IO_Account_ID);
                        }
                    }

                }
            }
            catch(Exception ex)
            {
                WriteToFile(ex.Message);
                SendMessage(ex.Message, ChannelName, sender, ProtocolID, this.ConnectionID, "GPError", this.IO_Account_ID, meta,"","");
            }
            
        }

        public void IO_setget_state(int IO_Account_ID,int Connection_ID,string ChannelNames,string ChannelGroups,string UUID,string States,string ProtocolID,string sender)
        {
            try
            {
                string qry = @"declare @Channel_IDs nvarchar(max),@Event_IDs nvarchar(max);
                    exec [grapevine-webrtc].dbo.IO_setget_state @IO_Account_ID ='" + IO_Account_ID + "', @Connection_ID ='" + Connection_ID + @"',
                    @ChannelNames ='" + ChannelNames + "',@ChannelGroups ='" + ChannelGroups + "',@UUID ='" + UUID + "',@States = '" + States + @"',
	                @Channel_IDs=@Channel_IDs output,@Event_IDs=@Event_IDs output;select isnull(@Channel_IDs,'') as Channel_IDs,isnull(@Event_IDs,'') as Event_IDs";

                WriteToFile(qry);

                DataSet ds = con.GetRecordWithDataset(qry);
                //if (ProtocolID == "20041")
                //{
                    string EventID = ds.Tables[0].Rows[0]["Event_IDs"].ToString();
                if(ProtocolID == "20042")
                {
                    States = ds.Tables[0].Rows[0]["states"].ToString();
                }                    
                    IO_get_event_details(IO_Account_ID, EventID, UUID, ProtocolID);
                //}
                //else
                //{
                //    States = ds.Tables[0].Rows[0]["States"].ToString();
                //}
               string ActionName = "GPGetOperation";
                if (ProtocolID == "20042")
                {
                    ActionName = "GPSetOperation";
                }
                SendMessage(States, ChannelNames, sender, ProtocolID, this.ConnectionID, ActionName, this.IO_Account_ID,"","","");
            }
            catch(Exception ex)
            {
                WriteToFile(ex.Message+" Get Set Operation Error");
                SendMessage(States, ChannelNames, sender, ProtocolID, this.ConnectionID, "GPError", this.IO_Account_ID,"","","");
            }
           
                        
        }

        public string GetDynamicString(string channels,int totalChannels,int totalOccupancy)
        {
            string jsonstring = "{'totalChannels':"+ totalChannels + ",'totalOccupancy':"+ totalOccupancy + ",'channels':"+ channels + "}";
            return jsonstring;
        }
        public string GetDynamicOccupants(string Occupant,string channelname)
        {
            string jsonstring = "{'"+ channelname + "':"+Occupant+"}";
            return jsonstring;
        }
        public void IO_get_IOAccountID(string ConnectionString,string AndroidDeviceID, string AppleDeviceID,string ConnectionID,string TimeStamp,string Purpose,string Latitude,string Longitude)
        {
            string qry = @"exec [grapevine-webrtc].dbo.[IO_get_IOAccountID] @Action = 'Get',@ConnectionString='" + ConnectionString + "'";
            WriteToFile(qry);
            DataTable dt = con.GetRecordWithDataTable(qry);
            if (dt.Rows.Count > 0)
            {
                this.IO_Account_ID = int.Parse(dt.Rows[0]["IO_ACCOUNT_ID"].ToString());
                this.AndroidDeviceID = AndroidDeviceID;
                this.AppleDeviceID = AppleDeviceID;
                //WriteToFile("Connection Account ID " + this.IO_Account_ID.ToString()+", AndroidDeviceID:"+ this.AndroidDeviceID+",AppleDeviceID:"+ this.AppleDeviceID);
                if (this.UUID != "undefined")
                {
                    IO_Insert_Connections("Insert", this.IO_Account_ID, this.DeviceID, 3, "", "", "0", ConnectionID, this.UUID, TimeStamp, Purpose, Latitude, Longitude);
                }
                
            }
            if (this.IO_Account_ID > 0)
            {
                //WriteToFile("User has connected:AccountID=" + this.IO_Account_ID + ":ConnectionID=" + this.ConnectionID + ":TimeStamp=" + this.CurDate);
                SendMessage("User has connected:AccountID=" + this.IO_Account_ID + ":ConnectionID=" + this.ConnectionID+":TimeStamp="+this.CurDate, "", 
                    this.UUID, "20010", this.ConnectionID, "GPUserConnectionOperation", this.IO_Account_ID, "","","");
            }
            else
            {
                
                SendMessage("Connection Not Created", "", this.UUID, "20011", this.ConnectionID, "GPUserConnectionOperation", this.IO_Account_ID,"","","");
                
            }
        }

        

        public string IO_Heartbeat(string ActionType,int IO_Account_ID,int Connection_ID,string Lng,string Lat,string DeviceID)
        {
            string EventIDs = "";
            try
            {
                if (IO_Account_ID != 0)
                {
                    string qry = @"declare @Event_IDs nvarchar(max);exec [grapevine-webrtc].dbo.IO_Heartbeat @Action='" + ActionType + "',@IO_Account_ID='" + IO_Account_ID + @"',
                            @Connection_ID='" + Connection_ID + "',@Lng='"+ Lng + "',@Lat='"+ Lat + "',@DeviceID='"+ DeviceID + "',@Event_IDs=@Event_IDs;select isnull(@Event_IDs,'') as Event_IDs";
                    //WriteToFile(qry);
                    DataTable dt = con.GetRecordWithDataTable(qry);
                    if (dt.Rows.Count > 0)
                    {
                        EventIDs = dt.Rows[0]["Event_IDs"].ToString();
                    }
                }
                
            }
            catch(Exception ex)
            {
                WriteToFile(ex.Message);
            }
            
            return EventIDs;
        }

        public void IO_Subscribe_Channel(int IO_Account_ID,int Connection_ID,string ChannelNames, int ChannelTypeID,string FeedChannelID,
            string UUID,string ChannelGroups,bool WithPresence,string TimeToken)
        {
            //con.InsertUpdateCommand(@"exec [grapevine-webrtc].dbo.IO_Subscribe_Channel @IO_Account_ID='"+ IO_Account_ID + "',@Connection_ID='"+ Connection_ID + @"',
            //            @ChannelName='"+ ChannelNames + "',@ChannelTypeID='"+ ChannelTypeID + "',@FeedChannelID='"+ FeedChannelID + "',@UUID='"+ UUID + "'");
            if (IO_Account_ID != 0)
            {
                string qry = @"declare @Channel_IDs nvarchar(max),@Event_IDs varchar(max)
	                   ; exec [grapevine-webrtc].dbo.[IO_subscribe_Channel] @IO_Account_ID ='" + IO_Account_ID + "',@Connection_ID ='" + Connection_ID + @"',
                        @ChannelNames='" + ChannelNames + "',@ChannelGroups  ='" + ChannelGroups + "',@UUID ='" + UUID + "',@WithPresence  = '" + WithPresence + @"',
	                    @ChannelTypeID= '" + ChannelTypeID + "',@FeedChannelID  = '" + FeedChannelID + "',@TimeToken  = '" + TimeToken + @"',
	                    @Channel_IDs  = @Channel_IDs output,@Event_IDs=@Event_IDs output
	                    select @Event_IDs as Event_IDs,@Channel_IDs as Channel_IDs";
                WriteToFile(qry);
                DataTable dt = con.GetRecordWithDataTable(qry);
                if (dt.Rows.Count > 0)
                {

                    string EventIDs = dt.Rows[0]["Event_IDs"].ToString();
                    //WriteToFile(EventIDs);
                    string[] Event_IDs = EventIDs.Split(',');
                    //WriteToFile("Event IDs lenght " + Event_IDs.Length.ToString());
                    foreach (var item in Event_IDs)
                    {
                        //WriteToFile("Event ID:" + item);
                        IO_get_event_details(IO_Account_ID, item, UUID, "20012");
                    }


                }
            }
            
        }

        public void IO_Register_Device(int IO_Account_ID, string ChannelNames, string UUID, string AndroidDeviceToknes, string AppleDeviceTokens)
        {
            string qry = "";
            if (AndroidDeviceToknes != "" && AndroidDeviceToknes != null)
            {
                qry = @"exec [grapevine-webrtc].dbo.IO_Register_Device @IO_Account_ID='" + IO_Account_ID + @"',@Connection_ID='"+this.ConnectionID+@"',
                        @ChannelNames ='" + ChannelNames + "', @UUID ='" + UUID + "',@DeviceTokens='" + AndroidDeviceToknes + "',@DeviceOSType='Android'";
            }
            WriteToFile(qry);
            con.InsertUpdateCommand(qry);
            //if (AppleDeviceTokens != "" && AppleDeviceTokens != null)
            //{
            //    qry = @"exec [grapevine-webrtc].dbo.IO_Register_Device @IO_Account_ID='" + IO_Account_ID + @"',
            //            @IO_Channel_ID ='" + ChannelNames + "', @UUID ='" + UUID + "',@DeviceTokens='" + AppleDeviceTokens + "',@DeviceOSType='Apple'";
            //}
            //WriteToFile(qry);
            //con.InsertUpdateCommand(qry);

            IO_here_now(IO_Account_ID, ChannelNames, "Channels Registered For DeviceID.", UUID, "", "20043", 0, UUID);
        }

        public void IO_get_event_details(int IO_Account_ID,string @Event_IDs,string Sender,string ProtocolID)
        {
            string qry = @"exec [grapevine-webrtc].dbo.IO_get_event_details @IO_Account_ID='" + IO_Account_ID + "',@Event_IDs='" + Event_IDs + "'";
            WriteToFile(qry);
            DataTable dt = con.GetRecordWithDataTable(qry);
            if (dt.Rows.Count > 0)
            {
                for(int i = 0; i < dt.Rows.Count; i++)
                {
                    string ChannelName = dt.Rows[i]["Channel_Name"].ToString();
                    string Message = dt.Rows[i]["Event_Type"].ToString();
                    string UUID = dt.Rows[i]["UUID"].ToString();
                    //WriteToFile("Event Type:" + Message+ ", ChannelName:"+ ChannelName);
                    IO_here_now(IO_Account_ID, ChannelName, Message, Sender, "", ProtocolID, 1,"");
                }
            }
        }

        public void IO_unsubscribe_Channel(int IO_Account_ID, int Connection_ID, string ChannelName, int ChannelTypeID, string UUID, string Status)
        {
            string Qry = @"declare @Channel_IDs varchar(500),@Event_IDs varchar(max);exec [grapevine-webrtc].dbo.IO_unsubscribe_Channel @IO_Account_ID='" + IO_Account_ID + "',@Connection_ID='" + Connection_ID + @"',
                        @ChannelNames='" + ChannelName + "',@UUID='" + UUID + "',@Status='" + Status + @"',@Channel_IDs=@Channel_IDs output,@Event_IDs=@Event_IDs output;
                        select isnull(@Event_IDs,'') as Event_IDs,isnull(@Channel_IDs,'')as Channel_IDs";
            WriteToFile(Qry);
            DataTable dt=con.GetRecordWithDataTable(Qry);
            Qry = @"exec [grapevine-webrtc].dbo.IO_remove_channel @IO_Account_ID='" + IO_Account_ID + "',@ChannelNames='" + ChannelName + "'";
            WriteToFile(Qry);
            con.InsertUpdateCommand(Qry);
        }

        public void IO_Insert_Connections(string ActionType, int IO_Account_ID , string DeviceID ,int DeviceTypeID,
            string SocketID,string IP,string DisconnectStatusID,string Connection_ID,string UUID,string CurDate,string Purpose, string Latitude, string Longitude)
        {
            string qry = @"declare @Connection_ID int='"+ Connection_ID + "',@DateTimeStamp nvarchar(100)='" + CurDate + @"',@Event_IDs nvarchar(max);
                        exec [grapevine-webrtc].dbo.IO_Insert_Connections @Action='" + ActionType + @"',
                        @IO_Account_ID='" + IO_Account_ID + @"',@DeviceID='" + DeviceID + @"',
                        @IP='" + IP + "',@DisconnectStatusID='"+ DisconnectStatusID + @"',@UUID='"+ UUID + @"',@Purpose='"+ Purpose + @"',@Lat='"+ Latitude + @"',
                        @Lng='" + Longitude + @"',@Connection_ID=@Connection_ID output,@Event_IDs =@Event_IDs output,@DateTimeStamp=@DateTimeStamp output;
                        select @Connection_ID as Connection_ID,@Event_IDs as Event_IDs,@DateTimeStamp as DateTimeStamp";
            WriteToFile(qry);
            DataTable dt = con.GetRecordWithDataTable(qry);
            if (dt.Rows.Count > 0)
            {
                this.ConnectionID = int.Parse(dt.Rows[0]["Connection_ID"].ToString());
                this.CurDate = dt.Rows[0]["DateTimeStamp"].ToString();
            }
        }

        public void IO_insert_message(string ActionType,int IO_Account_ID,string Channel_ID,string fromUUID,
            string MessageTypeID,string Message,string PageID,string PageSize)
        {
            string qry = @"exec [grapevine-webrtc].dbo.IO_insert_message @Action= '" + ActionType + "',@IO_Account_ID ='" + IO_Account_ID + @"',
                                @Channel_ID ='" + Channel_ID + @"',@fromUUID='" + fromUUID + "',@MessageTypeID ='" + MessageTypeID + "',@Message='" + Message + @"',
                                @PageID ='" + PageID + @"', @PageSize='" + PageSize + "'";
            WriteToFile(qry);
            con.InsertUpdateCommand(qry);
        }

      

        public override void OnClose()
        {
            WriteToFile("Connection Closed" + " at " + getTime());
            if (this.IO_Account_ID != 0)
            {
                IO_Insert_Connections("Disconnect", this.IO_Account_ID, this.DeviceID, 3, "", "", "1", this.ConnectionID.ToString(),this.UUID,this.CurDate,"","","");
                
                SendMessage(string.Format("{0} has gone away", this.name), "", this.UUID, "20011", this.ConnectionID, "GPUserRemovedOperation",
                    this.IO_Account_ID,"","","");
            }
            clients.Remove(this);


            //aTimer.Stop();
            //aTimer.Dispose();
        }

        public void SendMessage(string Message,string ChannelName,string Sender,string ProtocolID,int Connection_ID, string ActionName,
            int IO_Account_ID,string meta,string Latitude,string Longitude)
        {
            GPResponse _GPResponse = new GPResponse();
            MessageClass _MessageClass = new MessageClass();
            _MessageClass.message = Message;
            _MessageClass.channel = ChannelName;
            _MessageClass.publisher = Sender;
            _MessageClass.ProtocolID = ProtocolID;
            _MessageClass.Latitude = Latitude;
            _MessageClass.Longitude = Longitude;
            //_MessageClass.uuid = UUID;
            _MessageClass.subscribedChannel = ChannelName;
            StatusResponse _StatusResponse = new StatusResponse();
            try
            {
                _StatusResponse.error = false;
                _StatusResponse.operation = ActionName;
                _StatusResponse.statuscode = 200;
                if(ActionName== "GPError")
                {
                    _StatusResponse.error = true;
                    _StatusResponse.statuscode = 300;
                }
                _GPResponse._MessageResponse = _MessageClass;
                _GPResponse._StatusResponse = _StatusResponse;

                var json = new JavaScriptSerializer().Serialize(_GPResponse);
                //WriteToFile("Message Json " + Connection_ID.ToString() + " -" + json);
                
                if (meta == "")
                {
                    foreach (var item in clients.Where(r => ((MicrosoftWebSockets)r).ConnectionID == Connection_ID && ((MicrosoftWebSockets)r).IO_Account_ID == IO_Account_ID))
                    {
                        item.Send(json);
                    }
                    //clients.SingleOrDefault(r => ((MicrosoftWebSockets)r).ConnectionID == Connection_ID && ((MicrosoftWebSockets)r).IO_Account_ID == IO_Account_ID).Send(json);
                }
                else
                {
                    string[] metauuid = meta.Split(',');
                    //WriteToFile(metauuid.Length.ToString()+"Meta Length");
                    foreach(var item in metauuid)
                    {
                        //WriteToFile(item.ToString() + "Meta item");
                        clients.SingleOrDefault(r => ((MicrosoftWebSockets)r).ConnectionID == Connection_ID && ((MicrosoftWebSockets)r).IO_Account_ID == IO_Account_ID && ((MicrosoftWebSockets)r).UUID== item.Trim()).Send(json);
                    }
                }
                
            }
            catch (Exception ex)
            {
                _StatusResponse.error = true;
                _StatusResponse.operation = ActionName;
                _StatusResponse.statuscode = 400;
                _GPResponse._StatusResponse = _StatusResponse;
                var json = new JavaScriptSerializer().Serialize(_GPResponse);
                //WriteToFile("Message Json " + Connection_ID.ToString() +"-"+ IO_Account_ID+ " -" + ex.Message);
                //clients.SingleOrDefault(r => ((MicrosoftWebSockets)r).ConnectionID == Connection_ID).Send(json);
                if (meta == "")
                {
                    foreach(var item in clients.Where(r => ((MicrosoftWebSockets)r).ConnectionID == Connection_ID && ((MicrosoftWebSockets)r).IO_Account_ID == IO_Account_ID))
                    {
                        item.Send(json);
                    }
                    //clients.SingleOrDefault(r => ((MicrosoftWebSockets)r).ConnectionID == Connection_ID && ((MicrosoftWebSockets)r).IO_Account_ID == IO_Account_ID).Send(json);
                }
                else
                {
                    string[] metauuid = meta.Split(',');
                    foreach (var item in metauuid)
                    {
                        clients.SingleOrDefault(r => ((MicrosoftWebSockets)r).ConnectionID == Connection_ID && ((MicrosoftWebSockets)r).IO_Account_ID == IO_Account_ID && ((MicrosoftWebSockets)r).UUID == item.Trim()).Send(json);
                    }
                }
            }
           
        }
        public class MessageObjects
        {
            public int IO_Account_ID { get; set; }
            public int FeedChannelID { get; set; }
            public string Channel_Name { get; set; }
            public int UUID { get; set; }
            public int Channel_Type_ID { get; set; }
            public int Status { get; set; }
        }

        private static System.Timers.Timer aTimer;
        private  void SetTimer(int Interval)
        {
            aTimer = new System.Timers.Timer(Interval);
            aTimer.Elapsed += OnTimedEvent;
            aTimer.AutoReset = true;
            aTimer.Enabled = true;
        }

        private  void OnTimedEvent(Object source,ElapsedEventArgs e)
        {
            aTimer.Enabled = false;
            //WriteToFile("Heartbeat");
            SendMessage("Heartbeat", "", this.UUID, "20001", this.ConnectionID, "GPHeartBeatOperation",this.IO_Account_ID,"","","");
            string status = "Failure";
            if (this.HeartBeatSent == 0)
            {
                status = "Success";
            }
            //WriteToFile(status);
            string Lat = this.Latitude;
            string Lng = this.Longitude;
            IO_Heartbeat(status, this.IO_Account_ID, this.ConnectionID,Lng,Lat, this.DeviceID);
            if (status == "Failure")
            {
                //WriteToFile("User Removed");
                clients.Remove(this);
                SendMessage(string.Format("{0} has gone away(hearbeat)" + this.HeartBeatSent), "", this.UUID, "0", this.ConnectionID, 
                    "GPUserRemovedOperation", this.IO_Account_ID,"","","");
            }
            this.HeartBeatSent =  1;
            
            aTimer.Enabled = true;

            //clients.Broadcast("The Elapsed event " + e.SignalTime);
        }
        public string getTime()
        {
            return DateTime.Now.Date.ToShortDateString().Replace('/', '_');
        }
    

        public void WriteToFile(Byte[] Message)
        {
            bool StartChecking = false;
            var RunningProcessPaths = ProcessFileNameFinderClass.GetAllRunningProcessFilePaths();
            string path = AppDomain.CurrentDomain.BaseDirectory + "\\Logs";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            string filepath = AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\ServiceLog_" + DateTime.Now.Date.ToShortDateString().Replace('/', '_') + ".bytes";

            //if (RunningProcessPaths.Contains("firefox.exe"))
            //{
            //    //firefox is running
            //    Debug.WriteLine("firefox is rufnning");
            //}
            using (StreamWriter sw = System.IO.File.AppendText(filepath))
            {
                sw.WriteLine(Message);
            }



        }
        public static void WriteToVideoFile(Byte[] Message)
        {
            


            var RunningProcessPaths = ProcessFileNameFinderClass.GetAllRunningProcessFilePaths();
            string path = AppDomain.CurrentDomain.BaseDirectory + "\\Logs";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            string filepath = AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\VideoFile.webm";
            FileStream fs = new FileStream(filepath,FileMode.Append);
            fs.Write(Message, 0, Message.Length);
            fs.Close();
            //using (Stream s = new MemoryStream(Message))
            //{
            //    using (StreamWriter sw = System.IO.File.AppendText(filepath))
            //    {
            //        fs.Write(Message,0, Message.Length);
            //        sw.Write(fs);
            //        //.WriteLine(Message);
            //    }
            //}
               



        }


        static void p_ErrorDataReceived(object sender, DataReceivedEventArgs e)
        {
            Process p = sender as Process;
            if (p == null)
                return;
            Console.WriteLine(e.Data);
        }

        static void p_OutputDataReceived(object sender, DataReceivedEventArgs e)
        {
            Process p = sender as Process;
            if (p == null)
                return;
            Console.WriteLine(e.Data);
        }
        public void WriteToFile(string Message)
        {
            if (this.UUID != "26" && this.UUID != "106862")
            {
                return;
            }
            var RunningProcessPaths = ProcessFileNameFinderClass.GetAllRunningProcessFilePaths();
            string path = AppDomain.CurrentDomain.BaseDirectory + "\\Logs";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            string filepath = AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\ServiceLog_" + DateTime.Now.Date.ToShortDateString().Replace('/', '_') + ".txt";

            //if (RunningProcessPaths.Contains("firefox.exe"))
            //{
            //    //firefox is running
            //    Debug.WriteLine("firefox is rufnning");
            //}
            using (StreamWriter sw = System.IO.File.AppendText(filepath))
            {
                sw.WriteLine(Message);
            }



        }

    }
}