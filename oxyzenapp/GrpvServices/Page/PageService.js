 app.service('PageService', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {
     this.GetPageType = function (obj = {}) {
         $rootScope.PageTypeList = {}
         $rootScope.PageTypeList.Loading = true
         let req = reqaction.httpsreq({ ...obj, url: '/workplace/bindCRM_FeedChannelPageType', stringify: false })
         req.then((res) => {
             $rootScope.PageTypeList.Data = res;
             $rootScope.PageTypeList.Loading = false
         }, (err) => { warningtoast("Unexpected Error 34646126" + err) });

     },
      this.GetPageCategory = (obj = {}) => {
         $rootScope.PageCategoryList = {}
         $rootScope.PageCategoryList.Loading = true
         //{FeedChannelPageTypeID:}
         let req = reqaction.httpsreq({ ...obj, url: '/workplace/crm_get_Feed_PageCategory', stringify: false })
         req.then((res) => {
             $rootScope.PageCategoryList.Data = res;
             $rootScope.PageCategoryList.Loading = false
         }, (err) => { warningtoast("Unexpected Error 3546312620" + err) });

         },
         this.GetAgency = function (obj = {}) {
             $rootScope.AgencyList = {}
            $rootScope.AgencyList.Loading = true
            obj.PageTypeID = 3
            obj.PageCategoryID = 99
            obj.PageID = 1
            obj.PageSize = 20
            obj.FeedChannelID = 0
            obj.EmployeeOnly = 1
         //obj.SearchString
             let req = reqaction.httpsreq({ ...obj, url: '/workplace/crm_get_feed_search_pages', stringify: false })
             req.then((res) => {
                 $rootScope.AgencyList.Data = res._ListingAgencyDev;
                 $rootScope.AgencyList.Loading = false
             }, (err) => { warningtoast("Unexpected Error 655280" + err) });

         }  
      
}]);
app.directive("selectPageTypeDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            element.html('<select id="PageTypeSelection" title="Choose Page Type" class= "browser-default d-none" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option value="{{x.FeedChannelPageTypeID}}" ng-repeat="x in PageTypeList.Data" >{{x.FeedChannelPageType}}</option >' +
                '</select>')
        }
    }

});
app.directive("selectPageCategoryDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            element.html('<select id="PageTypeSelection" title="Choose Page Category" class= "browser-default d-none" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option value="{{x.FeedChannelPageCategoryID}}" ng-repeat="x in PageCategoryList.Data" >{{x.FeedChannelPageCategory}}</option >' +
                '</select>')
        }
    }

})
 
app.directive("selectAgencyDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            let value = (attr.objstring != undefined && attr.objstring == "true") ? 'FeedChannelID:{{x.FeedChannelID}},LegalEntityID:{{x.LegalEntityID}}' : '{{x.FeedChannelID}}'

            let htmlData = "<div   class='d-flex alignv'><img src='{{x.PageLogo}}' alt_firstleter='{{x.PageName.slice(0,1)}}' class='box40px mw40px circle coversize mr10px'><div class='fg1 '>{{x.PageName}}</div></div>"
            element.html('<select title="Choose Agency" class= "browser-default d-none" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option html-data="' + htmlData +'" value="'+value+'" ng-repeat="x in AgencyList.Data" ></option >' +
                '</select>')
        }
    }

})
 