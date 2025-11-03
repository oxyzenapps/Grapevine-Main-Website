app.directive('appPerdiem', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Settings/Channels/GeoLevelRoles/GeoLevelRoleDetail/Perdiem/perdiem-component.html'
    };
}]);

app.controller("perdiemCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', '$filter', 'DataService', function ($window, $rootScope, $scope, $http, $timeout, $filter,DataService) {
$scope.title="Perdiem"
    $scope.receivedData = DataService.getData();
    $scope.roleDetail = $scope.receivedData.roleDetail
    $scope.loader = {
        perdiemList: false
    }
    $scope.getPerdiemList = function () {
        $scope.loader.perdiemList = true;
        const data = {
            SCMSChannelID: $scope.receivedData.scmschannelid,
            GeoLevelID: $scope.receivedData.geolevelid,
            DesignationID: $scope.roleDetail.designationid,
            RoleID: $scope.roleDetail.roleid,
          /*  ApplicableFrom: '2025-03-28',
            Currency: '',
            EligibleAmount: '',*/
            EntityFeedChannelID: $scope.receivedData.entityfeedchannelid.toString()
        }

        $http.post("/channel/getReimbursement", data).then((res) => {
            $scope.loader.perdiemList = false;
            $scope.perdiemList = res.data[0].dataset1
        }, (err) => {
            $scope.loader.geoLevelRoleList = false
            warningtoast("Unexpected Issue")
        });


    }
    $scope.deletePerdiem = function (item) {

        confirmtoast("Do you want to delete this record", { dailogType: 'delete' }).then(res => {

            if (res) {
                $scope.deletePerdiemAction(item)

            }

        })


    }
    $scope.deletePerdiemAction = function (item) {

        const data = {
            SCMSChannelID: $scope.receivedData.scmschannelid,
            GeoLevelID: $scope.receivedData.geolevelid,
            DesignationID: item.designationid,
            RoleID: item.roleid,
            ApplicableFrom: $filter('date')(new Date(item.applicablefrom), 'yyyy-MM-dd'),
            //  Currency: '',
            //  EligibleAmount: '',
            EntityFeedChannelID: $scope.receivedData.entityfeedchannelid.toString()
        }
        $http.post("/channel/delReimbursement", data).then((res) => {
            donetoast("Record delete successful")
            $scope.getPerdiemList()

        }, (err) => {
            $scope.loader.channelList = false
            warningtoast("Unexpected Issue 46546")
        });


    }


    $scope.ngOnit = function () {
        $scope.getPerdiemList()
    }
    $scope.ngOnit();
   
}])