
app.service('Activities', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {
    this.GetEvents = (obj = {}) => {
        $rootScope.EventList = {}
        $rootScope.EventList.Loading = true
        // { PastActivitiesOnly:,UpcomingActivitiesOnly}
        // ActivityTypeID: 2 for event
         let req = reqaction.httpsreq({ ...obj, url: '/workplace/GetAllActivities', ActivityTypeID: 2, stringify: false })
        req.then((res) => {
            if (obj.UpcomingActivitiesOnly == 1) {
                $rootScope.EventList.UpComingEventList = {}
                $rootScope.EventList.UpComingEventList.Data = res
            } else if (obj.PastActivitiesOnly == 1) {
                $rootScope.EventList.PastEventList= {}
                $rootScope.EventList.PastEventList.Data = res
            }
            
            $rootScope.EventList.Loading = false
        }, (err) => { warningtoast("Unexpected Error 28126385" + err) });
    }

}]);
app.service('Offers', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {
    this.Get = (obj = {}) => {
        $rootScope.OffersList = {}
        $rootScope.OffersList.Loading = true
        //  Offers.Get({ SortOption:1})  New Offers
        // Offers.Get({ SortOption:1,IgnoreMyListings:0,ListingCategoryID:2}) // for my offer New Offers
        let req = reqaction.httpsreq({ ...obj, url: '/workplace/GetAllListingOffer',stringify: false })
        req.then((res) => {
                $rootScope.OffersList.myOffers = {}
                $rootScope.OffersList.myOffers.Data = res
                $rootScope.OffersList.myOffers.Loading = false
                $rootScope.OffersList.Loading = false
        }, (err) => { warningtoast("Unexpected Error 285004525" + err) });
    }

}]);
app.service('LeadActivity', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {
    this.Get = (obj = {}) => {
        $rootScope.LeadActivityList = {}
        $rootScope.LeadActivityList.Loading = true

        //     LeadActivity.Get({ CRMActivitystatusID:"AST-8,AST-9",PageSize:3,EntityFeedChannelID:}) for site visited
        let req = reqaction.httpsreq({ ...obj, url: '/OxyzenCRM/crm_get_lead_activity', stringify: false })
        req.then((res) => {
            $rootScope.LeadActivityList.Data = res
            $rootScope.LeadActivityList.Loading = false;
         //   "{"LeadThreadID":"","ActivityThreadID":"","CRMActivityTypeID":"","CRMActivitySubTypeID":"AST - 8, AST - 9","CRMActivitystatusID":"AS - 1, AS - 2, AS - 6","LeadTagValue":"","PageID":"1","PageSize":"20","AssociateFeedChannelID":"","AgencyFeedChannelID":"0","AgencyContactFeedChannelID":"0","RowNum":"1","LoginFeedChannelID":"25","EntityFeedChannelID":"94096"}"
           }, (err) => { warningtoast("Unexpected Error 6952582" + err) });
    }

}]);

app.directive('appAccessSelection', [function () {
    return {
        templateUrl: '/SalesDotNet/AccessSelection/access-selection-component.html'
    };
}]);
app.directive('homeTabTemplate', [function () {
    return {
        templateUrl: '/SalesDotNet/homeTemplate.html'
    };
}]);
app.directive('businessTabTemplate', [function () {
    return {
        templateUrl: '/SalesDotNet/businessTemplate.html'
    };
}]);
app.directive('listingTabTemplate', [function () {
    return {
        templateUrl: '/SalesDotNet/listingTemplate.html'
    };
}]);
app.directive('discussionTabTemplate', [function () {
    return {
        templateUrl: '/SalesDotNet/discussionTemplate.html'
    };
}]);
app.directive('offerListDirective', [function () {
    return {
        templateUrl: '/SalesDotNet/offerListDirective.html'
    };
}]);
app.directive('clientVisitDirective', [function () {
    return {
        templateUrl: '/SalesDotNet/clientVisitDirective.html'
    };
}]);

