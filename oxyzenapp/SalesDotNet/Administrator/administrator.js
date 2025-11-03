

app.controller("administratorCtrl", ['$rootScope', '$scope', 'Preference', 'CompanyService', function ($rootScope, $scope, Preference, CompanyService) {

    $rootScope.loginUserCompanyDetails = CompanyService.GetCompanyDetails({ FeedChannelID: Preference.GetAndSet().LastUsedEntityFeedChannelID })[0]

    $rootScope.Activityfn({ ActivityAction: "open", title: "Sales.Net", headerBgColorClass: 'blue' });

    $scope.tabsList = [
        { id: 1, name: "Manager", iconName:'manage_accounts'},
        { id: 2, name: "Dashboard", iconName:'dashboard'},
        { id: 3, name: "Report", iconName:'summarize'},
        { id: 4, name: "Post", iconName:'ballot'},
        { id: 5, name: "Settings", iconName:'settings'},
        ]
    $scope.activeTabId = 1
    $scope.tabsChange = (selectedTabId) => {
        
        $scope.activeTabId = selectedTabId
    }

}]);