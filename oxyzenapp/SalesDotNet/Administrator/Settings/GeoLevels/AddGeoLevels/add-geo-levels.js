app.directive('appAddGeoLevels', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Settings/GeoLevels/AddGeoLevels/add-geo-levels-component.html'
    };
}]);

app.controller("addGeoLevelsCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', 'DataService', function ($window, $rootScope, $scope, $http,$timeout, DataService) {

    $scope.receivedData = DataService.getData();
    debugger
    $scope.edit = $scope.receivedData && $scope.receivedData.edit ? true:false
    DataService.resetData();
    $scope.title = $scope.edit  ? "Edit Geo Level" : "Add Geo Level"
    $rootScope.Activityfn({ ActivityAction: "open", title: $scope.title, headerBgColorClass: $scope.edit ? 'orange' : 'blue'  });
    //let entityFeedChannelID = GetUpdatePreference().LastUsedEntityFeedChannelID;
    $scope.receivedData["geolevelid"] = $scope.receivedData.geolevelid ? $scope.receivedData.geolevelid : 0,
    $scope.loader = {
     geoLevel:false,
     saving:false
    }
    let addGeoLevelFormFields= {
        GeoLevelID: $scope.edit ? $scope.receivedData.geolevelid :'',
        SCMSChannelID: $scope.receivedData.scmschannelid,
        GeoLevelName: $scope.edit ? $scope.receivedData.geolevelname:'',
        ChannelName: $scope.receivedData.scmschannelname,
        EntityFeedChannelID: $scope.receivedData.entityfeedchannelid,
        ReportingToGeoLevelID: $scope.edit ? $scope.receivedData.reportingtogeolevelid : $scope.receivedData.geolevelid
    }
    

    $scope.addGeoLevelFormInit = function () {
        
        $scope.addGeoLevelForm = angular.copy(addGeoLevelFormFields);
    }
    $scope.addGeoLevelFormInit()
    $scope.saveGeoLevel = function () {
        if ($scope.addEditGeoLevelFormGroup.$valid) {
            $scope.loader.saving = true;
            statustoast("Geo Level " + ($scope.edit ? 'updating...' : 'saving...'))
            const data = $scope.addGeoLevelForm
            debugger
            let url = $scope.edit ? "/channel/updateGeoLevel" : "/channel/addGeoLevel";
            $http.post(url, data).then((res) => {
                $scope.loader.saving = false;
                this.GoBackActivity()
                donetoast("Geo Level " + ($scope.edit ? 'update' : 'save') + " Succesfully")

            }, (err) => {
                $scope.loader.saving = false
                warningtoast("Unexpected Issue 95558")
            });
        } else {
            angular.forEach($scope.addEditGeoLevelFormGroup.$error, function (fields) {
                angular.forEach(fields, function (field) {
                    field.$setTouched();
                });
            });
        }


    }
    $scope.getGeoLevel = function () {
        $scope.loader.geoLevel = true;
        const data = {
            GeoLevelID: $scope.receivedData.geolevelid,
            SCMSChannelID: $scope.receivedData.scmschannelid,
            EntityFeedChannelID: $scope.receivedData.entityfeedchannelid
        }
        $http.post("/channel/getGeoLevelBelow", data).then((res) => {
            $scope.loader.geoLevel = false;
            debugger
            $scope.geolevelListing = res.data.dataset1
        }, (err) => {
            $scope.loader.geoLevel = false
            warningtoast("Unexpected Issue 14745")
        });


    }


    $scope.ngOnit = function () {
        $scope.getGeoLevel()

        $timeout(() => { M.updateTextFields();},1000)
    }
    $scope.ngOnit()
}])