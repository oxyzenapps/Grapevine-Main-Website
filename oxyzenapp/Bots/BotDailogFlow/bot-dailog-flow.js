app.directive('appBotDailogFlow', [function () {
    return {
        templateUrl: '/Bots/BotAvatar/bot-dailog-flow-component.html'
    };
}]);

app.controller("botDailogFlowCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', '$location', 'DataService','BotService', function ($window, $rootScope, $scope, $http, $timeout, $location, DataService,BotService) {
    $scope.receivedData = DataService.getData();
    $scope.addBotsFlowResponse = false;
  if ($scope.receivedData && $scope.receivedData.bot_id) {
      $scope.details = $scope.receivedData
      DataService.resetData();
    } else {
      $location.path("/")
      $scope.GoBackActivity()
      return
    }
    $rootScope.Activityfn({ ActivityAction: "open", title: "BOT Dailog Flow", headerBgColorClass: 'blue' });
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
            DialogID:0
           }

        $http.post("/bot/getBotDailogFlow", data).then((res) => {
            $scope.loader.list = false;
            $scope.botDailogList = res.data.dataset1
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
            DialogID: item.dialogid,
        }
 
        BotService.deleteDailogResponse(data)
            .then(function (res) {
                donetoast("Record delete successful")
                $scope.getMainListing()
            }, (err) => {
                warningtoast("Unexpected Issue")
            });
        
  }
    $scope.addResponse = function () {
        basicModal($('#AddBotsFlowResponse'), 'open')
        $scope.addBotsFlowResponse = true;
    }
    $scope.refreshBotResponses = function (e) {
       
            if (e && e.reload) {
                $scope.getMainListing()
            }
           $scope.addBotsFlowResponse = false;
        
    }
    $scope.ngOnIt = function () {
        $scope.getMainListing()
    }



    $scope.ngOnIt()
}])

