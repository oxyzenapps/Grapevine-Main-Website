app.config(['$routeProvider', function ($routeProvider) {
    $routeProvider.when("/cp", {
        templateUrl: "/SalesDotNet/ChannelPartner/channelPartner.html",
        controller: "cpCtrl"
    })
    $routeProvider.when("/administrator", {
        templateUrl: "/SalesDotNet/Administrator/administrator-component.html",
        controller: "administratorCtrl"
    })
    $routeProvider.when("/geoLevels", {
        templateUrl: "/SalesDotNet/Administrator/Settings/GeoLevels/geo-levels-component.html",
        //controller: "geoLevelsCtrl"
    })
    $routeProvider.when("/addGeoLevels", {
        templateUrl: "/SalesDotNet/Administrator/Settings/GeoLevels/AddGeoLevels/add-geo-levels-component.html",
        //controller: "addGeoLevelsCtrl"
    })
    $routeProvider.when("/geoLevelRoles", {
        templateUrl: "/SalesDotNet/Administrator/Settings/Channels/GeoLevelRoles/geo-level-roles-component.html",
        //controller: "addGeoLevelsCtrl"
    })
    $routeProvider.when("/addGeoLevelRole", {
        templateUrl: "/SalesDotNet/Administrator/Settings/Channels/GeoLevelRoles/AddGeoLevelRole/add-geo-level-role-component.html",
        //controller: "addGeoLevelsCtrl"
    })
    $routeProvider.when("/geoLevelRoleDetail", {
        templateUrl: "/SalesDotNet/Administrator/Settings/Channels/GeoLevelRoles/GeoLevelRoleDetail/geo-level-role-detail-component.html",
        //controller: "addGeoLevelsCtrl"
    })
    $routeProvider.when("/addPerdiem", {
        templateUrl: "/SalesDotNet/Administrator/Settings/Channels/GeoLevelRoles/GeoLevelRoleDetail/Perdiem/AddPerdiem/add-perdiem-component.html",
        //controller: "addGeoLevelsCtrl"
    })
    $routeProvider.when("/addSalesCreditStructure", {
        templateUrl: "/SalesDotNet/Administrator/Settings/Channels/GeoLevelRoles/GeoLevelRoleDetail/SalesCreditStructure/AddSalesCreditStructure/add-sales-credit-structure-component.html",
        //controller: "addGeoLevelsCtrl"
    })
    $routeProvider.when("/addChannels", {
        templateUrl: "/SalesDotNet/Administrator/Settings/Channels/AddChannel/add-channel-component.html",
       // controller: "addChannelCtrl"
    })
    $routeProvider.when("/channels", {
        templateUrl: "/SalesDotNet/Administrator/Settings/Channels/channels-component.html",
        //controller: "channelsCtrl"
    })
    $routeProvider.when("/addChannelPath", {
        templateUrl: "/SalesDotNet/Administrator/Settings/Channels/AddChannelPath/add-channel-path-component.html",
        // controller: "addChannelCtrl"
    })
    $routeProvider.when("/channelPartner", {
        templateUrl: "/SalesDotNet/Administrator/Settings/Channels/ChannelPartner/channel-partner-component.html",
        // controller: "addChannelCtrl"
    })
    $routeProvider.when("/addChannelPartner", {
        templateUrl: "/SalesDotNet/Administrator/Settings/Channels/ChannelPartner/AddChannelPartner/add-channel-partner-component.html",
        // controller: "addChannelCtrl"
    })
    $routeProvider.when("/addChExe", { // add Channel Executive
        templateUrl: "/SalesDotNet/Administrator/Settings/Channels/ChannelExecutive/AddChannelExecutive/add-channel-executive-component.html",
        
    })
    $routeProvider.when("/ChExe", { //   Channel Executive
        templateUrl: "/SalesDotNet/Administrator/Settings/Channels/ChannelExecutive/channel-executive-component.html",

    })
    $routeProvider.when("/addChannelSetting", { // add Channel Settings
        templateUrl: "/SalesDotNet/Administrator/Settings/Channels/ChannelSetting/AddChannelSetting/add-channel-setting-component.html",

    })
    $routeProvider.when("/ChannelSetting", { //   Channel Settings
        templateUrl: "/SalesDotNet/Administrator/Settings/Channels/ChannelSetting/channel-setting-component.html",

    })
   
    
    $routeProvider.when("/offer", {
        templateUrl: "/SalesDotNet/offer.html",
        controller: "offerCtrl"
    }).when("/clientVisit", {
        templateUrl: "/SalesDotNet/clientVisit.html",
        controller: "clientVisitCtrl"
    }).when("/booking", {
        templateUrl: "/SalesDotNet/booking.html",
        controller: "bookingCtrl"
    }).when("/CompanyFirm", {
        templateUrl: "/SalesDotNet/CompanyFirm.html",
        controller: "CompanyFirmCtrl"
    }).when("/addCompanyFirm", {
        templateUrl: "/SalesDotNet/AddCompanyFirm.html",
        controller: "addCompanyFirmCtrl"
    }).when("/addCompanyContact", {
        templateUrl: "/SalesDotNet/AddCompanyContact.html",
        controller: "addCompanyContactCtrl"
    })
}]);