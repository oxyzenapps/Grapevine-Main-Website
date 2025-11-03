using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using System.Configuration;
using System.Xml.Linq;

namespace OxyzenHomes
{
    public class ConnnectionMaster
    {
        private const string Url = "http://www.smslane.com/vendorsms/pushsms.aspx";
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["dbconnection"].ConnectionString.ToString());
        SqlConnection conOXY = new SqlConnection(ConfigurationManager.ConnectionStrings["dbconnectionOXY"].ConnectionString.ToString());
        //SqlConnection con = new SqlConnection("Data Source=13.126.193.5; Initial Catalog=oxyzen_homes;user id=com_ode; password=comYO#@R!zz1I#R");
        //SqlConnection con = new SqlConnection("Data Source=INEVNTIVE-PC;Initial Catalog=oxyzen_homes;Integrated Security=true;");
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();
        string connectionString = ConfigurationManager.ConnectionStrings["dbconnectionOXY"].ConnectionString;

        public void OpenCoonection()
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

        }
        public void CloseCoonection()
        {
            con.Close();
        }
        public void OpenConnectionOXY()
        {
            if (conOXY.State == ConnectionState.Closed)
            {
                conOXY.Open();
            }

        }
        public void CloseConnectionOXY()
        {
            conOXY.Close();
        }
        public int InsertUpdateCommand(string Query)
        {
            int i = 0;
            try
            {
                OpenCoonection();
                SqlCommand cmd = new SqlCommand(Query, con);
                i = Convert.ToInt32(cmd.ExecuteScalar());
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                i = 0;
            }
            return i;
        }
        public int InsertUpdateCommandWithParams(string query, object parameters = null)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Add parameters if provided
                    if (parameters != null)
                    {
                        foreach (var prop in parameters.GetType().GetProperties())
                        {
                            cmd.Parameters.AddWithValue("@" + prop.Name, prop.GetValue(parameters) ?? DBNull.Value);
                        }
                    }

                    // Open connection
                    if (con.State != System.Data.ConnectionState.Open)
                        con.Open();

                    // Execute and return affected rows
                    int result = cmd.ExecuteNonQuery();

                    return result;
                }
            }
            catch (Exception ex)
            {
                // Optional: log the exception
                return 0;
            }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                    con.Close();
            }
        }

        public async Task<DataTable> ExcecuteProcedure(string ProcedureName, object[] ParameterList)
        {
            string s = "";
            string query = "";
            int i = 0;
            if (ParameterList != null)
            {
                if (ParameterList.Count() > 0)
                {
                    foreach (var item in ParameterList)
                    {
                        Type data = item.GetType();
                        if (i == 0)
                        {
                            s = data.FullName == "System.String" || data.FullName == "System.DateTime" ? "'" + item.ToString() + "'" : item.ToString();
                            i = i + 1;
                        }
                        else
                        {
                            s = s + "," + (data.FullName == "System.String" || data.FullName == "System.DateTime" ? "'" + item.ToString() + "'" : item.ToString());
                            i = i + 1;
                        }

                    }
                }
            }
            if (ParameterList != null)
            {
                if (ParameterList.Count() > 0)
                {
                    query = "exec " + ProcedureName + " " + s;
                }
                else
                {
                    query = "exec " + ProcedureName;
                }
            }
            else
            {
                query = "exec " + ProcedureName;
            }


            return await GetRecord(query);
        }
        public async Task<DataTable> GetRecord(string query)
        {
            DataTable dt = new DataTable();
            try
            {
              
                OpenCoonection();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.CommandTimeout = 0;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                con.Close();


            }
            catch(Exception ex)
            {
                con.Close();
            }
            return dt;
        }

        public DataTable GetRecordWithDataTable(string query)
        {
            DataTable dt = new DataTable();
            try
            {
                string SetArithAbort = "SET ARITHABORT ON;";
                query = SetArithAbort + " " + query;
                OpenCoonection();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.CommandTimeout = 0;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                con.Close();


            }
            catch (Exception ex)
            {
                con.Close();
            }
            return dt;
        }

        public DataTable SelectREcord(string query)
        {
            DataTable dt = new DataTable();
            try
            {
                OpenCoonection();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.CommandTimeout = 0;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                CloseCoonection();

            }
            catch (Exception ex)
            {
                CloseCoonection();
            }
            return dt;
        }
        public int ExecuteLeads(DataTable dataTable)
        {
            int i = 0;
            try
            {
                OpenConnectionOXY();
                SqlCommand cmd = new SqlCommand("AddLeads", conOXY);
                //SqlCommand cmd = new SqlCommand(query, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = conOXY;
                cmd.CommandTimeout = 0;
                cmd.Parameters.AddWithValue("@TVP", dataTable);
                cmd.ExecuteNonQuery();
                i = 1;
                CloseConnectionOXY();
            }
            catch (Exception ex)
            {
                i = 0;
            }
            return i;
        }
        public DataSet ExcecuteProcedureWithDataset(string ProcedureName, object[] ParameterList)
        {
            string s = "";
            string query = "";
            int i = 0;
            try
            {
              
                if (ParameterList != null)
                {
                    if (ParameterList.Count() > 0)
                    {
                        foreach (var item in ParameterList)
                        {
                            Type data = item.GetType();
                            if (i == 0)
                            {
                                s = data.FullName == "System.String" || data.FullName == "System.DateTime" ? "'" + item.ToString() + "'" : item.ToString();
                                i = i + 1;
                            }
                            else
                            {
                                s = s + "," + (data.FullName == "System.String" || data.FullName == "System.DateTime" ? "'" + item.ToString() + "'" : item.ToString());
                                i = i + 1;
                            }

                        }
                    }
                }
                if (ParameterList != null)
                {
                    if (ParameterList.Count() > 0)
                    {
                        query = "exec " + ProcedureName + " " + s;
                    }
                    else
                    {
                        query = "exec " + ProcedureName;
                    }
                }
                else
                {
                    query = "exec " + ProcedureName;
                }
            }
            catch(Exception ex)
            {
                con.Close();
            }
        

            return GetRecordWithDataset(query);
        }

        public DataSet GetRecordWithDataset(string query)
        {
            DataSet dt = new DataSet();
            try
            {

                OpenCoonection();
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                //da.SelectCommand.CommandTimeout = 0;
                da.Fill(dt);
                con.Close();
            }
            catch(Exception ex)
            {
                con.Close();
            }
            return dt;
        }
        //public async Task InsertXmlToDatabase(XNode xml, string ADID, string EntityFeedChannelID, string ThirdPartyAppID)
        //{
        //    OpenCoonection();
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    cmd.Parameters.Add(new SqlParameter("@XmlData", SqlDbType.Xml) { Value = xml.ToString() });
        //    cmd.Parameters.Add(new SqlParameter("@ADID", SqlDbType.VarChar, 50) { Value = ADID });
        //    cmd.Parameters.Add(new SqlParameter("@EntityFeedChannelID", SqlDbType.VarChar, 50) { Value = EntityFeedChannelID });
        //    cmd.Parameters.Add(new SqlParameter("@ThirdPartyAppID", SqlDbType.VarChar, 50) { Value = ThirdPartyAppID });

        //    cmd.ExecuteNonQuery();
        //    con.Close();

        //}
        public void InsertXmlToDatabase(XNode xml, string ADID, string EntityFeedChannelID, string ThirdPartyAppID, string Type, string AccountID="")
        {
            int i = 0;
            try
            {
                OpenConnectionOXY();
                SqlCommand cmd = new SqlCommand("OH_Insert_ADData", conOXY);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = conOXY;
                cmd.CommandTimeout = 0;

                cmd.Parameters.Add(new SqlParameter("@XmlData", SqlDbType.Xml) { Value = xml.ToString() });
                cmd.Parameters.Add(new SqlParameter("@ADID", SqlDbType.VarChar, 50) { Value = ADID });
                cmd.Parameters.Add(new SqlParameter("@EntityFeedChannelID", SqlDbType.VarChar, 50) { Value = EntityFeedChannelID });
                cmd.Parameters.Add(new SqlParameter("@ThirdPartyAppID", SqlDbType.VarChar, 50) { Value = ThirdPartyAppID });
                cmd.Parameters.Add(new SqlParameter("@Type", SqlDbType.VarChar, 50) { Value = Type });
                cmd.Parameters.Add(new SqlParameter("@AccountID", SqlDbType.VarChar, 50) { Value = AccountID });
                cmd.ExecuteNonQuery();
                i = 1;
                CloseConnectionOXY();
            }
            catch (Exception ex)
            {
                i = 0;
            }
        }
        public int InsertXmlData(XNode xml, string ADID, string EntityFeedChannelID, string ThirdPartyAppID, string Type, string AccountID = "")
        {
            int result = 0; // default if something fails
            try
            {
                OpenConnectionOXY();

                using (SqlCommand cmd = new SqlCommand("OH_Insert_ADData", conOXY))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 0;

                    // Input parameters
                    cmd.Parameters.Add(new SqlParameter("@XmlData", SqlDbType.Xml) { Value = xml.ToString() });
                    cmd.Parameters.Add(new SqlParameter("@ADID", SqlDbType.VarChar, 50) { Value = ADID });
                    cmd.Parameters.Add(new SqlParameter("@EntityFeedChannelID", SqlDbType.VarChar, 50) { Value = EntityFeedChannelID });
                    cmd.Parameters.Add(new SqlParameter("@ThirdPartyAppID", SqlDbType.VarChar, 50) { Value = ThirdPartyAppID });
                    cmd.Parameters.Add(new SqlParameter("@Type", SqlDbType.VarChar, 50) { Value = Type });
                    cmd.Parameters.Add(new SqlParameter("@AccountID", SqlDbType.VarChar, 50) { Value = AccountID });

                    // Output parameter
                    SqlParameter outputParam = new SqlParameter("@response", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputParam);

                    // Execute
                    cmd.ExecuteNonQuery();

                    // Read output parameter
                    result = (int)outputParam.Value;
                }

                CloseConnectionOXY();
            }
            catch (Exception ex)
            {
                result = 0;
            }

            return result;
        }


        public string Sendsms(SMSMessage message)//here we pass a structure variable
        {
            try
            {

                WebClient wc = new WebClient();

                wc.QueryString.Add("user", "uloyal1");
                wc.QueryString.Add("password", "382322");
                wc.QueryString.Add("msisdn", message.recipient);
                wc.QueryString.Add("msg", message.message);
                wc.QueryString.Add("sid", "OXYZEN");
                wc.QueryString.Add("fl", "0");
                wc.QueryString.Add("gwid", "2");
                Stream responseStream = wc.OpenRead(Url);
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
        public void send_sms(string message, string mobileno, string sms_id)
        {
            SMSMessage msg = new SMSMessage();
            msg.message = message;
            msg.from = "s";
            msg.recipient = mobileno;
            msg.Type = "N";
            msg.sms_id = sms_id;
            try
            {
                string chk = Sendsms(msg);
            }
            catch
            {
            }
        }
        public struct SMSMessage
        {

            public string recipient;
            public string message;
            public string Type;
            public string from;// = string.Empty;
            public string sms_id;
        }
        
    }
}
