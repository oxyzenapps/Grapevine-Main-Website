app.directive('appGeoLevels', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Settings/GeoLevels/geo-levels-component.html'
    };
}]);

app.controller("geoLevelsCtrl", ['$window', '$rootScope', '$scope', '$http', function ($window, $rootScope, $scope, $http) {

    $rootScope.Activityfn({ ActivityAction: "open", title: "Geo Levels", headerBgColorClass: 'blue' });
    $scope.loader = {
        geoLevel: false,
         
    }
    $scope.getGeoLevelBelow = function () {
        
        let entityFeedChannelID = GetUpdatePreference().LastUsedEntityFeedChannelID;

        $scope.loader.geoLevel = true;
        const data = {
            GeoLevelID: "0",
            SCMSChannelID: "0",
            EntityFeedChannelID: entityFeedChannelID
        }
        $http.post("/geoLevels/getGeoLevelBelow", data).then((res) => {
            $scope.loader.geoLevel = false;
            $scope.geolevelListing = res.data[0]
        }, (err) => {
            $scope.loader.geoLevel = false
            warningtoast("Unexpected Issue 14745")
        });
    }
    $scope.getGeoLevelBelow()

}])