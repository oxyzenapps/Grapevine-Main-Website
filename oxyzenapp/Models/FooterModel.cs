using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OxyzenHomes.Models
{
    public class FooterModel
    {
        public FooterModel()
        {
            footsubtype = new List<FooterSubtype>();
        }
        public List<FooterSubtype> footsubtype { get; set; }


        public string Facebook { get; set; }
        public string Twitter { get; set; }
        public string Instagram { get; set; }
        public string Yahoo { get; set; }
        public string Google { get; set; }
        public string Pinterest { get; set; }
        public string Linkdin { get; set; }
        public string Website_Support_Number { get; set; }
        public string Website_Support_EmailId { get; set; }
        public string Copyright_Message { get; set; }
        public string gooleMapsApi { get; set; }
    }
    public class Footerlocality
    {
        public int Locality_Id { get; set; }
        public string locality_name { get; set; }
    }
    public class FooterSubtype
    {
        public FooterSubtype()
        {
            footloc = new List<Footerlocality>();
        }
        public List<Footerlocality> footloc { get; set; }
        public int Project_subtypeid { get; set; }
        public string Sub_Type_Name { get; set; }
    }
}