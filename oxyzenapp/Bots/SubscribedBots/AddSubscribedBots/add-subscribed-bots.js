app.directive('appAddSubscribedBot', [function () {
    return {
        templateUrl: '/Bots/SubscribedBots/AddSubscribedBots/add-subscribed-bots-component'
    };
}]);

app.controller("addSubscribedBotCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', '$location', 'LoginUserDetails', 'DataService', 'CompanyService', 'Preference', 'CommonService', 'BotService', function ($window, $rootScope, $scope, $http, $timeout, $location, LoginUserDetails, DataService, CompanyService, Preference, CommonService ,BotService) {
    $scope.edit = false
    $scope.receivedData = DataService.getData();
    
    if ($scope.receivedData && $scope.receivedData.botid) {
        $scope.details = $scope.receivedData
        $scope.edit = $scope.details.edit ?  true : false
        DataService.resetData();
    } else {
       // $location.path("/")
    }
    $rootScope.Activityfn({ ActivityAction: "open", title: $scope.edit ? "Update Subscribed  BOT":"Add Subscribed BOT", headerBgColorClass: $scope.edit ? 'orange':'blue' });
   $scope.setDataInService = function () {
        DataService.setData($scope.details);
    }
    $scope.loader = {
        botList: false,
        avatarList: false,
        
   }

    let addFormFields = {
        BOTID: $scope.edit ? $scope.details.botid:null,//$scope.receivedData.botid,
        BOTAvatarID: $scope.edit ? $scope.details.avatarid: null,
        SubscribedByFeedChannelID: $scope.edit ? $scope.details.bottypeid : 0,
       
        }
    

    $scope.addFormInit = function () {
        $scope.addForm = angular.copy(addFormFields);
    }
   
    $scope.save = function () {


        if ($scope.FormGroup.$valid) {

            let stsMsg =  "BOT  is saving..."
            let stsSuccessMsg =  "BOT  is saved successfully"
           /* if ($scope.channelForm.SCMSChannelID > 0) {
                stsMsg = "Channel partner is updating..."
                stsSuccessMsg = "Channel partner update successfully"
            }*/
            statustoast(stsMsg)
          
            const data = $scope.addForm
             
            BotService.addSubscribedBot(data)
                .then(function (res) {
                    donetoast(stsSuccessMsg)
                   // $scope.setDataInService()
                    $scope.GoBackActivity()
                    $rootScope.$broadcast("subscribeBotRefreshList");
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
  

    $scope.getBotList = function () {
     
        $scope.loader.botTypeList = true
         
        const data = {
 
        }
        BotService.getBot(data)
            .then(function (res) {
                $scope.loader.botList = false
                $scope.botList =  res.data.dataset1
              })
            .catch(function (err) {
                $scope.loader.botList = false
                console.error("Error fetching template:", err);
            });
    }
    $scope.getBotAvatarList = function (BOTID) {

        $scope.loader.avatarList = true

        const data = {
            BOTID: BOTID
        }
        BotService.getBotAvatar(data)
            .then(function (res) {
                $scope.loader.avatarList = false
                $scope.avatarList = res.data.dataset1

            })
            .catch(function (err) {
                $scope.loader.avatarList = false
                console.error("Error fetching template:", err);
            });
    }
    
   
    $scope.dropdownList = function () {
        $scope.getBotList()
   
      
    }
  $scope.ngOnIt = function () {
         
        $scope.addFormInit()
      $scope.dropdownList()
     }
    $scope.ngOnIt()
}])