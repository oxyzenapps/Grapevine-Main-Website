app.directive('appAddSalesCreditStructure', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Settings/Channels/GeoLevelRoles/GeoLevelRoleDetail/SalesCreditStructure/AddSalesCreditStructure/add-sales-credit-structure-component.html'
    };
}]);

app.controller("addSalesCreditStructureCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', 'DataService', function ($window, $rootScope, $scope, $http,$timeout, DataService) {

    $scope.receivedData = DataService.getData();
    $scope.roleDetail = $scope.receivedData.roleDetail;
    $rootScope.Activityfn({ ActivityAction: "open", title: "Add Sales Credit Structure", headerBgColorClass: 'blue' });
   

    $scope.loader = {
        salesCreditStructure: false,


    }
    let salesCreditStructureFields = {
        SCMSChannelID: $scope.receivedData.scmschannelid,
        GeoLevelID: $scope.receivedData.geolevelid,
        DesignationID: $scope.roleDetail.designationid,
        RoleID: $scope.roleDetail.roleid,
        ApplicableFrom: '',
        SalesCredits:'',
       
        EntityFeedChannelID: $scope.receivedData.entityfeedchannelid.toString()
    }


    $scope.salesCreditFormInit = function () {
        $scope.salesCreditStructureForm = angular.copy(salesCreditStructureFields);
    }

    $scope.saveSalesCreditStructure = function () {

        if ($scope.salesCreditStructureFormGroup.$valid) {

            let stsMsg = "Sales Credit Structure  is saving..."
            let stsSuccessMsg = "Sales Credit Structure  saved successfully"
            /* if ($scope.channelForm.SCMSChannelID > 0) {
                 stsMsg = "Channel partner is updating..."
                 stsSuccessMsg = "Channel partner update successfully"
             }*/
            statustoast(stsMsg)

            const data = $scope.perdiemForm
            $http.post("/channel/insertSaleCredit", data).then((res) => {
                donetoast(stsSuccessMsg)
                $scope.GoBackActivity()
            }, (err) => {

                warningtoast("Unexpected Issue")
            });
        } else {

            angular.forEach($scope.salesCreditStructureForm.$error, function (fields) {
                angular.forEach(fields, function (field) {
                    field.$setTouched();
                });
            });
        }


    }



    $scope.getSalesCreditStructure = function () {
        $scope.loader.salesCreditStructure = true;
        const sendData = {}
        $http.post("/channel/getStakeHolderType", sendData).then((res) => {
             $scope.salesCreditStructureList = res.data[0].dataset1
         }, (err) => {
            $scope.loader.salesCreditStructure = false
            warningtoast("Unexpected Issue 5851821")
        });

    }
    $scope.ngOnit = function () {
        $scope.salesCreditFormInit()
        $scope.getSalesCreditStructure()
    }
    $scope.ngOnit()
}])