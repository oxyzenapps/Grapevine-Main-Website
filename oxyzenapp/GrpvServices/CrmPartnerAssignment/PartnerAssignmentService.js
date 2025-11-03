app.service('PartnerAssignmentService', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {
    this.GetCpCounts = (obj = {}) => {
        $rootScope.CpCountsList = {}
        $rootScope.CpCountsList.Loading = true
        obj.LoginFeedChannelID = 0;
        obj.CPFeedChannelID = 0;
        obj.FromDate = (obj.FromDate == undefined) ? serverTime() : obj.FromDate
        let req = reqaction.httpsreq({ ...obj, ActionType:'Get CP', url:'/OxyzenCRM/crm_insert_channel_partner_assignments', stringify: false })
        req.then((res) => {
            $rootScope.CpCountsList.Data = res
            $rootScope.CpCountsList.Loading = false;
        }, (err) => { warningtoast("Unexpected Error 54682005" + err) });
    }
}]);

