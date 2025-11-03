app.controller("companyPolicyController", ['$scope', '$rootScope', '$location', 'reqaction', '$http', 'DataService', function ($scope, $rootScope, $location, reqaction, $http, DataService) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "Policy Documents" });
    $scope.listingLoader = false;
    $scope.listingData = false;
    $scope.getCompanyPolicy = function () {
         
       $scope.listingLoader = true;
           
            const data = {
                CompanyFeedChannelID: compFeedChannelId, //"93997",
                AddressID:0,
                EffectivDate:'',
              }

            $http.post("/workplace/getCompanyPolicy", data).then((res) => {
                $scope.listingLoader = false;
                $scope.listingData = JSON.parse(res.data.ActionResult.result[0]).table

            }, (err) => {
                $scope.listingLoader = false; 
                donetoast("Unexpected Issue 808095")
            });
}
    $scope.deletePolicyConfirm = function (data) {
        confirmtoast("Do you want to delete this record", {dailogType: 'delete' }).then(function (value) {
            if (value == true) {
              $scope.deletePolicy(data)
            }
        })
     }

    $scope.deletePolicy = function (data) {
        statustoast("Record is deleting")
        const payload = {
            CompanyFeedChannelID: data.companyfeedchannelid, //"93997",
            AddressID: data.addressid,
            EffectivDate: data.effectivedate,
            PolicyTitle: data.policytitle
        }
        $http.post("/workplace/deleteCompanyPolicy", payload).then((res) => {
            donetoast("Deleted Successfully")
            $scope.getCompanyPolicy()

        }, (err) => {

            warningtoast("Unexpected Issue 808095")
        });


    }
    $scope.editPolicyDoc = function (data) {
         
        DataService.setData(data)
    }

    $scope.getCompanyPolicy()


}]);