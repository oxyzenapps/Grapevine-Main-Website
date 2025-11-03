app.directive('appSalesNetPost', [function () {
    return {
        templateUrl: '/SalesDotNet/Administrator/Post/post-component.html'
    };
}]);

app.controller("salesNetPostCtrl", ['$window', '$rootScope', '$scope', function ($window, $rootScope, $scope) {
    $scope.title = "Post work"
}])