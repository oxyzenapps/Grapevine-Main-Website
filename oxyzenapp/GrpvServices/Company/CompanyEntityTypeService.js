 app.service('CompanyEntityTypeService', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {
     this.Get = function (obj = {}) {
         $rootScope.CompanyEntityTypeList = {}
         $rootScope.CompanyEntityTypeList.Loading = true
         let req = reqaction.httpsreq({ ...obj, url: '/workplace/Bind_CompanyEntityType', stringify: false })
            req.then((res) => {
                $rootScope.CompanyEntityTypeList.Data = res;
                $rootScope.CompanyEntityTypeList.Loading = false
            }, (err) => { warningtoast("Unexpected Error 3456312" + err) });

        }
      
}]);
app.directive("selectCompanyEntityTypeDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            element.html('<select title="Choose Company Entitty Type" class= "browser-default d-none"  onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option value="{{x.company_typeid}}" ng-repeat="x in CompanyEntityTypeList.Data" >{{x.type_desc}}</option >' +
                '</select>')
        }
    }

})
 
 
 