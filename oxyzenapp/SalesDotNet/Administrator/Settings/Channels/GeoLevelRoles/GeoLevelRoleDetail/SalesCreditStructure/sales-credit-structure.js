app.directive('appSalesCreditStructure', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Settings/Channels/GeoLevelRoles/GeoLevelRoleDetail/SalesCreditStructure/sales-credit-structure-component.html'
    };
}]);

app.controller("salesCreditStructureCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', 'DataService', function ($window, $rootScope, $scope, $http,$timeout, DataService) {
    $scope.title ="salesCreditStructureCtrl"
    $scope.receivedData = DataService.getData();
    $scope.roleDetail = $scope.receivedData.roleDetail;
    $scope.loader = {
        salesCreditStructure: false
    }
    $scope.getSalesCreditStructureList = function () {
        $scope.loader.perdiemList = true;
        const data = {
            SCMSChannelID: $scope.receivedData.scmschannelid,
            GeoLevelID: $scope.receivedData.geolevelid,
            DesignationID: $scope.roleDetail.designationid,
            RoleID: $scope.roleDetail.roleid,
            ApplicableFrom:'',
            /*  ApplicableFrom: '2025-03-28',
              Currency: '',
              EligibleAmount: '',*/
            EntityFeedChannelID: $scope.receivedData.entityfeedchannelid.toString()
        }

        $http.post("/channel/GetSaleCredit", data).then((res) => {
            $scope.loader.salesCreditStructure = false;
            $scope.salesCreditStructureList = res.data[0].dataset1
        }, (err) => {
            $scope.loader.salesCreditStructure = false
            warningtoast("Unexpected Issue")
        });


    }
    $scope.deleteSalesCreditStructure = function (item) {

        confirmtoast("Do you want to delete this record", { dailogType: 'delete' }).then(res => {

            if (res) {
                $scope.deleteSalesCreditStructureAction(item)

            }

        })


    }
    $scope.deleteSalesCreditStructure = function (item) {

        const data = {
            SCMSChannelID: $scope.receivedData.scmschannelid,
            GeoLevelID: $scope.receivedData.geolevelid,
            DesignationID: $scope.roleDetail.designationid,
            RoleID: $scope.roleDetail.roleid,
            ApplicableFrom: $filter('date')(new Date(item.applicablefrom), 'yyyy-MM-dd'),
            //  Currency: '',
            //  EligibleAmount: '',
            EntityFeedChannelID: $scope.receivedData.entityfeedchannelid.toString()
        }

        $http.post("/channel/DeleteSaleCredit", data).then((res) => {
            donetoast("Record delete successful")
            $scope.getSalesCreditStructureList()

        }, (err) => {
           
            warningtoast("Unexpected Issue 5820089")
        });


    }


    $scope.ngOnit = function () {
        $scope.getSalesCreditStructureList()
    }
    $scope.ngOnit()
   
}])