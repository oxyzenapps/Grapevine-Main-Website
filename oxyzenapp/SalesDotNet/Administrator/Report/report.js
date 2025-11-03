app.directive('appSalesNetReport', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Report/report-component.html'
    };
}]);

app.controller("salesNetReportCtrl", ['$window', '$rootScope', '$scope', function ($window, $rootScope, $scope) {
    $scope.title = "Report work"
}])