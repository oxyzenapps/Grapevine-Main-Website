app.directive('appBotSettng', [function () {
    return {
        templateUrl: '/Bots/BotSetting/bot-setting-component.html'
    };
}]);

app.controller("botSettingCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', '$location', 'DataService', function ($window, $rootScope, $scope, $http, $timeout, $location, DataService) {
   $scope.receivedData = DataService.getData();
  if ($scope.receivedData && $scope.receivedData.bot_id) {
      $scope.details = $scope.receivedData
      DataService.resetData();
    } else {
      $location.path("/")
      $scope.GoBackActivity()
      return
    }
    $rootScope.Activityfn({ ActivityAction: "open", title: "Setting ", headerBgColorClass: 'blue' });
   
    $scope.setDataInService = function () {
        DataService.setData($scope.details);
    }
 $scope.ngOnIt = function () {
        
    }



    $scope.ngOnIt()
}])

