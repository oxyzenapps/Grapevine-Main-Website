app.directive('appAddPerdiem', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Settings/Channels/GeoLevelRoles/GeoLevelRoleDetail/Perdiem/AddPerdiem/add-perdiem-component.html'
    };
}]);

app.controller("addPerdiemCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', 'DataService', function ($window, $rootScope, $scope, $http,$timeout, DataService) {
    $scope.receivedData = DataService.getData();
    $scope.roleDetail = $scope.receivedData.roleDetail;
    $rootScope.Activityfn({ ActivityAction: "open", title: "Add Perdiem", headerBgColorClass: 'blue' });

    $scope.loader = {
        currency: false,


    }
    

    let perdiemFormFields = {
        SCMSChannelID: $scope.receivedData.scmschannelid,
        GeoLevelID: $scope.receivedData.geolevelid,
        DesignationID: $scope.roleDetail.designationid,
        RoleID: $scope.roleDetail.roleid,
        ApplicableFrom:'',
        Currency:'',
         EligibleAmount:'',
        EntityFeedChannelID: $scope.receivedData.entityfeedchannelid.toString()
    }


    $scope.perdiemFormInit = function () {
        $scope.perdiemForm = angular.copy(perdiemFormFields);
    }

    $scope.savePerdiem = function () {

        if ($scope.perdiemFormGroup.$valid) {

            let stsMsg = "Perdiem  is saving..."
            let stsSuccessMsg = "Perdiem is saved successfully"
            /* if ($scope.channelForm.SCMSChannelID > 0) {
                 stsMsg = "Channel partner is updating..."
                 stsSuccessMsg = "Channel partner update successfully"
             }*/
            statustoast(stsMsg)

            const data = $scope.perdiemForm
            $http.post("/channel/insertReimbursement", data).then((res) => {
                donetoast(stsSuccessMsg)
                $scope.GoBackActivity()
            }, (err) => {

                warningtoast("Unexpected Issue")
            });
        } else {

            angular.forEach($scope.perdiemFormGroup.$error, function (fields) {
                angular.forEach(fields, function (field) {
                    field.$setTouched();
                });
            });
        }


    }



    $scope.getCurrency = function () {
        $scope.CurrencyList =  CurrencyList();
    }
    $scope.ngOnit = function () {
        $scope.getCurrency()
        $scope.perdiemFormInit()
    }
    $scope.ngOnit()
}])