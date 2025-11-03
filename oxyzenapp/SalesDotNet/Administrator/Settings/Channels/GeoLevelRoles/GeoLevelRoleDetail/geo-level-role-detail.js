app.directive('appGeoLevelRoleDetail', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Settings/Channels/GeoLevelRoles/GeoLevelRoleDetail/geo-level-roleDetail-component.html'
    };
}]);

app.controller("geoLevelRoleDetailCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', 'DataService', function ($window, $rootScope, $scope, $http,$timeout, DataService) {

    $scope.receivedData = DataService.getData();
    $scope.roleDetail = $scope.receivedData.roleDetail;
  //  DataService.resetData();
    $scope.tabId = 1
    $rootScope.Activityfn({ ActivityAction: "open", title: "Detail", headerBgColorClass: 'blue' });
    var instance = M.Tabs.init($(".tabs"), {
        onShow: function (tab) {
            $scope.updateTab(tab.id);
        }
    });
    $scope.updateTab = function (selectedTab) {
        debugger
        if (selectedTab === 'SalesCreditStructure') {
            $scope.tabId = 2
        } else {
            $scope.tabId = 1
        }
        $scope.$digest()
    }
 /*   $scope.ngOnit = function () {
       
    }
    $scope.ngOnit()*/
}])