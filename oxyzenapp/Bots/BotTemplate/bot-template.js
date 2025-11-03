app.directive('appBotTemplate', [function () {
    return {
        templateUrl: '/Bots/BotTemplate/bot-template-component.html'
    };
}]);

app.controller("botTemplateCtrl", ['$scope', '$rootScope', '$location', 'DataService', function ($scope, $rootScope, $location, DataService) {
   $scope.receivedData = DataService.getData();
  if ($scope.receivedData && $scope.receivedData.bot_id) {
      $scope.details = $scope.receivedData
      DataService.resetData();
    } else {
      $location.path("/")
      $scope.GoBackActivity()
      return
    }
    $rootScope.Activityfn({ ActivityAction: "open", title: "Template ", headerBgColorClass: 'blue' });
   
    $scope.setDataInService = function () {
        DataService.setData($scope.details);
    }
 $scope.ngOnIt = function () {
        
    }



    $scope.ngOnIt()
}])

