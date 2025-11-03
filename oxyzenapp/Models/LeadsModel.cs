using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace oxyzenapp.Models
{
    public class LeadsModel
    {

        public int projectid { get; set; }
        public string Name { get; set; }
        public int total { get; set; }
        public int Hot { get; set; }
        public int ACTIVE { get; set; }
        public int INACTIVE { get; set; }
        public int WON { get; set; }
        public int Interested { get; set; }
        public string Hoticon { get; set; }
        public string Interestedicon { get; set; }
        public string ACTIVEicon { get; set; }
        public string IN_ACTIVEicon {get;set;}
        public string WONicon { get; set; }
        public string Project_Logo { get; set; }

    }
    public class Contact
    {
        public int LeadTagValue { get; set; }
        public string LeadId { get; set; }
        public string applicant_id { get; set; }
        public string name { get; set; }
        public string mobile { get; set; }
        public string image { get; set; }
        public string Associate_ID { get; set; }
        public string Associate_name { get; set; }
        public int typeid { get; set; }
        public int websiteid { get; set; }
        public string LeadTagTypeID { get; set; }
        public string Isshow { get; set; }
        public string LeadCreationDate { get; set; }
        public string stage { get; set; }
        public string stagedesc { get; set; }
        public int tagcount { get; set; }
        public string email { get; set; }
        public string LeadMessage { get; set; }
        public string MediaTypeDescription { get; set; }
        public string tokenid { get; set; }
        public string medialogo { get; set; }
        public string upload { get; set; }
        public string TargetConversionDate { get; set; }
        public string FacebookUserID { get; set; }
    }
    public class LeadsRecord
    {
        public LeadsRecord()
        {
            Lead = new List<LeadsModel>();
            ContactList = new List<Contact>();
        }
        public string applicant_id { get; set; }
        public List<LeadsModel> Lead { get; set; }
        public int totalleads { get; set; }
        public List<Contact> ContactList { get; set; }
    }
}