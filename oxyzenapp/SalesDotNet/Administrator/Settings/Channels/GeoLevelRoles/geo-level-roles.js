app.directive('appGeoLevelRole', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Settings/Channels/GeoLevelRoles/geo-level-roles-component.html'
    };
}]);

app.controller("geoLevelRolesCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', 'DataService', function ($window, $rootScope, $scope, $http, $timeout, DataService) {


    $scope.receivedData = DataService.getData();
    // DataService.resetData();
    $rootScope.Activityfn({ ActivityAction: "open", title: "Geo Level Roles", headerBgColorClass: 'blue' });
    $scope.loader = {
        geoLevelRoleList: false
    }
    $scope.getGeoLevelRolelList = function () {
        $scope.loader.geoLevelRoleList= true;
        const data = {
            SCMSChannelID: $scope.receivedData.scmschannelid,
            GeoLevelID: $scope.receivedData.geolevelid,
            DesignationID: 0,
            RoleID: 0,
           
            EntityFeedChannelID: $scope.receivedData.entityfeedchannelid.toString()
        }

        $http.post("/channel/getChannelRole", data).then((res) => {
            $scope.loader.geoLevelRoleList = false;
            debugger
            $scope.geoLevelRoleList = res.data[0].dataset1
        }, (err) => {
            $scope.loader.geoLevelRoleList = false
            warningtoast("Unexpected Issue")
        });


    }

    $scope.geoLevelRoleDetail = function (data) {
        DataService.setData({ ...$scope.receivedData, ...{ roleDetail: data } })
    }
    $scope.deleteGeoLevelRole = function (item) {

        confirmtoast("Do you want to delete this record", { dailogType: 'delete' }).then(res => {

            if (res) {
                $scope.deleteGeoLevelRoleAction(item)

            }

        })


    }
    $scope.deleteGeoLevelRoleAction = function (item) {
        
        const data = {
            SCMSChannelID: item.scmschannelid,
            GeoLevelID: item.geolevelid,
            DesignationID: item.designationid,
            RoleID: item.roleid,
            EntityFeedChannelID: item.entityfeedchannelid.toString()
        }

        $http.post("/channel/delChannelRole", data).then((res) => {
            donetoast("Record delete successful")
            $scope.getGeoLevelRolelList()

        }, (err) => {
            $scope.loader.channelList = false
            warningtoast("Unexpected Issue 46546")
        });


    }
    
    $scope.ngOnIt = function () {
        $scope.getGeoLevelRolelList()
    }



    $scope.ngOnIt()
}])

