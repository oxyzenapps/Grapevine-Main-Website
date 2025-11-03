app.controller("incomeTaxController", ['$scope', '$rootScope', '$location', 'reqaction', '$http', 'DataService', '$timeout', function ($scope, $rootScope, $location, reqaction, $http, DataService, $timeout) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "Payroll Entered Values" });
    $scope.listingLoader = false;
    $scope.listingData = false;
    $scope.filterValues = {
        payrollGroup: '',
        Executive: '',
        payrollComponent:'',
        yearMonth:''
    }


    $scope.getPayrollEnteredValueList = function () {
        
       $scope.listingLoader = true;
           
            const data = {
                CompanyFeedChannelID:  compFeedChannelId, //"93997",
                ExecutiveFeedChannelID: $scope.filterValues.Executive,
                LoginFeedChannelID: '',
                GroupID: $scope.filterValues.payrollGroup,
                PayComponentID: $scope.filterValues.payrollComponent,
                YearMonth: $scope.filterValues.yearMonth
        }
        
        $http.post("/payrollEnteredValues/getPayrollEnteredValue", data).then((res) => {
              
            $scope.listingLoader = false;
            
            $scope.listingData = res.data[0]
            
            }, (err) => {
            $scope.listingLoader = false;
            warningtoast("Unexpected Issue 215200")
            });
}
    $scope.deletePayrollValue = function (data) {
        
        confirmtoast("Do you want to delete this record", { dailogType: 'delete' }).then(function (value) {
            
            if (value == true) {
                $scope.deletePayrollAction(data)
            }
        })
     }

    $scope.deletePayrollAction = function (item) {
        statustoast("Record is deleting")
        
        const payload = {
            CompanyFeedChannelID: item.companyfeedchannelid,  
            ExecutiveFeedChannelID: item.executivefeedchannelid,
            LoginFeedChannelID: item.loginfeedchannelid,
            GroupID: item.groupid,
            PayComponentID: item.paycomponentid,
            YearMonth: item.yearmonth,

        }
         
        $http.post("/payrollEnteredValues/deletePayrollEnteredValue", payload).then((res) => {
            donetoast("Deleted Successfully")
            $scope.getPayrollEnteredValueList()

        }, (err) => {

            warningtoast("Unexpected Issue 808095")
        });


    }
    $scope.editPayrollValues = function (data) {
        
        DataService.setData(data)
    }

    $scope.getPayrollEnteredValueList()

    //--------------------------------------filters
   
    $scope.filters = false;
    $scope.filtersReset = false;
   
    $scope.getPayrollGroupList = function () {
        $scope.filterLoader.payrollGroup = true
        const data = {
            //  CompanyFeedChannelID: $scope.edit ? $scope.receivedData.companyfeedchannelid : compFeedChannelId, //"93997",
        }
        $http.post("/payrollEnteredValues/getPayrollGroupList", data).then((res) => {
            $scope.filterLoader.payrollGroup = false;
            $scope.payrollGroupListing = res.data[0]
        }, (err) => {
            $scope.filterLoader.payrollGroup = false
            donetoast("Unexpected Issue 2434350")
        });

    }
    $scope.getPayrollComponentList = function (GroupID = 0) {

        $scope.filterLoader.payrollComponent = true
        const data = {
            GroupID: GroupID
        }

        $http.post("/payrollEnteredValues/getPayrollComponentList", data).then((res) => {
            $scope.filterLoader.payrollComponent = false;
            $scope.payrollComponentList = res.data[0]
        }, (err) => {
            $scope.filterLoader.payrollComponent = false
            donetoast("Unexpected Issue 3135554")
        });

    }

    $scope.getCompanyEmployees = function () {
        $scope.filterLoader.executive = true

        const data = {
            CompanyFeedChannelID: compFeedChannelId
        }

        $http.post("/workplace/getCompanyEmployees", data).then((res) => {
            $scope.filterLoader.executive = false;
            $scope.companyEmployeesListing = JSON.parse(res.data.ActionResult.result[0]).table
        }, (err) => {
            $scope.filterLoader.executive = false
            warningtoast("Unexpected Issue 24522852")
        });


    }
    $scope.applyFilters = function () {
         
        $scope.filterValues.payrollGroup = $scope.filtersForm.GroupID > 0 ? $scope.filtersForm.GroupID : ''
        $scope.filterValues.Executive = $scope.filtersForm.ExecutiveFeedChannelID > 0 ? $scope.filtersForm.ExecutiveFeedChannelID : ''
        $scope.filterValues.payrollComponent = $scope.filtersForm.PayComponentID > 0 ? $scope.filtersForm.PayComponentID : ''
        $scope.filterValues.yearMonth = $scope.filtersForm.YearMonth.length > 0 ? $scope.filtersForm.YearMonth : ''
        $scope.getPayrollEnteredValueList()

    }
    $scope.clearFilters = function () {
        $scope.filtersReset = true;
        $scope.filterFormFn()
        $timeout(function () { $scope.filtersReset = false; },100)
       
        
    }

    $scope.filterFormFn = function () {

        $scope.filtersForm = {
            GroupID: null,
            ExecutiveFeedChannelID: null,
            PayComponentID: null,
            YearMonth: '',
        }
    }
    $scope.filtersFnLoad = function () {
        $scope.filterLoader = {
            executive: false,
            payrollGroup: false,
            payrollComponent: false,
        }
        $scope.filterFormFn()
        $scope.getPayrollGroupList()
        $scope.getCompanyEmployees()
        $scope.getPayrollComponentList()
        

    }
   
    $scope.filterPopUp = function () {
        $scope.filters = true;
        $timeout(function () {
            basicModal($("#filters"), "open")
            $scope.filtersFnLoad();}, 100)
       
    }

}]);