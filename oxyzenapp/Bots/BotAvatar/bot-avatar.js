app.directive('appBotAvatar', [function () {
    return {
        templateUrl: '/Bots/BotAvatar/bot-avatar-component.html'
    };
}]);

app.controller("botAvatarCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', '$location', 'DataService', function ($window, $rootScope, $scope, $http, $timeout, $location, DataService) {
   $scope.receivedData = DataService.getData();
  if ($scope.receivedData && $scope.receivedData.bot_id) {
      $scope.details = $scope.receivedData
      DataService.resetData();
    } else {
      $location.path("/")
      $scope.GoBackActivity()
      return
    }
    $rootScope.Activityfn({ ActivityAction: "open", title: "Avatar ", headerBgColorClass: 'blue' });
    $scope.loader = {
        list: false
    }
    $scope.setDataInService = function () {
        DataService.setData($scope.details);
    }
    $scope.getMainListing = function () {
        $scope.loader.list= true;
        const data = {
            BOTID: $scope.details.bot_id,
           }

        $http.post("/bot/getAvatar", data).then((res) => {
            $scope.loader.list = false;
            $scope.list = res.data.dataset1
        }, (err) => {
            $scope.loader.list = false
            warningtoast("Unexpected Issue")
        });


    }

    $scope.geoLevelRoleDetail = function (data) {
        DataService.setData({ ...$scope.receivedData, ...{ roleDetail: data } })
    }

    $scope.edit = function (item) {
        DataService.setData({ avatarDetails: item, ...$scope.details,edit:true });
    }
    $scope.delete = function (item) {
       confirmtoast("Do you want to delete this record", { dailogType: 'delete' }).then(res => {
             if (res) {
                 $scope.deleteAction(item)
                 }
             })
    }
    $scope.deleteAction = function (item) {
        
        const data = {
            BOTID: item.botid,
            BOTAvatarID: item.avatarid,
            }

        $http.post("/bot/deleteAvatar", data).then((res) => {
            donetoast("Record delete successful")
            $scope.getMainListing()

        }, (err) => {
            $scope.loader.list = false
            warningtoast("Unexpected Issue 46546")
        });


    }
    
    $scope.ngOnIt = function () {
        $scope.getMainListing()
    }



    $scope.ngOnIt()
}])

