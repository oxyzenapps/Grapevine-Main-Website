app.directive('appBot', [function () {
    return {
        restrict: 'E',
        templateUrl: '/Bots/bot-component.html'
    };
}]);

app.controller("botCtrl", ['$rootScope', '$scope', 'DataService', 'BotService', function ($rootScope, $scope,DataService, BotService) {

    $scope.activeTab = 1
    $scope.tabChange = function (tabid) {
        $scope.activeTab = tabid
    }
    $scope.ngOnIt = function () {

    }


    $scope.ngOnIt()
}])

