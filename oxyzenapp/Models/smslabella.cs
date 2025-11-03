using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Net;
using System.Data.SqlClient;

/// <summary>
/// Summary description for smslabella
/// </summary>

namespace L4sms
{
    public class smslabella
    {
        public smslabella()
        {

        }
        /// private const string referalUrl = "http://transms.inventiveinformatics.com/WebServiceSMS.aspx";
        private const string referalUrl = "http://www.smslane.com/vendorsms/pushsms.aspx";
        //   private const string smsCountUrl = "http://transms.inventiveinformatics.com/Webservicesms_get_userbalance.aspx";
        private string username;
        public string Username
        {
            get { return username; }
            set { username = value; }

        }

        private string password;
        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public string SendSMS(SMSmessage message)//here we pass a structure variable
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=13.126.193.5;Initial Catalog=oxyzen_homes;user id=SA; password=SYS1290()1!");
                SqlDataAdapter adp = new SqlDataAdapter(" exec oxyzen_homes.dbo.fetchsmsdetail @WebSite_ID=6", con);
                DataTable dt = new DataTable();
                adp.Fill(dt);
                string Message = HttpUtility.UrlEncode(message.message.ToString());
                WebClient wc = new WebClient();

                wc.QueryString.Add("user", "uloyal1");
                wc.QueryString.Add("password", "382322");
                wc.QueryString.Add("msisdn", "6396911076");
                wc.QueryString.Add("msg", Message);
                wc.QueryString.Add("sid", "OXYZEN");
                wc.QueryString.Add("fl", "0");
                wc.QueryString.Add("gwid", "2");
                //wc.QueryString.Add("tempid", message.sms_id);
                Stream responseStream = wc.OpenRead("http://www.smslane.com/vendorsms/pushsms.aspx");
                StreamReader sr = new StreamReader(responseStream);
                string responseString = sr.ReadToEnd();

                sr.Close();
                responseStream.Close();

                if (responseString == "True")
                {
                    return "Message Sent";
                }
                else
                {
                    return responseString;
                }
            }
            catch (WebException wx)
            {
                return "Message sending failed!!";
            }
        }

        public string Send(SMSmessage message)//here we pass a structure variable
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=13.126.193.5;Initial Catalog=oxyzen_homes;user id=com_ode; password=ode!12@@@))@@");
                SqlDataAdapter adp = new SqlDataAdapter(" exec oxyzen_homes.dbo.fetchsmsdetail @WebSite_ID=6,@Type='Transactional'", con);
                DataTable dt = new DataTable();
                adp.Fill(dt);
               
                //string referalurl = "http://www.smslane.com/vendorsms/pushsms.aspx?user=uloyal1&password=382322&msisdn="+ message.recipient + "&msg="+ message.message.ToString() + "&sid=OXYZEN&fl=0&gwid=2";
                WebClient wc = new WebClient();

                wc.QueryString.Add("user", dt.Rows[0]["User_Name"].ToString());
                wc.QueryString.Add("password", dt.Rows[0]["Password"].ToString());
                wc.QueryString.Add("msisdn", message.recipient);
                wc.QueryString.Add("msg", message.message.ToString());
                wc.QueryString.Add("sid", dt.Rows[0]["SMS_Vendor_Name"].ToString());
                wc.QueryString.Add("fl", "0");
                wc.QueryString.Add("gwid", "2");
                string senderstring = dt.Rows[0]["SMS_URl"].ToString();
                //   wc.QueryString.Add("tempid", message.sms_id);
                Stream responseStream = wc.OpenRead(dt.Rows[0]["SMS_URl"].ToString());
                StreamReader sr = new StreamReader(responseStream);
                string responseString = sr.ReadToEnd();

                sr.Close();
                responseStream.Close();
                //"Messages Sent Successfully"
                if (responseString == "True")
                {
                    return "Message Sent";
                }
                else
                {
                    return responseString;
                }

            }
            catch (WebException wx)
            {
                return "Message sending failed!!";
            }
        }

        public string SendPromotional(SMSmessage message)//here we pass a structure variable
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=13.126.193.5;Initial Catalog=oxyzen_homes;user id=SA; password=SYS1290()1!");
                SqlDataAdapter adp = new SqlDataAdapter(" exec fetchsmsdetail @WebSite_ID=3,@Type='Promotional'", con);
                DataTable dt = new DataTable();
                adp.Fill(dt);


                WebClient wc = new WebClient();

                wc.QueryString.Add("user", dt.Rows[0]["User_Name"].ToString());
                wc.QueryString.Add("password", dt.Rows[0]["Password"].ToString());
                wc.QueryString.Add("msisdn", message.recipient);
                wc.QueryString.Add("msg", message.message.ToString());
                wc.QueryString.Add("sid", dt.Rows[0]["SMS_Vendor_Name"].ToString());
                wc.QueryString.Add("fl", "0");
                wc.QueryString.Add("gwid", "0");
                //   wc.QueryString.Add("tempid", message.sms_id);
                Stream responseStream = wc.OpenRead(dt.Rows[0]["SMS_URl"].ToString());
                StreamReader sr = new StreamReader(responseStream);
                string responseString = sr.ReadToEnd();

                sr.Close();
                responseStream.Close();
                //"Messages Sent Successfully"
                if (responseString == "True")
                {
                    return "Message Sent";
                }
                else
                {
                    return responseString;
                }

            }
            catch (WebException wx)
            {
                return "Message sending failed!!";
            }
        }
    }

    public struct SMSmessage
    {
        public string recipient;
        public string message;
        public string Type;
        public string from;
        public string sms_id;

        public static implicit operator SMSmessage(Exception v)
        {
            throw new NotImplementedException();
        }
    }
}
