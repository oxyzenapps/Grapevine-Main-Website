app.directive('appSalesNetDashboard', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Dashboard/dashboard-component.html'
    };
}]);

app.controller("salesNetDashboardCtrl", ['$window', '$rootScope', '$scope', function ($window, $rootScope, $scope) {
    $scope.title = "Dashboard work"
}])