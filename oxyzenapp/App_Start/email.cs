using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Net.Mail;
using System.Net;
using System.Web.Script.Serialization;
using System.IO;

namespace OxyzenHomes
{
    public class email
    {
        ConnnectionMaster con = new ConnnectionMaster();
        public void verifymail_search(string userid, string encuserid, string name)
        {
            string mailfrom = "support@oxyzenhomes.com";
            string mailto = userid;
            StringBuilder sb = new StringBuilder();
            sb.Append(@"<body>
<div style='width:100%;min-height:100%;margin:10px auto;padding:0;background-color:#ffffff;font-family:Arial, Tahoma, Verdana, sans-serif;font-size:13px;text-align:center;' id='yui_3_16_0_ym19_1_1469245455112_9676'>    
        
        <table width='100%' cellspacing='0' cellpadding='0' style='overflow-x:auto;max-width:600px;border-left:solid 1px #69b328;border-right:solid 1px #69b328; border-top: 1px solid #69b328; border-bottom:2px solid #efefef; padding:10px 0px;' id='yui_3_16_0_ym19_1_1469245455112_9675'>
                <tbody id='yui_3_16_0_ym19_1_1469245455112_9674'>
    <tr id='yui_3_16_0_ym19_1_1469245455112_9673'>
                    <td width='10' bgcolor='#fff' style='width:10px;background-color:#fff;'>&nbsp;</td>
                    <td width='565' height='50' align='left' valign='middle' bgcolor='#fff' id='yui_3_16_0_ym19_1_1469245455112_9672'  style='padding: 2px 0px;'>
                      <div align='left'><a rel='nofollow' target='_blank' href='http://oxyzenhomes.com/' style='text-decoration:none;outline:none;color:#ffffff;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9671'>
                      <img border='0' height='40' src='http://oxyzenhomes.com/assets/img/oxizen-logo.png' alt='oxyzenhomes.com' style='border:none;' id='yui_3_16_0_ym19_1_1469245455112_9670'>
                      </a> </div></td>
                    <td width='707' height='50' align='right' valign='middle' bgcolor='#fff' >
                    <div align='right'>
<a href='https://twitter.com/oxyzenhomes' target='_blank'><img src='http://easyloandeals.com/homeimages/tw-icon.png' width='35' height='35' style='padding:1px;'></a>
<a href='https://www.linkedin.com/company/oxyzenhomes' target='_blank'><img src='http://easyloandeals.com/homeimages/lin-icon.png' width='35' height='35' style='padding:1px;'></a>
<a href='https://www.facebook.com/OxyzenHomes' target='_blank'><img src='http://easyloandeals.com/homeimages/fb-icon.png' width='35' height='35' style='padding:1px;'></a>
<a href='#' target='_blank'><img src='http://easyloandeals.com/homeimages/google-icon.png' width='35' height='35' style='padding:1px;'></a>
<a href='#' target='_blank'><img src='http://easyloandeals.com/homeimages/pin-icon.png' width='35' height='35' style='padding:1px;'></a>
                    
                                        </div></td>
                    <td width='10' bgcolor='#fff' style='width:10px;background-color:#fff;'>&nbsp;</td>
                </tr>
            </tbody></table>

        <table width='100%' cellspacing='0' cellpadding='0' style='overflow-x:auto;max-width:600px;border-left:solid 1px #69b328;border-right:solid 1px #69b328;' id='yui_3_16_0_ym19_1_1469245455112_9720'>
            <tbody id='yui_3_16_0_ym19_1_1469245455112_9719'><tr id='yui_3_16_0_ym19_1_1469245455112_9718'>
                <td align='left' valign='top' style='color:#2c2c2c;display:block;line-height:20px;font-weight:300;margin:0 auto;clear:both;background-color:#ffffff;padding:20px;' bgcolor='#F9F9F9' id='yui_3_16_0_ym19_1_1469245455112_9717'>
                        <p style='padding:0;margin:0;font-size:16px;font-weight:bold;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9721'> Dear <a rel='nofollow' ymailto='mailto:" + @userid + "' target='_blank' href='mailto:" + userid + @"' id='yui_3_16_0_ym19_1_1469245455112_9768'>" + name + @"</a> ,  
                        </p>
                        <p style='padding:0;margin:0;color:#565656;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9728'>Greetings from Oxyzen Homes</p>
                        <br>
                        <p style='padding:0;margin:0;color:#565656;line-height:22px;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9727'>
                            You received this email because you filled out a form on OxyzenHomes.com indicating that you have to verify your email for further process.
                        </p><br>
                        <p style='text-align:center;padding:0;margin:0;' align='center' id='yui_3_16_0_ym19_1_1469245455112_9722'>
                          <a rel='nofollow' style='width:310px;margin:0px auto;background-color:#69B328;text-align:center;border:#a5ce54 solid 1px;padding:10px 10px;text-decoration:none;border-radius:2px;display:block;color:#fff;font-size:13px;' target='_blank' href='http://oxyzenhomes.com/confirm.html?yu=" + encuserid + @"'>
                          <span style='color:#ffffff;font-size:13px;background-color:#69B328; padding:0px 10px;'>CLICK HERE TO VERIFY</span>
                          </a>
                        </p><br>
                        <p style='padding:0;margin:0;color:#565656;line-height:22px;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9723'>
                            If a new window doesn't open automatically please copy the URL below and paste it in your browser to manually complete the process. 
                        </p><br>
                        <p style='padding:0;margin:0;color:#565656;line-height:22px;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9724'>
                            <a rel='nofollow' target='_blank' href='http://oxyzenhomes.com/confirm.html?yu=" + encuserid + @"' id='yui_3_16_0_ym19_1_1469245455112_9725'>http://oxyzenhomes.com/confirm.html?yu=" + encuserid + @"</a>
                        </p><br>
                        <p style='padding:0;margin:0;color:#565656;line-height:22px;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9726'>
                            
                        </p>
                </td>
            </tr>
        </tbody></table>


  <div dir='ltr' style='text-align:left;background-color:#ffffff;width:558px;padding:20px;border:solid 1px #e6e6e6; border-left: #69b328 1px solid; border-right: #69b328 1px solid; border-top:none;'>Thanks,
    <br>
    The Oxyzen Homes Team</div>
  <table width='100%' cellspacing='0' cellpadding='0' style='overflow-x:auto;max-width:600px;border:solid 1px #69b328;border-top:none; '>
                <tbody>
                 <tr>
                    <td valign='top' align='center' style='text-align:center;background-color:#ffffff;display:block;margin:0 auto;clear:both;padding:15px 40px;' bgcolor='#F9F9F9'>
                      <div style='padding:0px;margin:0px 0px 7px; color: #63ac1f;'>    Sent with<span style='color:#ff0000'> &#9829;</span> from OxyzenHomes.com<br clear='none'>
                      </div>
                        <p style='padding:10px 0 0 0;margin:0;border-top:solid 1px #cccccc;font-size:11px;color:#565656;'>
                            24x7 Customer Support&nbsp; | &nbsp;Easy to Use&nbsp; 
                        </p>
                    </td>
                 </tr>
                </tbody>
  </table>

</div>

</body>");
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(mailfrom);
                mail.To.Add(mailto);
                mail.CC.Add("nirdosh@inventive.in");
                mail.Subject = "Verify Email";
                mail.Body = sb.ToString();
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "email-smtp.us-east-1.amazonaws.com"; //Host name
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.Credentials = new System.Net.NetworkCredential
              ("AKIAID4CTM6TAZP5NX7Q", "Akx+muLlF5UnPGms8c39Jx/YZapLKvDntPoMR9DCx9TJ");
                smtp.Send(mail);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public void verifymailID(string usermail, string mailformat, string name)
        {
            string mailfrom = "support@oxyzenhomes.com";
            string mailto = usermail;
            StringBuilder sb = new StringBuilder();
            sb.Append(mailformat);
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(mailfrom);
                mail.To.Add(mailto);
                mail.CC.Add("nirdosh@inventive.in");
                mail.Subject = "Verify Email";
                mail.Body = sb.ToString();
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "email-smtp.us-east-1.amazonaws.com"; //Host name
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.Credentials = new System.Net.NetworkCredential
              ("AKIAID4CTM6TAZP5NX7Q", "Akx+muLlF5UnPGms8c39Jx/YZapLKvDntPoMR9DCx9TJ");
                smtp.Send(mail);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void SentMail(string usermail, string mailformat, string name,string subject)
        {
            string mailfrom = "support@oxyzenhomes.com";
            string mailto = usermail;
            StringBuilder sb = new StringBuilder();
            sb.Append(mailformat);
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(mailfrom);
                mail.To.Add(mailto);
                mail.Subject = subject;
                mail.Body = sb.ToString();
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "email-smtp.us-east-1.amazonaws.com"; //Host name
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.Credentials = new System.Net.NetworkCredential
              ("AKIAID4CTM6TAZP5NX7Q", "Akx+muLlF5UnPGms8c39Jx/YZapLKvDntPoMR9DCx9TJ");
                smtp.Send(mail);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void support_interactionmail(string WebsiteID, string Interaction_ID, string applicant_id)
        {
            DataSet dt = con.GetRecordWithDataset(" exec show_subtypefooter_socialmedia @website_id=" + WebsiteID + ";select email,isnull((select AppTokenkey from [ode].dbo.contact_information where applicant_id='" + applicant_id + "'),'') as AppTokenkey from ode.dbo.login_master l where l.applicant_id='" + applicant_id + "' ");
            DataTable dtint = con.GetRecordWithDataTable(" exec ode.dbo.get_interactionrecord @Interaction_ID='" + Interaction_ID + "'");
            string mailfrom = dt.Tables[0].Rows[0]["Website_Support_EmailId"].ToString();
            string mailto = dt.Tables[0].Rows[0]["Website_Support_EmailId"].ToString();
            string mailassociate = dt.Tables[1].Rows[0]["email"].ToString();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"<body>
                <style>
                    .rating--box {
                display: inline;
            }
                    .meta {
                display: inline-block;
                letter-spacing: 0;
                vertical-align: middle;
            }
                    .tabs-wrapper input[type=radio] {
                margin-left: 4px;
                border-style: none;
                outline: none;
                margin-top: 0px;
            }
                    input[type='checkbox'], input[type='radio'] {
                -webkit-box-sizing: border-box;
                -moz-box-sizing: border-box;
                box-sizing: border-box;
                padding: 0;
                line-height: normal;
                margin: 4px 0 0;
            }
                    .rating--star {
                color: #98c94b;
            }
                </style>
            <div style='width:100%;min-height:100%;margin:10px auto;padding:0;background-color:#ffffff;font-family:Arial, Tahoma, Verdana, sans-serif;font-size:13px;text-align:center; border-radius:7px' id='yui_3_16_0_ym19_1_1469245455112_9676'>    

                    <table width='100%' cellspacing='0' cellpadding='0' style='overflow-x:auto;max-width:600px;border-left:solid 1px #08419a;border-right:solid 1px #08419a; border-top: 1px solid #08419a; border-bottom:2px solid #efefef; padding:10px 0px;' id='yui_3_16_0_ym19_1_1469245455112_9675'>
                            <tbody id='yui_3_16_0_ym19_1_1469245455112_9674'>
                <tr id='yui_3_16_0_ym19_1_1469245455112_9673'>
                                <td width='10' bgcolor='#E7E7E7' style='width:10px;background-color:#fff;'>&nbsp;</td>
                                <td width='565' height='50' align='left' valign='middle' bgcolor='#fff' id='yui_3_16_0_ym19_1_1469245455112_9672'  style='padding: 2px 0px;'>
                                  <div align='left'><a rel='nofollow' target='_blank' href='http://oxyzenhomes.com/' style='text-decoration:none;outline:none;color:#ffffff;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9671'>
                <img border='0' height='40' src=" + dt.Tables[0].Rows[0]["website_logo"].ToString() + @" alt='oxyzenhomes.com' style='border:none;' id='yui_3_16_0_ym19_1_1469245455112_9670'>
            </a> </div></td>
                                <td width='707' height='50' align='right' valign='middle' bgcolor='#fff' >
                                <div align='right'>
            <a href=" + dt.Tables[0].Rows[0]["Twitter"].ToString() + @" target='_blank'><img src='http://easyloandeals.com/homeimages/tw-icon.png' width='35' height='35' style='padding:1px;'></a>
            <a href=" + dt.Tables[0].Rows[0]["Linkdin"].ToString() + @" target='_blank'><img src='http://easyloandeals.com/homeimages/lin-icon.png' width='35' height='35' style='padding:1px;'></a>
            <a href=" + dt.Tables[0].Rows[0]["Facebook"].ToString() + @" target='_blank'><img src='http://easyloandeals.com/homeimages/fb-icon.png' width='35' height='35' style='padding:1px;'></a>
            <a href=" + dt.Tables[0].Rows[0]["Google"].ToString() + @" target='_blank'><img src='http://easyloandeals.com/homeimages/google-icon.png' width='35' height='35' style='padding:1px;'></a>
            <a href=" + dt.Tables[0].Rows[0]["Pinterest"].ToString() + @" target='_blank'><img src='http://easyloandeals.com/homeimages/pin-icon.png' width='35' height='35' style='padding:1px;'></a>

                                                    </div></td>
                                <td width='10' bgcolor='#fff' style='width:10px;background-color:#fff;'>&nbsp;</td>
                            </tr>
                        </tbody></table>

                    <table width='100%' cellspacing='0' cellpadding='0' style='overflow-x:auto;max-width:600px;border-left:solid 1px #08419a;border-right:solid 1px #08419a;' id='yui_3_16_0_ym19_1_1469245455112_9720'>
                        <tbody id='yui_3_16_0_ym19_1_1469245455112_9719'><tr id='yui_3_16_0_ym19_1_1469245455112_9718'>
                            <td align='left' valign='top' style='color:#2c2c2c;display:block;line-height:20px;font-weight:300;margin:0 auto;clear:both;background-color:#ffffff;padding:20px;' bgcolor='#F9F9F9' id='yui_3_16_0_ym19_1_1469245455112_9717'>
                                    <p style='padding:0;margin:0;font-size:16px;font-weight:bold;font-size:13px;'>" + dtint.Rows[0]["full_name"].ToString() + @"
                                    </p>
                                    <p style='padding:0;margin:0;color:#565656;font-size:13px;'>
                                        <table style ='padding:0;margin:0;color:#565656;font-size:13px;'>
            <tr>
                                                <td><img src='http://oxyzenhomes.com/images/message.png' /></td>
                                                <td>" + dtint.Rows[0]["email"].ToString() + @" </td>
                                            </tr>
                                        </table>
                                    </p>

                                <p style='padding:0;margin:0;color:#565656;font-size:13px;'>
                                    <table style='padding:0;margin:0;color:#565656;font-size:13px;'>
                                        <tr>
                                            <td><img src='http://oxyzenhomes.com/images/phone.png' /></td>
                                            <td> " + dtint.Rows[0]["mobile"].ToString() + @"</td>
                                        </tr>
                                    </table>
                                </p>
                                <p style='padding:0;margin:0;color:#565656;font-size:13px;'>
                                    <table style='padding:0;margin:0;color:#565656;font-size:13px;'>
                                        <tr>
                                            <td style='vertical-align:top;'><img src='http://oxyzenhomes.com/images/message.png' /></td>
                                            <td>" + dtint.Rows[0]["Interaction_Message"].ToString() + @"</td>
                                        </tr>
                                    </table>
                                </p>
                                <p>
                                <p style='padding:0;margin:0;font-size:16px;font-weight:bold;font-size:13px;'>
                                  Interaction Information
                                </p>
            <table width='100%' border='0' cellspacing='0' cellpadding='0'>
            <tr>
            <td style='width: 100%; padding:9px;'>
                <table width='100%' cellspacing='0' cellpadding='0' style='border:1px solid #d2d2d2; font-size:13px; line-height:25px; border-radius:4px; color:#8a8a8a'>
                    <tr>
                        <td style=' text-align:center; padding:10px 0px;'>
                            <table style='width:100%; padding: 10px 10px; margin:0;color:#565656;font-size:13px;'>
            <tr style='border-bottom:solid 1px #ececec; height: 30px;'>
                                    <td style='width:50%; font-weight:700; border-bottom:solid 1px #ececec;'>Page Name </td>
                                    <td style='width:50%; border-bottom:solid 1px #ececec;'><span>" + dtint.Rows[0]["PageName"].ToString() + @"</span></td>
                                </tr>
            <tr style='border-bottom:solid 1px #ececec; height: 30px;'>
                                    <td style='width:50%; font-weight:700; border-bottom:solid 1px #ececec;'>Placement </td>
                                    <td style='width:50%; border-bottom:solid 1px #ececec;'><span>" + dtint.Rows[0]["Placement"].ToString() + @"</span></td>
                                </tr>

                                <tr style='border-bottom:solid 1px #ececec;    height: 30px;'>
                                    <td style='width:50%; border-bottom:solid 1px #ececec; font-weight:700;'>Interaction Type </td>
                                    <td style='width:50%; border-bottom:solid 1px #ececec;'><span>" + dtint.Rows[0]["Interaction_TypeDescription"].ToString() + @"</span></td>
                                </tr>
                               ");
            if (dtint.Rows[0]["Form_ButtonName"].ToString() != "")
            {
                sb.Append(@"<tr style='border-bottom:solid 1px #ececec;    height: 30px;'>
                                    <td style='width:50%;  border-bottom:solid 1px #ececec;font-weight:700;'> Form/Button </td>
                                    <td style='width:50%; border-bottom:solid 1px #ececec;'>
                                        <span>" + dtint.Rows[0]["Form_ButtonName"].ToString() + @"                        
                                        </span></td></tr>");
            }
            if (dtint.Rows[0]["ReviewThreadID"].ToString() != "")
            {
                sb.Append(@"<tr style='border-bottom:solid 1px #ececec;    height: 30px;'>
                                    <td style='width:50%;  border-bottom:solid 1px #ececec;font-weight:700;'> Reviews/Rating </td>
                                    <td style='width:50%; border-bottom:solid 1px #ececec;'>
                                        <span> " + dtint.Rows[0]["ThreadTitle"].ToString() + @" / " + dtint.Rows[0]["rating"].ToString() + @"</span></td></tr>");
            }
            if (dtint.Rows[0]["tagtype"].ToString() != "" && dtint.Rows[0]["tagvalue"].ToString() != "")
            {
                sb.Append(@"<tr style='border-bottom:solid 1px #ececec; height: 30px;'>
                                    <td style='width:50%; font-weight:700; border-bottom:solid 1px #ececec;'>Project Name </td>
                                    <td style='width:50%; border-bottom:solid 1px #ececec;'><span>" + dtint.Rows[0]["name"].ToString() + @"</span></td>
                                </tr>");
                for (int i = 0; i < dtint.Rows.Count; i++)
                {
                    sb.Append(@"<tr style='border-bottom:solid 1px #ececec;    height: 30px;'>
                                    <td style='width:50%; border-bottom:solid 1px #ececec; font-weight:700;'>Interaction Tags </td>
                                    <td style='width:50%; border-bottom:solid 1px #ececec;'><span>" + dtint.Rows[i]["tagtype"].ToString() + @"</span></td>
                                </tr>");
                }
            }
            sb.Append(@"</table></td></tr></table></td></tr></table></td></tr></tbody></table>
              <div dir='ltr' style='text-align:left;background-color:#ffffff;width:558px;padding:20px;border:solid 1px #e6e6e6; border-left: #08419a 1px solid; border-right: #08419a 1px solid; border-top:none;'>Thanks,
                <br>
                OxyzenHomes</div>
            <table width='100%' cellspacing='0' cellpadding='0' style='overflow-x:auto;max-width:600px;border:solid 1px #08419a;border-top:none; '>
            <tbody>
            <tr>
            <td valign='top' align='center' style='text-align:center;background-color:#ffffff;display:block;margin:0 auto;clear:both;padding:15px 40px;' bgcolor='#F9F9F9'>
            <div style='padding:0px;margin:0px 0px 7px; color: #08419a;'>    Sent with<span style='color:#ff0000'> &#9829;</span> from oxyzenhomes.com<br clear='none'>
            </div>
            <p style='padding:10px 0 0 0;margin:0;border-top:solid 1px #cccccc;font-size:11px;color:#565656;'>
                                        24x7 Customer Support&nbsp; | &nbsp;Easy to Use&nbsp; 
            </p>
            </td>
            </tr>
            </tbody>
            </table>
            </div>
            </body>");
           // string sms = "New Lead, " + dtint.Rows[0]["full_name"].ToString() + ", " + dtint.Rows[0]["mobile"].ToString() + @", " + dtint.Rows[0]["email"].ToString() + @", " + dtint.Rows[0]["name"].ToString() + @", " + dtint.Rows[0]["Interaction_TypeDescription"].ToString() + @", " + dtint.Rows[0]["Placement"].ToString() + @"";
           // sendnotification(dt.Tables[1].Rows[0]["AppTokenkey"].ToString(), sms);
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(mailfrom);
                mail.To.Add(mailto);
                if (mailassociate != "")
                {
                    mail.To.Add(mailassociate);
                }
                mail.Subject = "Interaction Detail";
                mail.Body = sb.ToString();
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "email-smtp.us-east-1.amazonaws.com"; //Host name
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.Credentials = new System.Net.NetworkCredential
              ("AKIAID4CTM6TAZP5NX7Q", "Akx+muLlF5UnPGms8c39Jx/YZapLKvDntPoMR9DCx9TJ");
                smtp.Send(mail);
            }
            catch (Exception)
            {
                throw;
            }
        }



        public void sharewishlistmail(string friendemail, string wishlistmessage, string WishlistID, string applicantid)
        {

            DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.getwishlistdata @WebsiteID=3,@guest_id='" + applicantid + "',@WishlistNameID='" + WishlistID + "'");
            string mailfrom = "support@oxyzenhomes.com";
            string mailto = friendemail;
            StringBuilder sb = new StringBuilder();
            sb.Append(@"<body>
<div>
    <table style='margin:0;padding:0;line-height:150%;border-spacing:0;width:100%'>
        <tbody>
            <tr style='margin:0;padding:0'>
                <td style='margin:0;padding:0'></td>
                <td style='padding:0;display:block;margin:0 auto!important;clear:both;overflow-x:auto;max-width:610px!important'>
                    <div style='overflow-x:auto;max-width:600px;margin:0 auto;display:block;padding-left:5px;padding-right:5px;padding-bottom:5px;padding-top:0px;padding:0px'>
                        <table style='margin:0;padding:0;line-height:150%;border-spacing:0;margin-bottom:10px;margin-top:10px;width:100%'>
                            <tbody>
                                <tr style='margin:0;padding:0'>
                                    <td style='margin:0;padding:0'></td>
                                    <td style='padding:0;display:block;margin:0 auto!important;clear:both;overflow-x:auto;max-width:610px!important'>
                                        <div style='overflow-x:auto;max-width:600px;margin:0 auto;display:block;padding-left:5px;padding-right:5px;padding-bottom:5px;padding-top:0px;padding:0px'>
                                            <table style='margin:0;padding:0;line-height:150%;border-spacing:0;width:100%'>
                                                <tbody>
                                                    <tr style='margin:0;padding:0'>
                                                        <td style='margin:0;padding:0;text-align:center'>
                                                            <a rel='nofollow' href='http://www.oxyzenhomes.com/Web/Wishlistlist?wishlistid=" + WishlistID + @"' title='OxyzenHomes' style='margin:0;padding:0;color:#ff5a5f;text-decoration:none' target='_blank' data-saferedirecturl='http://www.oxyzenhomes.com/Web/Wishlistlist?wishlistid=" + WishlistID + @"'>
                                                                <img src='http://www.oxyzenhomes.com/assets/img/oxizen-logo.png' border='0' alt='oxyzenhomes' height='60' width='190' style='margin:0;padding:0;overflow-x:auto;max-width:100%;border:0' class='CToWUd'>
                                                            </a>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </div>
                                    </td>
                                    <td style='margin:0;padding:0'></td>
                                </tr>
                            </tbody>
                        </table>

                        <div style='margin:0;padding:0;margin-bottom:37.5px'>
                            <div style='margin:0;padding:0;margin-bottom:25px;margin-top:50px;color:#565a5c;font-size:34px;text-align:center;line-height:40px'>
                                " + dt.Rows[0]["username"].ToString() + @" found some great spots!
                            </div>
                            <div style='margin:0;padding:0;margin-bottom:37.5px;margin-top:37.5px;color:#6f6f6f;font-size:20px;line-height:30px;padding-left:95px;padding-right:95px;text-align:center'>
                                Join this Wish List on OxyzenHomes to add your own favorite places and get one step closer to booking the perfect home.
                            </div>
                            <div style='margin:0;padding:0' align='center'>
                                <a rel='nofollow' href='#m_6584047149517504084_' style='margin:0;padding:0;color:#ff5a5f;text-decoration:none'>
                                    <img src='" + dt.Rows[0]["Img_Path"].ToString() + @"' style='margin:0;padding:0;overflow-x:auto;max-width:100%;border:0;width:90%' class='CToWUd'>
                                </a>
                            </div>
                            <div style='margin:0;padding:0;margin-top:50px;text-align:center'>
                                <img src='" + dt.Rows[0]["profile_pic"].ToString() + @"' style='margin:0;padding:0;overflow-x:auto;max-width:100%;width:96px;min-height:96px;border-radius:50px' class='CToWUd'>
                                <div style='margin:0;padding:0;margin-bottom:37.5px;margin-top:37.5px;color:#6f6f6f;font-size:20px;line-height:30px;padding-left:95px;padding-right:95px;text-align:center'>
                                    <i style='margin:0;padding:0'>Check out these places I found on OxyzenHomes!</i>
                                </div>
                                <hr style='padding:0;border:none;margin-bottom:25px;background-color:#dbdbdb;min-height:1px;margin:0 40%'>
                            </div>
                            <div style='margin:0;padding:0' align='center'>
                                <a rel='nofollow' href='http://www.oxyzenhomes.com/Web/Wishlistlist?wishlistid=" + WishlistID + @"' style='margin:0;display:block;text-decoration:none;margin-top:37.5px;border-radius:2px;text-align:center;vertical-align:middle;white-space:nowrap;background:#ffffff;background-color:#00d1c1;color:#ffffff;border-top-width:1px;border-color:transparent;border:0;font-size:24px;font-weight:bold;min-height:47px;margin-bottom:40px;padding:23px 0 0 0;width:322px' target='_blank' data-saferedirecturl='http://www.oxyzenhomes.com/Web/Wishlistlist?wishlistid=" + WishlistID + @"'>
                                    Join Wish List
                                </a>
                            </div>
                        </div>
                    </div>
                </td>
                <td style='margin:0;padding:0'></td>
            </tr>
            <tr style='margin:0;padding:0'>
                <td style='margin:0;padding:0'></td>
                <td style='padding:0;display:block;margin:0 auto!important;clear:both;overflow-x:auto;max-width:610px!important'>
                    <div style='padding:0;width:600px'>
                        <div style='margin:0;padding:0;padding-top:25px'>
                            <div style='margin:0;padding:0;background-color:#ffffff'>
                                <table width='100%' cellpadding='0' cellspacing='0' style='margin:0;padding:0;border-spacing:0;line-height:150%;padding-bottom:31.25px;padding-top:31.25px'>
                                    <tbody>
                                        <tr style='margin:0;padding:0'>
                                            <td align='center' valign='top' style='margin:0;padding:0'>
                                                <table width='420px' style='margin:0;padding:0;border-spacing:0;line-height:150%'>
                                                    <tbody>
                                                        <tr style='margin:0;padding:0'>
                                                            <td style='margin:0;padding:0'>
                                                                <table cellpadding='5' style='margin:0;padding:0;border-spacing:0;line-height:150%;width:auto'>
                                                                    <tbody>
                                                                        <tr style='margin:0;padding:0'>
                                                                            <td style='margin:0;padding:0;padding-left:5px;padding-right:20px' width='95px'>
                                                                                <img src='" + dt.Rows[0]["Img_Path"].ToString() + @"' border='0' alt='OxyzenHomes' width='95' style='margin:0;padding:0;overflow-x:auto;max-width:100%;margin:0;display:block' class='CToWUd'>
                                                                            </td>
                                                                            <td style='margin:0;padding:0;padding:5px'>
                                                                                <table style='margin:0;padding:0;border-spacing:0;line-height:150%'>
                                                                                    <tbody>
                                                                                        <tr style='margin:0;padding:0'>
                                                                                            <td colspan='4' style='margin:0;padding:0'>
                                                                                                <h2 style='margin:0;padding:0;font-size:24px;padding-bottom:10px;line-height:28px;font-weight:bold'>
                                                                                                    Experience the world like a local.
                                                                                                </h2>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr style='margin:0;padding:0'>
                                                                                            <td style='margin:0;padding:0'>
                                                                                                <img src='http://www.oxyzenhomes.com/icon/globeicon.jpg' style='margin:0;padding:0;overflow-x:auto;max-width:100%' class='CToWUd'>
                                                                                            </td>
                                                                                            <td style='margin:0;padding:0;padding-left:5px;text-align:left'>
                                                                                                <h4 style='margin:0;padding:0;font-weight:bold;font-size:16px;color:#ff5a5f'>190+</h4> <h6 style='margin:0;padding:0;font-size:12px;font-weight:normal;text-transform:uppercase;color:#9ca299;font-weight:normal;text-transform:uppercase'>countries</h6>
                                                                                            </td>
                                                                                            <td style='margin:0;padding:0'>
                                                                                                <img src='http://www.oxyzenhomes.com/icon/dooricon.jpg' style='margin:0;padding:0;overflow-x:auto;max-width:100%' class='CToWUd'>
                                                                                            </td>
                                                                                            <td style='margin:0;padding:0;padding-left:5px;text-align:left'>
                                                                                                <h4 style='margin:0;padding:0;font-weight:bold;font-size:16px;color:#ff5a5f'>1,500,000+</h4> <h6 style='margin:0;padding:0;font-size:12px;font-weight:normal;text-transform:uppercase;color:#9ca299;font-weight:normal;text-transform:uppercase'>places to stay</h6>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </tbody>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                        <div style='margin:0;padding:0;display:block;width:100%;background-color:#ffffff'>
                            <hr style='padding:0;border:none;background-color:#dbdbdb;min-height:1px;margin:0 40%'>
                        </div>
                        <h5 style='margin:0;padding:0;font-size:14px;text-transform:uppercase;color:#9ca299;font-weight:normal;text-align:center;background-color:#ffffff;padding-top:30px;padding-bottom:30px;text-transform:none'>
                            First-time traveler? <a rel='nofollow' href='#m_6584047149517504084_' style='margin:0;padding:0;text-decoration:none;color:#00d1c1'>Get tips on how to book the perfect place.</a>
                        </h5>
                        <hr style='margin:0;padding:0;min-height:1px;background-color:#dbdbdb;border:none;margin-bottom:25px;margin-left:40%;margin-right:40%'>
                        <div style='overflow-x:auto;max-width:600px;margin:0 auto;display:block;padding-bottom:5px;padding-top:0px;color:#9ca299;font-size:14px;text-align:center;padding-right:5px;padding-left:5px;padding:0px;margin-top:25px'>
                            <table cellpadding='10' style='margin:0;padding:0;line-height:150%;border-spacing:0;width:100%;padding:10px;Margin:auto'>
                                <tbody>
                                    <tr style='margin:0;padding:0'>
                                        <td align='center' style='margin:0;padding:0'>
                                            <table cellpadding='5' style='margin:0;padding:0;line-height:150%;border-spacing:0;width:100%;width:auto'>
                                                <tbody>
                                                    <tr style='margin:0;padding:0'>");
            if (dt.Rows[0]["fblink"].ToString() != "")
            {
                sb.Append(@"<td style='margin:0;padding:0;padding:5px'>
                                                            <a rel='nofollow' href='" + dt.Rows[0]["fblink"].ToString() + @"' title='Facebook' style='margin:0;padding:0;color:#ff5a5f;text-decoration:none'>
                                                                <img alt='Facebook' height='42' src='http://www.oxyzenhomes.com/icon/fbicon.png' width='42' style='margin:0;padding:0;overflow-x:auto;max-width:100%;border:0' class='CToWUd'>
                                                            </a>
                                                        </td>");
            }
            if (dt.Rows[0]["twlink"].ToString() != "")
            {
                sb.Append(@"<td style='margin:0;padding:0;padding:5px'>
                                                            <a rel='nofollow' href='" + dt.Rows[0]["twlink"].ToString() + @"' target='_blank' title='Twitter' style='margin:0;padding:0;color:#ff5a5f;text-decoration:none'>
                                                                <img alt='Twitter' height='42' src='http://www.oxyzenhomes.com/icon/twicon.png' width='42' style='margin:0;padding:0;overflow-x:auto;max-width:100%;border:0' class='CToWUd'>
                                                            </a>
                                                        </td>");
            }
            if (dt.Rows[0]["instalink"].ToString() != "")
            {
                sb.Append(@"<td style='margin:0;padding:0;padding:5px'>
                                                            <a rel='nofollow' href='" + dt.Rows[0]["instalink"].ToString() + @"' title='Instagram' style='margin:0;padding:0;color:#ff5a5f;text-decoration:none'>
                                                                <img alt='Instagram' height='42' src='http://www.oxyzenhomes.com/icon/instaicon.png' width='42' style='margin:0;padding:0;overflow-x:auto;max-width:100%;border:0' class='CToWUd'>
                                                            </a>
                                                        </td>");
            }
            if (dt.Rows[0]["yahoolink"].ToString() != "")
            {
                sb.Append(@"<td style='margin:0;padding:0;padding:5px'>
                                                            <a rel='nofollow' href='" + dt.Rows[0]["instalink"].ToString() + @"' title='Instagram' style='margin:0;padding:0;color:#ff5a5f;text-decoration:none'>
                                                                <img alt='Instagram' height='42' src='http://www.oxyzenhomes.com/icon/instaicon.png' width='42' style='margin:0;padding:0;overflow-x:auto;max-width:100%;border:0' class='CToWUd'>
                                                            </a>
                                                        </td>");
            }
            if (dt.Rows[0]["googlelink"].ToString() != "")
            {
                sb.Append(@"<td style='margin:0;padding:0;padding:5px'>
                                                            <a rel='nofollow' href='" + dt.Rows[0]["googlelink"].ToString() + @"' title='Instagram' style='margin:0;padding:0;color:#ff5a5f;text-decoration:none'>
                                                                <img alt='Instagram' height='42' src='http://www.oxyzenhomes.com/icon/instaicon.png' width='42' style='margin:0;padding:0;overflow-x:auto;max-width:100%;border:0' class='CToWUd'>
                                                            </a>
                                                        </td>");
            }
            if (dt.Rows[0]["pinterestlink"].ToString() != "")
            {
                sb.Append(@"<td style='margin:0;padding:0;padding:5px'>
                                                            <a rel='nofollow' href='" + dt.Rows[0]["pinterestlink"].ToString() + @"' title='Pinterest' style='margin:0;padding:0;color:#ff5a5f;text-decoration:none'>
                                                                <img alt='Pinterest' height='42' src='http://www.oxyzenhomes.com/icon/pinteresticon.png' width='42' style='margin:0;padding:0;overflow-x:auto;max-width:100%;border:0' class='CToWUd'>
                                                            </a>
                                                        </td>");
            }
            if (dt.Rows[0]["linkdinlink"].ToString() != "")
            {
                sb.Append(@"<td style='margin:0;padding:0;padding:5px'>
                                                            <a rel='nofollow' href='" + dt.Rows[0]["linkdinlink"].ToString() + @"' title='Instagram' style='margin:0;padding:0;color:#ff5a5f;text-decoration:none'>
                                                                <img alt='Instagram' height='42' src='http://www.oxyzenhomes.com/icon/instaicon.png' width='42' style='margin:0;padding:0;overflow-x:auto;max-width:100%;border:0' class='CToWUd'>
                                                            </a>
                                                        </td>");
            }
            if (dt.Rows[0]["outlooklink"].ToString() != "")
            {
                sb.Append(@"<td style='margin:0;padding:0;padding:5px'>
                                                            <a rel='nofollow' href='" + dt.Rows[0]["outlooklink"].ToString() + @"' title='Instagram' style='margin:0;padding:0;color:#ff5a5f;text-decoration:none'>
                                                                <img alt='Instagram' height='42' src='http://www.oxyzenhomes.com/icon/instaicon.png' width='42' style='margin:0;padding:0;overflow-x:auto;max-width:100%;border:0' class='CToWUd'>
                                                            </a>
                                                        </td>");
            }

            sb.Append(@"</tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>

                            <table style='margin:0;padding:0;line-height:150%;border-spacing:0;width:100%'>
                                <tbody>
                                    <tr style='margin:0;padding:0'>
                                        <td style='margin:0;padding:0'></td>
                                        <td style='padding:0;display:block;margin:0 auto!important;clear:both;overflow-x:auto;max-width:610px!important'>
                                            <div style='overflow-x:auto;max-width:600px;margin:0 auto;display:block;padding-right:5px;padding-bottom:5px;padding-top:0px;padding-left:5px;color:#9ca299;font-size:14px;text-align:center;padding:0px;margin-top:25px'>

                                                Sent with <img alt='&amp;#9829;' height='10' src='http://www.oxyzenhomes.com/icon/hearticon.png' width='12' style='margin:0;padding:0;overflow-x:auto;max-width:100%' class='CToWUd'> from OxyzenHomes<br style='margin:0;padding:0'>
                                                <br style='margin:0;padding:0'>
                                                <br style='margin:0;padding:0'>" + dt.Rows[0]["website_address"].ToString() + @"
                                            </div>
                                        </td>
                                        <td style='margin:0;padding:0'></td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                    <br style='margin:0;padding:0'><br style='margin:0;padding:0'>

                </td>
                <td style='margin:0;padding:0'></td>
            </tr>
        </tbody>
    </table></div>
</body>");
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(mailfrom);
                mail.To.Add(mailto);
                mail.Subject = "Share Wishlist";
                mail.Body = sb.ToString();
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;

                SmtpClient smtp = new SmtpClient();
                smtp.Host = "email-smtp.us-east-1.amazonaws.com"; //Host name
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.Credentials = new System.Net.NetworkCredential
              ("AKIAID4CTM6TAZP5NX7Q", "Akx+muLlF5UnPGms8c39Jx/YZapLKvDntPoMR9DCx9TJ");
                smtp.Send(mail);


            }
            catch (Exception)
            {
                throw;
            }
        }



        public void forgetpassmail(string userid, string encuserid, string name)
        {
            string mailfrom = "support@oxyzenhomes.com";
            string mailto = userid;
            DataTable dt = new DataTable();
            dt = con.GetRecordWithDataTable("ode.dbo.bindsocialmedia '3'");
            StringBuilder sb = new StringBuilder();
            sb.Append(@"<body>
<div style='width:100%;min-height:100%;margin:10px auto;padding:0;background-color:#ffffff;font-family:Arial, Tahoma, Verdana, sans-serif;font-size:13px;text-align:center;' id='yui_3_16_0_ym19_1_1469245455112_9676'>    
        
        <table width='100%' cellspacing='0' cellpadding='0' style='overflow-x:auto;max-width:600px;border-left:solid 1px #69b328;border-right:solid 1px #69b328; border-top: 1px solid #69b328; border-bottom:2px solid #efefef; padding:10px 0px;' id='yui_3_16_0_ym19_1_1469245455112_9675'>
                <tbody id='yui_3_16_0_ym19_1_1469245455112_9674'>
    <tr id='yui_3_16_0_ym19_1_1469245455112_9673'>
                    <td width='10' bgcolor='#fff' style='width:10px;background-color:#fff;'>&nbsp;</td>
                    <td width='565' height='50' align='left' valign='middle' bgcolor='#fff' id='yui_3_16_0_ym19_1_1469245455112_9672'  style='padding: 2px 0px;'>
                      <div align='left'><a rel='nofollow' target='_blank' href='http://www.oxyzenhomes.com/' style='text-decoration:none;outline:none;color:#ffffff;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9671'>
                      <img border='0' height='40' src='http://www.oxyzenhomes.com/assets/img/oxizen-logo.png' alt='easyloandeals.com' style='border:none;' id='yui_3_16_0_ym19_1_1469245455112_9670'>
                      </a> </div></td>
                    <td width='707' height='50' align='right' valign='middle' bgcolor='#fff' >");

            if (dt.Rows.Count > 0)
            {
                sb.Append(@"<div align='right'>");
                if (dt.Rows[0]["twlink"].ToString() != "")
                {
                    sb.Append(@"<a href='" + dt.Rows[0]["twlink"].ToString() + "' target='_blank'><img src='http://www.oxyzenhomes.com/icon/twicon.png' width='35' height='35' style='padding:1px;'></a>");
                }
                if (dt.Rows[0]["linkdinlink"].ToString() != "")
                {
                    sb.Append(@"<a href='" + dt.Rows[0]["linkdinlink"].ToString() + "' target='_blank'><img src='http://easyloandeals.com/homeimages/lin-icon.png' width='35' height='35' style='padding:1px;'></a>");
                }
                if (dt.Rows[0]["fblink"].ToString() != "")
                {
                    sb.Append(@"<a href='" + dt.Rows[0]["fblink"].ToString() + "' target='_blank'><img src='http://www.oxyzenhomes.com/icon/fbicon.png' width='35' height='35' style='padding:1px;'></a>");
                }
                if (dt.Rows[0]["googlelink"].ToString() != "")
                {
                    sb.Append(@"<a href='" + dt.Rows[0]["googlelink"].ToString() + "' target='_blank'><img src='http://easyloandeals.com/homeimages/google-icon.png' width='35' height='35' style='padding:1px;'></a>");
                }
                if (dt.Rows[0]["pinterestlink"].ToString() != "")
                {
                    sb.Append(@"<a href='" + dt.Rows[0]["pinterestlink"].ToString() + "' target='_blank'><img src='http://www.oxyzenhomes.com/icon/pinteresticon.png' width='35' height='35' style='padding:1px;'></a>");
                }
                if (dt.Rows[0]["instalink"].ToString() != "")
                {
                    sb.Append(@"<a href='" + dt.Rows[0]["instalink"].ToString() + "' target='_blank'><img src='http://www.oxyzenhomes.com/icon/instaicon.png' width='35' height='35' style='padding:1px;'></a>");
                }
                if (dt.Rows[0]["outlooklink"].ToString() != "")
                {
                    sb.Append(@"<a href='" + dt.Rows[0]["outlooklink"].ToString() + "' target='_blank'><img src='http://easyloandeals.com/homeimages/google-icon.png' width='35' height='35' style='padding:1px;'></a>");
                }
                sb.Append(@"</div>");
            }

            sb.Append(@"</td>
                    <td width='10' bgcolor='#fff' style='width:10px;background-color:#fff;'>&nbsp;</td>
                </tr>
            </tbody></table>

        <table width='100%' cellspacing='0' cellpadding='0' style='overflow-x:auto;max-width:600px;border-left:solid 1px #69b328;border-right:solid 1px #69b328;' id='yui_3_16_0_ym19_1_1469245455112_9720'>
            <tbody id='yui_3_16_0_ym19_1_1469245455112_9719'><tr id='yui_3_16_0_ym19_1_1469245455112_9718'>
                <td align='left' valign='top' style='color:#2c2c2c;display:block;line-height:20px;font-weight:300;margin:0 auto;clear:both;background-color:#ffffff;padding:20px;' bgcolor='#F9F9F9' id='yui_3_16_0_ym19_1_1469245455112_9717'>
                        <p style='padding:0;margin:0;font-size:16px;font-weight:bold;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9721'> Dear <a rel='nofollow' id='yui_3_16_0_ym19_1_1469245455112_9768'>" + name + @"</a> ,  
                        </p>
                        <p style='padding:0;margin:0;color:#565656;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9728'>Greetings from OxyzenHomes</p>
                        <br>
                        <p style='padding:0;margin:0;color:#565656;line-height:22px;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9727'>
                            You received this email because you filled out a form on OxyzenHomes.com indicating that you had forgotten your password.
                        </p><br>
                        <p style='text-align:center;padding:0;margin:0;' align='center' id='yui_3_16_0_ym19_1_1469245455112_9722'>
                          <a rel='nofollow' style='width:310px;margin:0px auto;background-color:#69B328;text-align:center;border:#a5ce54 solid 1px;padding:10px 10px;text-decoration:none;border-radius:2px;display:block;color:#fff;font-size:13px;' target='_blank' href='http://www.oxyzenhomes.com/Web/SetPassword?yu=" + encuserid + @"'>
                          <span style='color:#ffffff;font-size:13px;background-color:#69B328; padding:0px 10px;'>CLICK HERE TO RESET YOUR PASSWORD</span>
                          </a>
                        </p><br>
                        <p style='padding:0;margin:0;color:#565656;line-height:22px;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9723'>
                            If a new window doesn't open automatically please copy the URL below and paste it in your browser to manually complete the process. 
                        </p><br>
                        <p style='padding:0;margin:0;color:#565656;line-height:22px;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9724'>
                            <a rel='nofollow' target='_blank' href='http://www.oxyzenhomes.com/Web/SetPassword?yu=" + encuserid + @"' id='yui_3_16_0_ym19_1_1469245455112_9725'>http://www.oxyzenhomes.com/Web/SetPassword?yu=" + encuserid + @"</a>
                        </p><br>
                        <p style='padding:0;margin:0;color:#565656;line-height:22px;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9726'>
                            Please ignore this email if it wasn't you who requested help with your password - your current password will remain unchanged.
                        </p>
                </td>
            </tr>
        </tbody></table>

  <div dir='ltr' style='text-align:left;background-color:#ffffff; border-top:none !important; width:558px;padding:20px;border:solid 1px #e6e6e6; border-left: #69b328 1px solid; border-right: #69b328 1px solid;'>Thanks,
    <br>
    The OxyzenHomes Team</div>
  <table width='100%' cellspacing='0' cellpadding='0' style='overflow-x:auto;max-width:600px;border:solid 1px #69b328;border-top:none; '>
                <tbody>
                 <tr>
                    <td valign='top' align='center' style='text-align:center;background-color:#ffffff;display:block;margin:0 auto;clear:both;padding:15px 40px;' bgcolor='#F9F9F9'>
                      <div style='padding:0px;margin:0px 0px 7px; color: #63ac1f;'>    Sent with<span style='color:#ff0000'> &#9829;</span> from OxyzenHomes.com<br clear='none'>
                      </div>
                        <p style='padding:10px 0 0 0;margin:0;border-top:solid 1px #cccccc;font-size:11px;color:#565656;'>
                            24x7 Customer Support&nbsp; | &nbsp;Easy to Use&nbsp; 
                        </p>
                    </td>
                 </tr>
                </tbody>
  </table>
</div>
</body>");
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(mailfrom);
                mail.To.Add(mailto);
                mail.Subject = "Reset Password";
                mail.Body = sb.ToString();
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "email-smtp.us-east-1.amazonaws.com"; //Host name
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.Credentials = new System.Net.NetworkCredential
              ("AKIAID4CTM6TAZP5NX7Q", "Akx+muLlF5UnPGms8c39Jx/YZapLKvDntPoMR9DCx9TJ");
                smtp.Send(mail);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void testmail()
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("support@oxyzenhomes.com");
                 mail.To.Add("ekta@inventive.in");
                mail.Subject = "Testing";
                mail.Body = "Testing";
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "email-smtp.us-east-1.amazonaws.com"; //Host name
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.Credentials = new System.Net.NetworkCredential
              ("AKIAID4CTM6TAZP5NX7Q", "Akx+muLlF5UnPGms8c39Jx/YZapLKvDntPoMR9DCx9TJ");
                smtp.Send(mail);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public void sendnotification(string deviceid, string message)
        {
            try
            {
                string applicationID = "AAAA4KjfvU0:APA91bHoVzwGla6d4_vswR7Y2TdGErC8c35JTCPTUPOH8lngf-IsXeENPeZmvqkMOQA84rPsMvWXRVNvXdJGyKAv0o58a3bnYDLMCDz6ecdxqmmz719l57ndzijvkQ1AzEUfwiqSo83c";

                string senderId = "964905909581";

                string deviceId = deviceid;

                WebRequest tRequest = WebRequest.Create("https://fcm.googleapis.com/fcm/send");
                tRequest.Method = "post";
                tRequest.ContentType = "application/json";
                var data = new
                {
                    to = deviceId,
                    notification = new
                    {
                        body = message,
                        title = "Oxyzen Homes",
                        sound = "Enabled"

                    }
                };
                var serializer = new JavaScriptSerializer();
                var json = serializer.Serialize(data);
                Byte[] byteArray = Encoding.UTF8.GetBytes(json);
                tRequest.Headers.Add(string.Format("Authorization: key={0}", applicationID));
                tRequest.Headers.Add(string.Format("Sender: id={0}", senderId));
                tRequest.ContentLength = byteArray.Length;
                using (Stream dataStream = tRequest.GetRequestStream())
                {
                    dataStream.Write(byteArray, 0, byteArray.Length);
                    using (WebResponse tResponse = tRequest.GetResponse())
                    {
                        using (Stream dataStreamResponse = tResponse.GetResponseStream())
                        {
                            using (StreamReader tReader = new StreamReader(dataStreamResponse))
                            {
                                String sResponseFromServer = tReader.ReadToEnd();
                                string str = sResponseFromServer;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string str = ex.Message;
            }
        }


        //        public void SendActivityMail(string ActivityThreadID)
        //        {
        //            DataTable dtactivity = con.GetRecord("select * from ode.dbo.contact_information where applicant_id in(select ContactID from glivebooks.dbo.crm_leadid where leadid in(select leadid from glivebooks.dbo.crm_lead_thread where leadthreadid in(select leadthreadid from glivebooks.dbo.crm_lead_activity where  ActivityThreadID='" + ActivityThreadID+"'))) ");

        //            DataTable dt = con.GetRecord(" exec show_subtypefooter_socialmedia @website_id=3 ");
        //            string mailfrom = dt.Rows[0]["Website_Support_EmailId"].ToString();
        //            string mailto = dt.Rows[0]["Website_Support_EmailId"].ToString();
        //            string mailassociate = dtactivity.Rows[0]["email"].ToString();
        //            StringBuilder sb = new StringBuilder();
        //            sb.Append(@"<body>
        //    <style>
        //        .rating--box {
        //    display: inline;
        //}
        //        .meta {
        //    display: inline-block;
        //    letter-spacing: 0;
        //    vertical-align: middle;
        //}
        //        .tabs-wrapper input[type=radio] {
        //    margin-left: 4px;
        //    border-style: none;
        //    outline: none;
        //    margin-top: 0px;
        //}
        //        input[type='checkbox'], input[type='radio'] {
        //    -webkit-box-sizing: border-box;
        //    -moz-box-sizing: border-box;
        //    box-sizing: border-box;
        //    padding: 0;
        //    line-height: normal;
        //    margin: 4px 0 0;
        //}
        //        .rating--star {
        //    color: #98c94b;
        //}
        //    </style>
        //<div style='width:100%;min-height:100%;margin:10px auto;padding:0;background-color:#ffffff;font-family:Arial, Tahoma, Verdana, sans-serif;font-size:13px;text-align:center; border-radius:7px' id='yui_3_16_0_ym19_1_1469245455112_9676'>    

        //        <table width='100%' cellspacing='0' cellpadding='0' style='overflow-x:auto;max-width:600px;border-left:solid 1px #08419a;border-right:solid 1px #08419a; border-top: 1px solid #08419a; border-bottom:2px solid #efefef; padding:10px 0px;' id='yui_3_16_0_ym19_1_1469245455112_9675'>
        //                <tbody id='yui_3_16_0_ym19_1_1469245455112_9674'>
        //    <tr id='yui_3_16_0_ym19_1_1469245455112_9673'>
        //                    <td width='10' bgcolor='#E7E7E7' style='width:10px;background-color:#fff;'>&nbsp;</td>
        //                    <td width='565' height='50' align='left' valign='middle' bgcolor='#fff' id='yui_3_16_0_ym19_1_1469245455112_9672'  style='padding: 2px 0px;'>
        //                      <div align='left'><a rel='nofollow' target='_blank' href='http://oxyzenhomes.com/' style='text-decoration:none;outline:none;color:#ffffff;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9671'>
        //    <img border='0' height='40' src=" + dt.Rows[0]["website_logo"].ToString() + @" alt='oxyzenhomes.com' style='border:none;' id='yui_3_16_0_ym19_1_1469245455112_9670'>
        //</a> </div></td>
        //                    <td width='707' height='50' align='right' valign='middle' bgcolor='#fff' >
        //                    <div align='right'>
        //<a href=" + dt.Rows[0]["Twitter"].ToString() + @" target='_blank'><img src='http://easyloandeals.com/homeimages/tw-icon.png' width='35' height='35' style='padding:1px;'></a>
        //<a href=" + dt.Rows[0]["Linkdin"].ToString() + @" target='_blank'><img src='http://easyloandeals.com/homeimages/lin-icon.png' width='35' height='35' style='padding:1px;'></a>
        //<a href=" + dt.Rows[0]["Facebook"].ToString() + @" target='_blank'><img src='http://easyloandeals.com/homeimages/fb-icon.png' width='35' height='35' style='padding:1px;'></a>
        //<a href=" + dt.Rows[0]["Google"].ToString() + @" target='_blank'><img src='http://easyloandeals.com/homeimages/google-icon.png' width='35' height='35' style='padding:1px;'></a>
        //<a href=" + dt.Rows[0]["Pinterest"].ToString() + @" target='_blank'><img src='http://easyloandeals.com/homeimages/pin-icon.png' width='35' height='35' style='padding:1px;'></a>

        //                                        </div></td>
        //                    <td width='10' bgcolor='#fff' style='width:10px;background-color:#fff;'>&nbsp;</td>
        //                </tr>
        //            </tbody></table>

        //        <table width='100%' cellspacing='0' cellpadding='0' style='overflow-x:auto;max-width:600px;border-left:solid 1px #08419a;border-right:solid 1px #08419a;' id='yui_3_16_0_ym19_1_1469245455112_9720'>
        //            <tbody id='yui_3_16_0_ym19_1_1469245455112_9719'><tr id='yui_3_16_0_ym19_1_1469245455112_9718'>
        //                <td align='left' valign='top' style='color:#2c2c2c;display:block;line-height:20px;font-weight:300;margin:0 auto;clear:both;background-color:#ffffff;padding:20px;' bgcolor='#F9F9F9' id='yui_3_16_0_ym19_1_1469245455112_9717'>
        //                       <p style='padding:0;margin:0;color:#565656;font-size:13px;'>
        //                        <table style='padding:0;margin:0;color:#565656;font-size:13px;'>
        //                            <tr>

        //                                <td><a href='http://www.oxyzenhomes.com/ActivityAction/Accept?ActivitythreadID="+ActivityThreadID+ @">Accept</a></td>
        //                            </tr>
        //                        </table>
        //                    </p>
        //<p style='padding:0;margin:0;color:#565656;font-size:13px;'>
        //                        <table style='padding:0;margin:0;color:#565656;font-size:13px;'>
        //                            <tr>
        //                                  <td><a href='http://www.oxyzenhomes.com/ActivityAction/Declined?ActivitythreadID=" + ActivityThreadID + @">Reject</a></td>
        //                            </tr>
        //                        </table>
        //                    </p>
        //            </td>
        //        </tr>
        //    </table>
        //</td>

        //</tr>
        //</table>





        //                </td>
        //            </tr>
        //        </tbody></table>


        //  <div dir='ltr' style='text-align:left;background-color:#ffffff;width:558px;padding:20px;border:solid 1px #e6e6e6; border-left: #08419a 1px solid; border-right: #08419a 1px solid; border-top:none;'>Thanks,
        //    <br>
        //    OxyzenHomes</div>
        //<table width='100%' cellspacing='0' cellpadding='0' style='overflow-x:auto;max-width:600px;border:solid 1px #08419a;border-top:none; '>
        //<tbody>
        //<tr>
        //<td valign='top' align='center' style='text-align:center;background-color:#ffffff;display:block;margin:0 auto;clear:both;padding:15px 40px;' bgcolor='#F9F9F9'>
        //<div style='padding:0px;margin:0px 0px 7px; color: #08419a;'>    Sent with<span style='color:#ff0000'> &#9829;</span> from oxyzenhomes.com<br clear='none'>
        //</div>
        //<p style='padding:10px 0 0 0;margin:0;border-top:solid 1px #cccccc;font-size:11px;color:#565656;'>
        //                            24x7 Customer Support&nbsp; | &nbsp;Easy to Use&nbsp; 
        //</p>
        //</td>
        //</tr>
        //</tbody>
        //</table>
        //</div>
        //</body>");


        //            try
        //            {
        //                MailMessage mail = new MailMessage();
        //                mail.From = new MailAddress(mailfrom);
        //                mail.To.Add(mailto);
        //                if (mailassociate != "")
        //                {
        //                    mail.To.Add(mailassociate);
        //                }
        //                mail.To.Add("easyloandeals@gmail.com");
        //                mail.Subject = "Activity Detail";
        //                mail.Body = sb.ToString();
        //                mail.IsBodyHtml = true;
        //                mail.Priority = MailPriority.High;
        //                SmtpClient smtp = new SmtpClient();
        //                smtp.Host = "172.31.7.167"; //Host name
        //                smtp.Port = 2525;
        //                smtp.Credentials = new System.Net.NetworkCredential
        //              ("contact@easyloandeals.com", "server123!@#");
        //                smtp.Send(mail);
        //            }
        //            catch (Exception)
        //            {
        //                throw;
        //            }
        //        }





        public void crm_sendmailto_Leadthread(string LeadThreadID, string WebsiteID)
        {
            MailMessage mail = new MailMessage();

            string email = "";
            string name = "";
            string Associate_name = "";
            string Associate_mobile = "";
            string Associate_email = "";
            string Project_name = "";
            int ProjectID = 0;
            var bodymsg = "";
            var bodymsg1 = "";
            string mobile = "";
            string Lattitude = "";
            string Longitude = "";
            DataSet dt;
            dt = con.GetRecordWithDataset("exec glivebooks.dbo.crm_leadthreademailid @LeadThreadID = '" + LeadThreadID + "'");
            if (dt.Tables[0].Rows.Count > 0)
            {
                email = dt.Tables[0].Rows[0]["email"].ToString();
                name = dt.Tables[0].Rows[0]["name"].ToString();
                mobile = dt.Tables[0].Rows[0]["mobile_country_code"].ToString() + dt.Tables[0].Rows[0]["mobile_no"].ToString();
            }
            if (dt.Tables[1].Rows.Count > 0)
            {
                Project_name = dt.Tables[1].Rows[0]["name"].ToString();
                ProjectID = int.Parse(dt.Tables[1].Rows[0]["projectID"].ToString());
            }
            DataTable dtproject = con.GetRecordWithDataTable("select * from projects where project_id='" + ProjectID + "'");
            if (dtproject.Rows.Count > 0)
            {
                Lattitude = dtproject.Rows[0]["Lattitude"].ToString();
                Longitude = dtproject.Rows[0]["Longitude"].ToString();

            }
            DataTable dt2;
            dt2 = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_getassociatedetails @LeadThreadID = '" + LeadThreadID + "'");
            if (dt2.Rows.Count > 0)
            {
                Associate_name = dt2.Rows[0]["full_name"].ToString();
                Associate_mobile = dt2.Rows[0]["mobile"].ToString();
                Associate_email = dt2.Rows[0]["email"].ToString();
            }


            DataTable dt1;
            dt1 = con.GetRecordWithDataTable("exec FindDocument @projectid=" + ProjectID + "");
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {

                    mail.Attachments.Add(new Attachment(dt1.Rows[i]["ArticleFilePath"].ToString().Replace("http://admin.oxyzenhomes.com/", "C:\\inetpub\\wwwroot\\admin.oxyzenhomes.com\\www\\")));
                    bodymsg1 += @"<tr><td>" + dt1.Rows[i]["KnowledgeBaseContentDescription"].ToString() + @"</td></tr>";

                }
                //bodymsg = @"<body>
                //          <table width = '600px' border = '0' cellspacing = '0' cellpadding = '0'><tr><td>
                //          <h5 style = 'margin: 5px 10px 0px 10px;font-size: 14px;color: #000;line-height: 18px;font-family: Helvetica, Arial, sans-serif; font-weight: normal;'> Dear " + name + @",</h5>
                //          <h5 style = 'margin: 2px 10px 10px 10px; font-size: 14px;color: #000;line-height: 18px;font-family: Helvetica, Arial, sans-serif; font-weight: normal;'> Please find the shared documents about the project above </h5>
                //          </td>
                //          </tr>
                //          <tr>
                //          <td>
                //          " + bodymsg1 + @"
                //          </td>
                //          </tr>
                //          <tr>
                //          <td>
                //          <p style = 'margin:10px; line-height:20px; font-family:Helvetica, Arial, sans-serif; font-size:14px; color:#333'> Awaiting your feedback.</p>
                //          </td>
                //          </tr>
                //          <tr>
                //          <td>
                //          <p style = 'margin:28px 10px 10px 10px; line-height:20px; font-family:Helvetica, Arial, sans-serif; font-size:14px; color:#333'> Thanks and Warm Regards,<br/> " + Associate_name + @" <br/> " + Associate_mobile + @" </p>
                //          </td>
                //          </tr>
                //          </table>
                //          <br/><br/></body>";

                DataTable dtfrom = con.GetRecordWithDataTable(" exec show_subtypefooter_socialmedia @website_id=" + WebsiteID + " ");
                string mailfrom = dtfrom.Rows[0]["Website_Support_EmailId"].ToString();
                StringBuilder sb = new StringBuilder();

                sb.Append(@"<body>
    <style>
        .rating--box {
    display: inline;
}
        .meta {
    display: inline-block;
    letter-spacing: 0;
    vertical-align: middle;
}
        .tabs-wrapper input[type=radio] {
    margin-left: 4px;
    border-style: none;
    outline: none;
    margin-top: 0px;
}
        input[type='checkbox'], input[type='radio'] {
    -webkit-box-sizing: border-box;
    -moz-box-sizing: border-box;
    box-sizing: border-box;
    padding: 0;
    line-height: normal;
    margin: 4px 0 0;
}
        .rating--star {
    color: #98c94b;
}
    </style>
<div style='width:100%;min-height:100%;margin:10px auto;padding:0;background-color:#ffffff;font-family:Arial, Tahoma, Verdana, sans-serif;font-size:13px;text-align:center; border-radius:7px' id='yui_3_16_0_ym19_1_1469245455112_9676'>            
   
<table width='100%' cellspacing='0' cellpadding='0' style='overflow-x:auto;max-width:600px;border-left:solid 1px #08419a;border-right:solid 1px #08419a; border-top: 1px solid #08419a; border-bottom:2px solid #efefef; padding:10px 0px;' id='yui_3_16_0_ym19_1_1469245455112_9675'>
                <tbody id='yui_3_16_0_ym19_1_1469245455112_9674'>
    <tr id='yui_3_16_0_ym19_1_1469245455112_9673'>
                    <td width='10' bgcolor='#E7E7E7' style='width:10px;background-color:#fff;'>&nbsp;</td>
                    <td width='565' height='50' align='left' valign='middle' bgcolor='#fff' id='yui_3_16_0_ym19_1_1469245455112_9672'  style='padding: 2px 0px;'>
                      <div align='left'><a rel='nofollow' target='_blank' href='http://oxyzenhomes.com/' style='text-decoration:none;outline:none;color:#ffffff;font-size:13px;' id='yui_3_16_0_ym19_1_1469245455112_9671'>
    <img border='0' height='40' src=" + dtfrom.Rows[0]["website_logo"].ToString() + @" alt='oxyzenhomes.com' style='border:none;' id='yui_3_16_0_ym19_1_1469245455112_9670'>
</a> </div></td>
                    <td width='707' height='50' align='right' valign='middle' bgcolor='#fff' >
                    <div align='right'>
<a href=" + dtfrom.Rows[0]["Twitter"].ToString() + @" target='_blank'><img src='http://easyloandeals.com/homeimages/tw-icon.png' width='35' height='35' style='padding:1px;'></a>
<a href=" + dtfrom.Rows[0]["Linkdin"].ToString() + @" target='_blank'><img src='http://easyloandeals.com/homeimages/lin-icon.png' width='35' height='35' style='padding:1px;'></a>
<a href=" + dtfrom.Rows[0]["Facebook"].ToString() + @" target='_blank'><img src='http://easyloandeals.com/homeimages/fb-icon.png' width='35' height='35' style='padding:1px;'></a>
<a href=" + dtfrom.Rows[0]["Google"].ToString() + @" target='_blank'><img src='http://easyloandeals.com/homeimages/google-icon.png' width='35' height='35' style='padding:1px;'></a>
<a href=" + dtfrom.Rows[0]["Pinterest"].ToString() + @" target='_blank'><img src='http://easyloandeals.com/homeimages/pin-icon.png' width='35' height='35' style='padding:1px;'></a>                    
                                        </div></td>
                    <td width='10' bgcolor='#fff' style='width:10px;background-color:#fff;'>&nbsp;</td>
                </tr>
            </tbody></table>
        <table width='100%' cellspacing='0' cellpadding='0' style='overflow-x:auto;max-width:600px;border-left:solid 1px #08419a;border-right:solid 1px #08419a;' id='yui_3_16_0_ym19_1_1469245455112_9720'>
            <tbody id='yui_3_16_0_ym19_1_1469245455112_9719'><tr id='yui_3_16_0_ym19_1_1469245455112_9718'>
                <td align='left' valign='top' style='color:#2c2c2c;display:block;line-height:20px;font-weight:300;margin:0 auto;clear:both;background-color:#ffffff;padding:20px;' bgcolor='#F9F9F9' id='yui_3_16_0_ym19_1_1469245455112_9717'>
  <p style='padding:0;margin:0;font-size:16px;font-size:13px;line-height: 3;'>Thanks for your Response
                        </p>                    
<p style='padding:0;margin:0;font-size:16px;font-weight:bold;font-size:13px;line-height: 2;'>" + name + @"
                        </p>
                        <p style='padding:0;margin:0;color:#565656;font-size:13px;'>
                            <table style ='padding:0;margin:0;color:#565656;font-size:13px;'><tr>
                                    <td><img src='http://oxyzenhomes.com/images/message.png' /></td>
                                    <td>" + email + @" </td>
                                </tr>
                            </table>
                        </p>                        
                    <p style='padding:0;margin:0;color:#565656;font-size:13px;'>
                        <table style='padding:0;margin:0;color:#565656;font-size:13px;'>
                            <tr><td><img src='http://oxyzenhomes.com/images/phone.png' /></td>
                                <td> " + mobile + @"</td>
                            </tr>
                        </table>
                    </p> 
<p style='padding:0;margin:0;font-size:16px;font-size:13px;line-height: 2;'>Dear Sir/Madam,
                        </p>  
 <p style='padding:0;margin:0;font-size:16px;font-weight:bold;font-size:13px;'>
                        <table style='padding:0;margin:0;color:#565656;font-size:13px;'>
                            <tr><td></td>
                                <td>  Please find the following documents about the project above</td>
                            </tr>
                        </table>
                    </p>
                    <p style='padding:0;margin:0;color:#565656;font-size:13px;'>
                        <table style='padding:0;margin:0;color:#565656;font-size:13px;'>
                            
                               " + bodymsg1 + @"
                          
                        </table>
                    </p>
                    <p style='padding:0;margin:0;font-size:16px;font-weight:bold;font-size:13px;'>
                        <table style='padding:0;margin:0;color:#565656;font-size:13px;'>
                            <tr><td></td>
                                <td>  <a href='https://maps.google.com?saddr=Current+Location&daddr=" + Lattitude + "," + Longitude + @"' target='_blank'>Click here for Project Location</a></td>
                            </tr>
                        </table>
                    </p>
 <p style='padding:0;margin:0;font-size:16px;font-weight:bold;font-size:13px;'>
                        <table style='padding:0;margin:0;color:#565656;font-size:13px;'>
                            <tr><td></td>
                                <td>Awaiting your feedback.</td>
                            </tr>
                        </table>
                    </p>
</td>
</tr></tbody></table>
  <div dir='ltr' style='text-align:left;background-color:#ffffff;width:558px;padding:20px;border:solid 1px #e6e6e6; border-left: #08419a 1px solid; border-right: #08419a 1px solid; border-top:none;'>Thanks and Warm Regards
    <br>
    " + Associate_name + @" <br/> " + Associate_mobile + @"</div>
<table width='100%' cellspacing='0' cellpadding='0' style='overflow-x:auto;max-width:600px;border:solid 1px #08419a;border-top:none; '>
<tbody><tr>
<td valign='top' align='center' style='text-align:center;background-color:#ffffff;display:block;margin:0 auto;clear:both;padding:15px 40px;' bgcolor='#F9F9F9'>
<div style='padding:0px;margin:0px 0px 7px; color: #08419a;'>    Sent with<span style='color:#ff0000'> &#9829;</span> from oxyzenhomes.com<br clear='none'>
</div>
<p style='padding:10px 0 0 0;margin:0;border-top:solid 1px #cccccc;font-size:11px;color:#565656;'>
                            24x7 Customer Support&nbsp; | &nbsp;Easy to Use&nbsp;</p>
</td></tr></tbody></table></div></body>");


                try
                {
                    mail.From = new MailAddress(mailfrom);
                    mail.To.Add(email);
                    mail.CC.Add(Associate_email);
                    //  mail.To.Add("easyloandeals@gmail.com");
                    mail.Subject = "Information on Project " + Project_name;
                    mail.Body = sb.ToString();
                    mail.IsBodyHtml = true;
                    SmtpClient smtp = new SmtpClient();
                    smtp.Host = "email-smtp.us-east-1.amazonaws.com"; //Host name
                    smtp.Port = 587;
                    smtp.EnableSsl = true;
                    smtp.Credentials = new System.Net.NetworkCredential
                  ("AKIAID4CTM6TAZP5NX7Q", "Akx+muLlF5UnPGms8c39Jx/YZapLKvDntPoMR9DCx9TJ");
                    smtp.Send(mail);
                }
                catch (Exception ex)
                {

                }
            }


        }
        public void SendHtmlFormattedEmail(string recepientEmail, string subject, string body)
        {

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("support@oxyzenhomes.com");
            mail.To.Add(recepientEmail);
            mail.Subject = subject;
            mail.Body = body.ToString();
            mail.IsBodyHtml = true;
            mail.Priority = MailPriority.High;
            SmtpClient smtp = new SmtpClient();
            smtp.Host = "email-smtp.us-east-1.amazonaws.com";
            //smtp.Host = "43.242.212.17"; //Host name
            smtp.Port = 587;
            smtp.EnableSsl = true;
            smtp.Credentials = new System.Net.NetworkCredential
            //("contact@easyloandeals", "contact");
            ("AKIAID4CTM6TAZP5NX7Q", "Akx+muLlF5UnPGms8c39Jx/YZapLKvDntPoMR9DCx9TJ");
            smtp.Send(mail);

            //using (MailMessage mailMessage = new MailMessage())
            //{


            //    //mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["UserName"]);
            //    //mailMessage.Subject = subject;
            //    //mailMessage.Body = body;
            //    //mailMessage.IsBodyHtml = true;
            //    //mailMessage.To.Add(new MailAddress(recepientEmail));
            //    //SmtpClient smtp = new SmtpClient();
            //    //smtp.Host = ConfigurationManager.AppSettings["Host"];
            //    //smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSsl"]);
            //    //System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
            //    //NetworkCred.UserName = ConfigurationManager.AppSettings["UserName"];
            //    //NetworkCred.Password = ConfigurationManager.AppSettings["Password"];
            //    //smtp.UseDefaultCredentials = true;
            //    //smtp.Credentials = NetworkCred;
            //    //smtp.Port = int.Parse(ConfigurationManager.AppSettings["Port"]);
            //    //smtp.Send(mailMessage);
            //}
        }


    }
}
