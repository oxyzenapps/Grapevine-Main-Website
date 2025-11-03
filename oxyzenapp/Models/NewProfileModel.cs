using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OxyzenHomes.Models
{
    public class NewProfileModel
    {      
        public NewProfileModel()
        {            
            _Applicant_Document_List = new List<Applicant_Document_List>();          
        }             
        public List<Applicant_Document_List> _Applicant_Document_List { get; set; }       
    }
 
    public class Applicant_Document_List
    {     
  
        public string fullname { get; set; }
        public string Profile_image { get; set; }
    }

    public class NewPaymentModel
    {
        public NewPaymentModel()
        {
            _PaymentUpload = new List<PaymentUpload>();
        }
        public List<PaymentUpload> _PaymentUpload { get; set; }
    }

    public class PaymentUpload
    {

        public string PaymentID { get; set; }
        public string PaymentURL { get; set; }
    }

}