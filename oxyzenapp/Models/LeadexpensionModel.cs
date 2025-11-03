using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace oxyzenapp.Models
{
    public class LeadexpensionModel
    {
        public LeadexpensionModel()
        {
            PropertyModel = new ProjectModel();
            CustomerModel = new ContactModel();
        }
        public ProjectModel PropertyModel { get; set; }
        public ContactModel CustomerModel { get; set; }
    }
}