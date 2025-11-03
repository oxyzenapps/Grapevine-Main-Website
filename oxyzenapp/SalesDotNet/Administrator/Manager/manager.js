app.directive('appSalesNetManager', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Manager/manager-component.html'
    };
}]);

app.controller("salesNetManagerCtrl", ['$window', '$rootScope', '$scope', function ($window, $rootScope, $scope) {
    $scope.title ="Manager work"
}])