app.directive('appPoi', [function () {
    return {
        templateUrl: '/Attendance/POI/poi-component.html'
    };
}]);

app.controller("poiController", ['$scope', '$rootScope', '$location', 'reqaction', '$http', 'DataService', 'LoginUserDetails', '$timeout', '$filter', function ($scope, $rootScope, $location, reqaction, $http, DataService, LoginUserDetails, $timeout, $filter) {
    $rootScope.mapview = false
    $rootScope.Activityfn({ ActivityAction: "open", title: 'Point Of Intent (POI)', GrpvAttendanceHeaderBgStyle: 'blue', bodyBgColorClass:'grey lighten-3' });

    $scope.loader = {
        executive:false
    }
    
    var today = new Date();
    $scope.StartDate = $filter('date')(today, 'MMM d, yyyy');

    $scope.dateChangeControls = function (val = 1) {
        let d = new Date($scope.StartDate);
        d.setDate(d.getDate() + val);
        $scope.StartDate  = $filter('date')(d, 'MMM d, yyyy');
        
        
        $scope.getPoi()
    }
    $scope.dateChange = function (val) {
         
        $scope.StartDate = val;
        $scope.getPoi()
    }
    

    $scope.getPoi = function () {
             
        $scope.listingLoader = true;
        const data = {
            CompanyFeedChannelID: compFeedChannelId, //"93997",
            ExecutiveFeedChannelID: $scope.poiExecutiveFeedChannelID,
            LoginFeedChannelID: LoginUserDetails.feedchannelid,
            POICompanyFeedChannelID: '',
            POICompanyAddressID:'',
            StartDate: $scope.StartDate,
            EndDate: $scope.StartDate,
        }

        $http.post("/empPOI/getEmpPOI", data).then((res) => {

            $scope.listingLoader = false;

            $scope.listingData = res.data[0]
            if ($scope.mapview) {
                $scope.mapViewLoad()
            }
        }, (err) => {
            $scope.listingLoader = false;
            warningtoast("Unexpected Issue 215200")
        });
    }
   
    $scope.getCompanyEmployees = function () {
        $scope.loader.executive = true

        const data = {
            CompanyFeedChannelID: compFeedChannelId
        }

        $http.post("/workplace/getCompanyEmployees", data).then((res) => {
            $scope.loader.executive = false;
            $scope.companyEmployeesListing = JSON.parse(res.data.ActionResult.result[0]).table
        }, (err) => {
            $scope.loader.executive = false
            warningtoast("Unexpected Issue 252411044")
        });


    }
    $scope.mapViewLoader = false
    $scope.mapViewChange = function (isChecked) {
        $scope.mapview = isChecked
        if (isChecked) {
            $scope.mapViewLoad()
        }
    }
    $scope.mapViewLoad = function () {
        $scope.mapViewLoader = true
        if ($scope.listingData.length > 0) {
              
           /* let locations = $scope.listingData.map((item, index) => ({
                title: item.poiplacename,
                lat: parseFloat(item.latitude) + parseFloat((index / 1000) * 2), lng: parseFloat(item.longitude) + parseFloat((index / 1000)),
                pinInfoWindowContent: '<div class="d-flex"><img  src="' + item.photo + '" grpvimgpannel="' + item.photo +'"  class= "mr10px box50px mw50px brds10px coversize  z-depth-1"> <div class="black-text left-align">' + item.poiplacename + '</div></div>'
            }))*/
            let locations = $scope.listingData.map((item, index) => ({
                title: item.poiplacename,
                lat: parseFloat(item.latitude), lng: parseFloat(item.longitude),
                pinInfoWindowContent: '<div class="d-flex"><img  src="' + item.photo + '" grpvimgpannel="' + item.photo + '"  class= "mr10px box50px mw50px brds10px coversize  z-depth-1"> <div class="black-text left-align">' + item.poiplacename + '</div></div>'
            }))
            //let locations = $scope.listingData.map((item, index) => ({ lat: parseFloat(item.latitude), lng: parseFloat(item.longitude) }))
        $timeout(() => {
            $scope.mapViewLoader = false

            GoogleMap({ mapId: ".poiMapView", locations: locations })
              
        }, 100)
        }
  }

    $scope.reloadListing = function () {
        $scope.getPoi()
    }
     
    if ($scope.Admin == 1) {
        $scope.getCompanyEmployees()
     } else {
        $scope.poiExecutiveFeedChannelID = LoginUserDetails.feedchannelid
        $scope.getPoi()
    }
}]);


