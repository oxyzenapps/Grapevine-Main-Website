 app.service('TaxService', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {
     this.GetStatus = function (obj = {}) {
         $rootScope.TaxStausList = {}
         $rootScope.TaxStausList.Loading = true
         let req = reqaction.httpsreq({ ...obj, url: '/workplace/Bind_CompanyTaxStatusID', stringify: false })
            req.then((res) => {
                $rootScope.TaxStausList.Data = res;
                $rootScope.TaxStausList.Loading = false
            }, (err) => { warningtoast("Unexpected Error 75275278" + err) });

        }
      
}]);
app.directive("selectTaxStatusDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            element.html('<select title="Choose Tax Status" class= "browser-default d-none" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option value="{{x.taxstatusid}}" ng-repeat="x in TaxStausList.Data" >{{x.taxstatusdescription}}</option >' +
                '</select>')
        }
    }

})
 
 
 