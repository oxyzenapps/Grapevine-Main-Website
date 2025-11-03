app.directive('appTemplateSubscription', [function () {
    return {
        templateUrl: '/Bots/BotSetting/BotAAB/bot-aab-component.html'
    };
}]);

app.controller("templateSubscriptionCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', '$location', 'DataService', 'BotService', function ($window, $rootScope, $scope, $http, $timeout, $location, DataService, BotService) {
   $scope.receivedData = DataService.getData();
  if ($scope.receivedData && $scope.receivedData.bot_id) {
      $scope.details = $scope.receivedData
      DataService.resetData();
    } else {
      $location.path("/")
      $scope.GoBackActivity()
      return
    }
    $rootScope.Activityfn({ ActivityAction: "open", title: "Template Subscription ", headerBgColorClass: 'blue' });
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
            SubscribedByFeedChannelID: 0,
           }
        BotService.GetTemplateSubscription(data)
            .then(function (res) {
                $scope.loader.list = false;
                $scope.list = res.data.dataset1

            })
            .catch(function (err) {
                $scope.loader.list = false
                console.error("Error fetching template:", err);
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
        statustoast("Deleting...")
        const data = {
            BOTID: item.botid,
            SubscribedByFeedChannelID: item.subscribedbyfeedchannelid,
            BOTTemplateID: item.bottemplateid,
            PageFeedChannelID: item.pagefeedchannelid,
            }
        BotService.DeleteTemplateSubscription(data)
            .then(function (res) {
                donetoast("Record delete successful")
                $scope.getMainListing()

            })
            .catch(function (err) {
                $scope.loader.list = false
                warningtoast("Unexpected Issue 93e")
                console.error("Error fetching template:", err);
            });
       


    }
    
    $scope.ngOnIt = function () {
        $scope.getMainListing()
    }



    $scope.ngOnIt()
}])

