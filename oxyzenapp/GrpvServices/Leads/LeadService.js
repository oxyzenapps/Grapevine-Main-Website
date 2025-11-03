app.service('LeadService', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {
    this.Get = (obj = {}) => {
        $rootScope.LeadList = {}
        $rootScope.LeadList.Loading = true
        let req = reqaction.httpsreq({ ...obj, url: '/OxyzenCRM/GetAllleadschild', stringify: false })
        req.then((res) => {
            $rootScope.LeadList.Data = res
            $rootScope.LeadList.Loading = false;
        }, (err) => { warningtoast("Unexpected Error 6952582" + err) });
    }

}]);

app.directive('leadListDirective', [function () {
    return {
        templateUrl: '/GrpvServices/Leads/LeadListDirective.html'
     };
}]);