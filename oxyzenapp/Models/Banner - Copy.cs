using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OxyzenHomes.Models
{
    public class Banner
    {
        public int Back_imgid { get; set; }
        public string Default_Image { get; set; }
    }
    public class searchmodel
    {
        public int Search_ID { get; set; }
        public string Name { get; set; }
        public string type { get; set; }
        public string typename { get; set; }
    }

    public class TrendingLocalities
    {
        public int Locality_id { get; set; }
        public string locality_name { get; set; }
        public int total_projects { get; set; }

    }
}