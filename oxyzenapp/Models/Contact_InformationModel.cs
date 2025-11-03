using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OxyzenHomes.Models
{
    public class Contact_InformationModel
    {
        public int contact_id { get; set; }
        public Nullable<int> contact_typeid { get; set; }
        public string salutation { get; set; }
        public string fname { get; set; }
        public string mname { get; set; }
        public string lname { get; set; }
        public string full_name { get; set; }
        public string gender { get; set; }
        public string profile_pic { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public Nullable<int> country_id { get; set; }
        public Nullable<int> state_id { get; set; }
        public Nullable<int> district_id { get; set; }
        public Nullable<int> pincode { get; set; }
        public string email { get; set; }
        public string mobile_country_code { get; set; }
        public string mobile { get; set; }
        public string country_code { get; set; }
        public string city_code { get; set; }
        public string Alt_ph_no { get; set; }
        public string ph_no { get; set; }
        public Nullable<System.DateTime> dob { get; set; }
        public Nullable<System.DateTime> doa { get; set; }
        public Nullable<int> Citizenship_typeid { get; set; }
        public Nullable<int> Income_typeid { get; set; }
        public string Self_Employed_Professional { get; set; }
        public string Self_Employed_Non_Professional { get; set; }
        public string Others { get; set; }
        public Nullable<System.DateTime> Staying_since { get; set; }
        public string Pan_card_no { get; set; }
        public string pan_card_image { get; set; }
        public string Aadhar_card_no { get; set; }
        public string aadhar_card_image { get; set; }
        public string passport_no { get; set; }
        public string passport_image { get; set; }
        public Nullable<System.DateTime> passport_issue_date { get; set; }
        public string facebook_id { get; set; }
        public string twitter_id { get; set; }
        public string is_active { get; set; }
        public Nullable<System.DateTime> created_date { get; set; }
        public string applicant_id { get; set; }
        public Nullable<System.DateTime> anniversary_date { get; set; }
        public Nullable<int> maritial_status { get; set; }
        public string marriage_document { get; set; }
        public string gazette_document { get; set; }
        public string driving_licence_no { get; set; }
        public string driving_licence_image { get; set; }
        public string voter_no { get; set; }
        public string voter_image { get; set; }
        public string PreferCurrency { get; set; }
        public string PreferLanguage { get; set; }
        public string PersonalSymbol { get; set; }
        public string PersonalVideo { get; set; }
        public string Describeyourself { get; set; }
        public Nullable<int> Citizenship_Status_Number { get; set; }
        public Nullable<int> Income_Source_Number { get; set; }
        public string time_zone { get; set; }
    }
}