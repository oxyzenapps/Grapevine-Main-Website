app.directive('appSalesNetSettings', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Settings/settings-component.html'
    };
}]);

app.controller("salesNetSettingsCtrl", ['$window', '$rootScope', '$scope', function ($window, $rootScope, $scope) {
    $scope.title = "Settings work"
}])