app.controller("SaleDotNetMainCtrl", ['$window', '$rootScope', '$scope', 'Activities', 'Offers', 'LoginUserDetails', 'LeadActivity', 'EntityFeedChannelID', 'CompanyService', 'UserProfileDetails', 'LeadService', 'Preference', 'PartnerAssignmentService', function ($window, $rootScope, $scope, Activities, Offers, LoginUserDetails, LeadActivity, EntityFeedChannelID, CompanyService, UserProfileDetails, LeadService, Preference, PartnerAssignmentService ) {
    $scope.SalesNetTab = { tabid: 1, title: 'Sales.Net' };
    
    $scope.LoginUserDetails = {
        ...LoginUserDetails,
        ...UserProfileDetails.get(LoginUserDetails.LoginFeedChannelID),
        CompanyDetails: CompanyService.GetCompanyDetails({ FeedChannelID: Preference.GetAndSet().LastUsedEntityFeedChannelID})[0]
    }
    $scope.EntityFeedChannelID = EntityFeedChannelID.GetLastUsedEntityFeedChannelID()
    $scope.SalesNetTabs = (obj = {}) => {
        $scope.SalesNetTab = obj;
        if (obj.tabid == 2) {
            PartnerAssignmentService.GetCpCounts()

        }
    }
    
   
    CompanyService.GetExeCompany();
    
    Activities.GetEvents({ UpcomingActivitiesOnly: 1,PageSize: 3})
    Offers.Get({ SortOption: 1, IgnoreMyListings: 0, ListingCategoryID: 2, IsPosted: 0, OnlyNonExpiredListingID: 0, PageSize: 3 }) 
    LeadActivity.Get({ CRMActivitySubTypeID: "AST-8,AST-9", CRMActivitystatusID: "AS-1,AS-2,AS-6", PageSize: 3, EntityFeedChannelID: 0, AgencyFeedChannelID: $scope.EntityFeedChannelID })
    LeadService.Get({ PageSize: 3, EntityFeedChannelID: 0, AgencyFeedChannelID: $scope.EntityFeedChannelID, PipelineThreshold1:70, PipelineThreshold2:100})
    $scope.SetCompany = (CompanyEntityFeedChannelID) => {
        statustoast("We are updating your company...")
        Preference.Update({ LastUsedEntityFeedChannelID: CompanyEntityFeedChannelID });
        $scope.LoginUserDetails.CompanyDetails = CompanyService.GetCompanyDetails({ FeedChannelID: CompanyEntityFeedChannelID})[0]
        donetoast("Update Successfully")
      //  $window.location.reload();
    }
}]);
app.controller("cpCtrl", ['$rootScope', '$scope', 'Offers', function ($rootScope, $scope, Offers) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "Channel Partner", headerBgColorClass: 'green hide' });
    $scope.offerListDirectiveClasses = "z-depth-1 mb10px white"
    Offers.Get({ SortOption: 1, IgnoreMyListings: 0, ListingCategoryID: 2, IsPosted: 0, OnlyNonExpiredListingID: 0, PageSize: 20 }) // for my offer

}]);

