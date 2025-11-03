app.directive('appAddAABr', [function () {
    return {
        templateUrl: '/Bots/BotAAB/AddAAB/add-aab-component.html'
    };
}]);

app.controller("addAABCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', '$location', 'LoginUserDetails', 'DataService', 'CompanyService', 'Preference', 'BotService', function ($window, $rootScope, $scope, $http, $timeout, $location, LoginUserDetails, DataService, CompanyService, Preference, BotService) {
    $scope.edit = false
    $scope.receivedData = DataService.getData();
    if ($scope.receivedData && $scope.receivedData.bot_id) {
        $scope.details = $scope.receivedData
         
        $scope.edit = $scope.details.edit ?  true : false
        DataService.resetData();
    } else {
        $location.path("/")
    }
   $rootScope.Activityfn({ ActivityAction: "open", title:$scope.edit ? "Update AAB":"Add AAB", headerBgColorClass: $scope.edit ? 'orange':'blue' });
   $scope.setDataInService = function () {
        DataService.setData($scope.details);
    }
    $scope.loader = {
        applicationList: false,
        applicationEventTypeList: false,
   }

    let addFormFields = {
        BOTID: $scope.details.bot_id,//$scope.receivedData.botid,
        ApplicationID: $scope.edit ?null : null,
        ApplicationEventTypeID: $scope.edit ? null :null,
       
        }
    

    $scope.addFormInit = function () {
        $scope.addForm = angular.copy(addFormFields);
    }
   
    $scope.save = function () {


        if ($scope.FormGroup.$valid) {

            let stsMsg =  "AAB  is saving..."
            let stsSuccessMsg =  "AAB  is saved successfully"
           /* if ($scope.channelForm.SCMSChannelID > 0) {
                stsMsg = "Channel partner is updating..."
                stsSuccessMsg = "Channel partner update successfully"
            }*/
            statustoast(stsMsg)
          
            const data = $scope.addForm
             
            BotService.AddAAB(data)
                .then(function (res) {
                    donetoast(stsSuccessMsg)
                    $scope.setDataInService()
                    $scope.GoBackActivity()
                }, (err) => {
                    warningtoast("Unexpected Issue")
                });

        } else {

            angular.forEach($scope.FormGroup.$error, function (fields) {
                angular.forEach(fields, function (field) {
                    field.$setTouched();
                });
            });
        }


    }
  

    $scope.getApplication = function () {
     
        $scope.loader.applicationList = true
         
        const data = {
            ActionType: 'Get',
            EntityFeedChannelID: 0,
            FeedChannelID: LoginUserDetails.LoginFeedChannelID,
            loginID: LoginUserDetails.LoginFeedChannelID,
            LoginFeedChannelID: LoginUserDetails.LoginFeedChannelID,
        }
        BotService.crmInsertFeedApplication(data)
            .then(function (res) {
                $scope.loader.applicationList = false
                $scope.applicationList = JSON.parse(res.data.ActionResult.result[0])

            })
            .catch(function (err) {
                $scope.loader.applicationList = false
                console.error("Error fetching template:", err);
            });
    }
    $scope.getApplicationEvent = function (applicationid) {
        $scope.loader.applicationEventList = true
         
        const data = {
            ActionType: 'get application events',
            applicationid: applicationid,
            FeedChannelID: LoginUserDetails.LoginFeedChannelID,
            loginID: LoginUserDetails.LoginFeedChannelID,
            LoginFeedChannelID: LoginUserDetails.LoginFeedChannelID,
        }
        BotService.crmInsertFeedApplication(data)
            .then(function (res) {
                $scope.loader.applicationEventList = false
                $scope.applicationEventList = JSON.parse(res.data.ActionResult.result[0])

            })
            .catch(function (err) {
                $scope.loader.applicationEventList = false
                console.error("Error fetching template:", err);
            });
    }
    $scope.dropdownList = function () {
       // $scope.getApplicationEvent()
        $scope.getApplication()
    }
  $scope.ngOnIt = function () {
         
        $scope.addFormInit()
      $scope.dropdownList()
     }
    $scope.ngOnIt()
}])