using OxyzenHomes.Framework;
using OxyzenHomes.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Net.Mail;
using System.Net;

namespace OxyzenHomes.App_Start
{
    public class Main
    {
        public const string OxyzenCity = "Oxyzen.City";
        public const string OxyzenRegion = "Oxyzen.Region";
        public const string Oxyzenlocality = "Oxyzen.Locality";
        public const string Oxyzenlocalityname = "Oxyzen.Localityname";
        public const string CustomerID = "Oxyzen.Email";
        public const string CustomerAppId = "Oxyzen.CustomerAppId";
        public const string Isgoogle = "Oxyzen.isgoogle";
        private cookies _cookies = new cookies();
        private ConnnectionMaster con = new ConnnectionMaster();
        private ModuleFramework _ModuleFramework = new ModuleFramework();
        private SearchFilter _searchfilter = new SearchFilter();

        public Property GetLayout()
        {
            var CustomerAPLID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(CustomerAppId));
            var city_cookie = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenCity)) != null ? int.Parse(cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenCity)).ToString()) : 328;
            var checkcity_cookie = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenCity)) != null ? int.Parse(cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenCity)).ToString()) : 0;
            var region_cookie = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenRegion)) != null ? int.Parse(cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenRegion)).ToString()) : 0;
            var locality_cookie = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenlocality)) != null ? int.Parse(cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenlocality)).ToString()) : 0;
            var locality_cookiename = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenlocalityname)) != null ? cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenlocalityname)).ToString() : "0";
            bool isgoogle = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Isgoogle)) != null ? bool.Parse(cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Isgoogle)).ToString()) : false;

            Property entity = new Property();
            //entity.CityID = Convert.ToInt32(city_cookie.ToString());
            //entity.RegionID = Convert.ToInt32(region_cookie.ToString());
            //entity.LocalityID = Convert.ToInt32(locality_cookie.ToString());
            //entity.Locality_name = locality_cookiename.ToString();
            //entity.checkcity_cookie = Convert.ToInt32(checkcity_cookie.ToString());
            entity.CustomeriD = _cookies.GetCookies("Oxyzen.Email");
            //-----------------filter Model--------------------------
            //entity.filtermodel = getFilterModel(null, null);

            entity.filtermodel.bathroom = 1;
            entity.filtermodel.bedroom = 1;
            entity.URL = "Web/ListingPage?CityID=" + city_cookie + "&RegionID=" + region_cookie + "&LocalityID=" + locality_cookie + "";
            //entity.siteoffer = getsiteoffer();
            entity.isgoogle = isgoogle;
            entity.Username = "";
            DataTable dtlogin = con.GetRecordWithDataTable("exec PROPFOLIO.dbo.loginprofile '" + CustomerAPLID + "','','',@WebsiteID=3");

            if (dtlogin.Rows.Count > 0)
            {
                entity.CityID = int.Parse(dtlogin.Rows[0]["CityID"].ToString());
                entity.LocalityID = int.Parse(dtlogin.Rows[0]["LocalityID"].ToString());
                entity.LocalityName = dtlogin.Rows[0]["LocalityName"].ToString();
                entity.LocationMode = dtlogin.Rows[0]["LocationMode"].ToString();
                entity.City_name = dtlogin.Rows[0]["CityName"].ToString();
                entity.Address = dtlogin.Rows[0]["Address"].ToString();
                entity.Latitude = dtlogin.Rows[0]["Latitude"].ToString();
                entity.Longitude = dtlogin.Rows[0]["Longitude"].ToString();
                entity.Distance = int.Parse(dtlogin.Rows[0]["Distance"].ToString());
                entity.Username = dtlogin.Rows[0]["name"].ToString();

            }
            if (entity.LocationMode != "CurrentLocationMode")
            {
                entity.CityID = int.Parse(dtlogin.Rows[0]["ModeCityID"].ToString());
                entity.LocalityID = int.Parse(dtlogin.Rows[0]["ModeLocalityID"].ToString());
                entity.LocalityName = dtlogin.Rows[0]["ModeLocalityName"].ToString();
                entity.City_name = dtlogin.Rows[0]["ModeCityName"].ToString();

                //_cookies.SetCookies(entity.cityid.ToString(), OxyzenCity);
                //_cookies.SetCookies(entity.LocalityID.ToString(), Oxyzenlocality);
            }
            _cookies.SetCookies(entity.CityID.ToString(), OxyzenCity);
            _cookies.SetCookies(entity.LocalityID.ToString(), Oxyzenlocality);
            //else
            //{
            //    //_cookies.SetCookies(entity.Modecityid.ToString(), OxyzenCity);
            //    entity.CityID = entity.Modecityid;
            //    entity.City_name = entity.ModeCityName.ToString();
            //   // _cookies.SetCookies(entity.ModeLocalityID.ToString(), Oxyzenlocality);
            //}
            //entity._CommanProjecttypeandsubtype = getComman_ProjectType_Subtype();

            return entity;

        }
        //public Siteoffer getsiteoffer()
        //{
        //    Siteoffer siteoffer = new Siteoffer();
        //    DataTable dtsiteoffer = con.GetRecordWithDataTable("exec show_Site_Offer_website");
        //    if (dtsiteoffer.Rows.Count > 0)
        //    {
        //        siteoffer.Offer_Image_path = dtsiteoffer.Rows[0]["Offer_Image_path"].ToString();
        //    }

        //    return siteoffer;
        //}

        public FilterModel getFilterModel(string[] type, string[] bhksplit)
        {
            var city_cookie = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenCity)) != null ? int.Parse(cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenCity)).ToString()) : 328;
            var region_cookie = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenRegion)) != null ? int.Parse(cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenRegion)).ToString()) : 0;
            var FilterModel = new FilterModel();
            DataTable dt;
            DataTable dts;
            DataTable dtbhk;
            DataTable dtminprice;
            DataTable dtmaxprice;
            DataTable dtminarea;
            DataTable dtmaxarea;
            DataTable dtSubscriptions;
            DataTable dtProject_Status;
            dt = con.GetRecordWithDataTable(" exec show_projecttype_websites");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var project_type = new ProjectType()
                {
                    Project_Typeid = int.Parse(dt.Rows[i]["Project_Typeid"].ToString()),
                    Name = dt.Rows[i]["Name"].ToString()
                };

                dts = con.GetRecordWithDataTable(" exec show_projectsubtype_websites @Project_Typeid='" + dt.Rows[i]["Project_Typeid"].ToString() + "'");
                for (int j = 0; j < dts.Rows.Count; j++)
                {
                    var project_subtype = new Projectsubtype();
                    project_subtype.ischecked = false;
                    if (type != null)
                    {
                        if (type.Where(a => dts.Rows[j]["Project_subtypeid"].ToString().Equals(a)).FirstOrDefault() != null)
                        {
                            project_subtype.ischecked = true;
                        }
                    }

                    project_subtype.Project_subtypeid = int.Parse(dts.Rows[j]["Project_subtypeid"].ToString());
                    project_subtype.Sub_Type_Name = dts.Rows[j]["Sub_Type_Name"].ToString();

                    project_type.Myprojectsubtype.Add(project_subtype);
                };

                FilterModel.ProjectType.Add(project_type);
            }
            dtbhk = con.GetRecordWithDataTable(" exec show_configuration_website");
            for (int k = 0; k < dtbhk.Rows.Count; k++)
            {
                var Bhk_type = new Bhktype();
                Bhk_type.ischecked = false;
                if (bhksplit != null)
                {
                    if (bhksplit.Where(a => dtbhk.Rows[k]["HousingUnit_ConfigID"].ToString().Equals(a)).FirstOrDefault() != null)
                    {
                        Bhk_type.ischecked = true;
                    }
                }

                Bhk_type.HousingUnit_Config = dtbhk.Rows[k]["HousingUnit_ConfigID"].ToString();
                Bhk_type.Basic_Config_Name = dtbhk.Rows[k]["Basic_Config_Name"].ToString();

                FilterModel.Bhktype.Add(Bhk_type);
            };

            dtminprice = con.GetRecordWithDataTable(" exec show_minpricerange_website");
            for (int l = 0; l < dtminprice.Rows.Count; l++)
            {
                FilterModel.MinPriceList.Add(new SelectListItem() { Text = dtminprice.Rows[l]["Name"].ToString(), Value = dtminprice.Rows[l]["value"].ToString() });

                var min_price_vertical = new MinPrice()
                {
                    value = decimal.Parse(dtminprice.Rows[l]["value"].ToString()),
                    Name = dtminprice.Rows[l]["Name"].ToString()
                };
                FilterModel.MinPrice.Add(min_price_vertical);
            };

            dtmaxprice = con.GetRecordWithDataTable(" exec show_maxpricerange_website @value='0'");
            for (int m = 0; m < dtmaxprice.Rows.Count; m++)
            {
                FilterModel.MaxPriceList.Add(new SelectListItem() { Text = dtmaxprice.Rows[m]["Name"].ToString(), Value = dtmaxprice.Rows[m]["value"].ToString() });

                var max_price = new MaxPriceminbasis()
                {
                    value = decimal.Parse(dtmaxprice.Rows[m]["value"].ToString()),
                    Name = dtmaxprice.Rows[m]["Name"].ToString()
                };
                FilterModel.MaxPrice.Add(max_price);
            };

            dtminarea = con.GetRecordWithDataTable(" exec show_minarearange_website");
            for (int n = 0; n < dtminarea.Rows.Count; n++)
            {
                FilterModel.MinAreaList.Add(new SelectListItem() { Text = dtminarea.Rows[n]["Name"].ToString(), Value = dtminarea.Rows[n]["area"].ToString() });

                var Min_area = new Minarea()
                {
                    area = decimal.Parse(dtminarea.Rows[n]["area"].ToString()),
                    Name = dtminarea.Rows[n]["Name"].ToString()
                };
                FilterModel.Minarea.Add(Min_area);
            };
            dtmaxarea = con.GetRecordWithDataTable(" exec show_maxarearange_website @value='0'");
            for (int o = 0; o < dtmaxarea.Rows.Count; o++)
            {
                FilterModel.MaxAreaList.Add(new SelectListItem() { Text = dtmaxarea.Rows[o]["Name"].ToString(), Value = dtmaxarea.Rows[o]["area"].ToString() });

                var max_area = new MaxareaMinbase()
                {
                    area = decimal.Parse(dtmaxarea.Rows[o]["area"].ToString()),
                    Name = dtmaxarea.Rows[o]["Name"].ToString()
                };
                FilterModel.maxarea.Add(max_area);
            };
            dtSubscriptions = con.GetRecordWithDataTable(" exec show_Subscriptions_website");
            for (int p = 0; p < dtSubscriptions.Rows.Count; p++)
            {
                var web_Subscriptions = new Subscriptions()
                {
                    Lead_ThreadID = int.Parse(dtSubscriptions.Rows[p]["Lead_ThreadID"].ToString()),
                    subscription_type = dtSubscriptions.Rows[p]["subscription_type"].ToString()
                };
                FilterModel.Subscriptions.Add(web_Subscriptions);
            };

            dtProject_Status = con.GetRecordWithDataTable(" exec show_Project_Status_websites");
            for (int q = 0; q < dtProject_Status.Rows.Count; q++)
            {
                var project_status = new ProjectStatus()
                {
                    Project_Statusid = int.Parse(dtProject_Status.Rows[q]["Project_Statusid"].ToString()),
                    Status_Description = dtProject_Status.Rows[q]["Status_Description"].ToString()
                };
                FilterModel.ProjectStatus.Add(project_status);
            };
            DataTable dtlocalty;
            List<Localitylist> list = new List<Localitylist>();
            dtlocalty = con.GetRecordWithDataTable(" exec showlocality_oxyzenwebsitefilter '" + city_cookie + "','" + region_cookie + "'");
            for (int q = 0; q < dtlocalty.Rows.Count; q++)
            {
                FilterModel.Localityselect.Add(new SelectListItem() { Text = dtlocalty.Rows[q]["locality_name"].ToString(), Value = dtlocalty.Rows[q]["locality_id"].ToString() });

                var Localitylist = new Localitylist()
                {
                    locality_id = int.Parse(dtlocalty.Rows[q]["locality_id"].ToString()),
                    locality_name = dtlocalty.Rows[q]["locality_name"].ToString()
                };
                FilterModel.locality_list.Add(Localitylist);
            };

            return FilterModel;
        }
        //public CommanProjecttypeandsubtype getComman_ProjectType_Subtype()
        //{

        //    CommanProjecttypeandsubtype commanprojecttypesubtype = new CommanProjecttypeandsubtype();

        //    DataSet ds = con.GetRecordWithDataset("exec ShowProjecttypeandSubtypeForMvc");

        //    List<ProjectTypesNew> typelist = new List<ProjectTypesNew>();
        //    List<ProjectSubTypesNew> subtypelist = new List<ProjectSubTypesNew>();

        //    if (ds.Tables.Count > 0)
        //    {
        //        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
        //        {
        //            typelist.Add(new ProjectTypesNew() { Project_Typeid = int.Parse(ds.Tables[0].Rows[i]["Project_Typeid"].ToString()), Name = ds.Tables[0].Rows[i]["Name"].ToString() });
        //        }
        //        for (int j = 0; j < ds.Tables[1].Rows.Count; j++)
        //        {
        //            subtypelist.Add(new ProjectSubTypesNew() { Project_TypeId = int.Parse(ds.Tables[1].Rows[j]["Project_Typeid"].ToString()), Project_subtypeid = int.Parse(ds.Tables[1].Rows[j]["Project_subtypeid"].ToString()), Sub_Type_Name = ds.Tables[1].Rows[j]["Sub_Type_Name"].ToString(), Sub_Type_Image = ds.Tables[1].Rows[j]["Sub_Type_Image"].ToString() });
        //        }
        //        commanprojecttypesubtype.ProjectTypesNew = typelist;
        //        commanprojecttypesubtype.ProjectSubTypesNew = subtypelist;
        //    }
        //    return commanprojecttypesubtype;
        //}
    }
}