app.controller("offerCtrl", ['$rootScope', '$scope', 'Offers', function ($rootScope, $scope, Offers) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "Offer List", headerBgColorClass: 'green' });
    $scope.offerListDirectiveClasses = "z-depth-1 mb10px white"
    Offers.Get({ SortOption: 1, IgnoreMyListings: 0, ListingCategoryID: 2, IsPosted: 0, OnlyNonExpiredListingID: 0, PageSize: 20 }) // for my offer

}]);
app.controller("clientVisitCtrl", ['$rootScope', '$scope', 'LeadActivity','EntityFeedChannelID', function ($rootScope, $scope, LeadActivity, EntityFeedChannelID ) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "Client Visit", headerBgColorClass: 'green', bodyBgColorClass:'grey lighten-4'  });
     $scope.clientVisitDirectiveClasses = "z-depth-1 mb10px white"
    LeadActivity.Get({ CRMActivitySubTypeID: "AST-8,AST-9", CRMActivitystatusID: "AS-1,AS-2,AS-6", EntityFeedChannelID: 0, AgencyFeedChannelID: EntityFeedChannelID.GetLastUsedEntityFeedChannelID() })
}]);
app.controller("bookingCtrl", ['$rootScope', '$scope', 'EntityFeedChannelID', 'LeadService', function ($rootScope, $scope, EntityFeedChannelID, LeadService) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "Booking", headerBgColorClass: 'green', bodyBgColorClass: 'grey lighten-4' });
    $scope.BookingDirectiveClasses = "z-depth-1 mb10px white padding10px"
    LeadService.Get({ PageSize: 3, EntityFeedChannelID: 0, AgencyFeedChannelID: EntityFeedChannelID.GetLastUsedEntityFeedChannelID(), PipelineThreshold1: 70, PipelineThreshold2: 100 })
}]);
app.controller("CompanyFirmCtrl", ['$rootScope', '$scope', 'LoginUserDetails', 'PageService', function ($rootScope, $scope, LoginUserDetails,PageService) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "Company", headerBgColorClass: 'green', bodyBgColorClass: 'grey lighten-4' });
    PageService.GetAgency({ LoginFeedChannelID: LoginUserDetails.LoginFeedChannelID })

    $scope.SearchAgency = (obj = {}) => {
        PageService.GetAgency({ LoginFeedChannelID: LoginUserDetails.LoginFeedChannelID, ...obj})

    }
}]);
app.controller("addCompanyFirmCtrl", ['$rootScope', '$scope', 'LoginUserDetails', 'CompanyService', 'CompanyEntityTypeService', 'TaxService', 'LocationService', 'PageService', 'WorkspaceService', function ($rootScope, $scope, LoginUserDetails, CompanyService, CompanyEntityTypeService, TaxService, LocationService, PageService, WorkspaceService) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "Add Company", headerBgColorClass: 'green', bodyBgColorClass: 'grey lighten-4' });

    CompanyEntityTypeService.Get()
    TaxService.GetStatus();
    PageService.GetPageType()
    CompanyService.GetAgencySubType();
    CompanyService.GetAgencyBadgeType();
    WorkspaceService.GetWorkSpace({FeedChannelID: 0, WorkSpaceID: 0, SpaceID:0});
    $scope.GetPageCategory = (obj = {}) => {
        PageService.GetPageCategory(obj)
    }
    $scope.GetCompanyReferByAssociate = (obj = {})=>{

        CompanyService.GetCompanyExeProfile(obj)
    }
    PageService.GetAgency({ LoginFeedChannelID:LoginUserDetails.LoginFeedChannelID})
    $scope.CompanyFirmFormObj = {
        Active: 0,
        EditLocked: 0,
       // AgencyFeedChannelID : "206325"
    }
    
    $scope.CompanyFormSlide = 1
    $scope.SubmitCompanyDetails = (obj = {}) => {
        if ($scope.CompanyFormSlide == 1) {
            let res = CompanyService.Add(obj)[0]    // return obj { companyid  0   currentownerfeedchannelid  :  0 currentownername : ""  currentownerpic  :  ""  feedchannelid  :  0  returnvalue  : -3;
            //206325
            if ([-2, -3].includes(res.returnvalue) == false) {
                $scope.CompanyFirmFormObj.AgencyFeedChannelID = res.feedchannelid
                $scope.CompanyFormSlide = 2;
            } else {
                let msg = () => {
                    if (res.returnvalue == "-3") { return 'City locality cannot be blank' }
                    if (res.returnvalue == "-2") { return 'Company Name Cannot be blank' }

                }
                warningtoast(msg);

            }

            
        } else if ($scope.CompanyFormSlide == 2) {

            CompanyService.UpdateAgenciesSalesPrice(obj);
            $scope.CompanyFormSlide = 3;
         } else if ($scope.CompanyFormSlide == 3) {
           
            CompanyService.UpdateAgencyDealsIn(obj);

            $scope.CompanyFormSlide = 4

        } else if ($scope.CompanyFormSlide == 4) {
            CompanyService.AddAcencyWorkspace(obj)
              $scope.CompanyFormSlide = 5
        } else if ($scope.CompanyFormSlide == 5) {
            CompanyService.AddAcencyRecognitions(obj)
       }
       
        $scope.digest()
    }


}]);
app.controller("addCompanyContactCtrl", ['$rootScope', '$scope', 'PageService', 'CompanyService', function ($rootScope, $scope, PageService, CompanyService) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "Add Contact", headerBgColorClass: 'green', bodyBgColorClass: 'grey lighten-4' });

    PageService.GetAgency()

    $scope.OnCompanyChange = (obj= { }) => {
        CompanyService.GetCompanyDegination(obj)
        CompanyService.GetCompanyRoles(obj)
     }
    $scope.CompanyContactFormObj = {}

    $scope.SubmitCompanyContact = (obj = {})=>{
         CompanyService.AddContact(obj)
    }
}]);