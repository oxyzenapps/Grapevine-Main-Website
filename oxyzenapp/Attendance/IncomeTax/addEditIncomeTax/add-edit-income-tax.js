app.controller("addEditIncomeTaxController", ['$scope', '$rootScope', '$location', 'reqaction', '$http', 'DataService', 'LoginUserDetails', '$timeout', function ($scope, $rootScope, $location, reqaction, $http, DataService, LoginUserDetails, $timeout) {
    $scope.receivedData = DataService.getData();
    DataService.resetData();
    $scope.edit = $scope.receivedData != null ? true : false
     
    $rootScope.Activityfn({ ActivityAction: "open", title: $scope.edit ? 'Edit Payroll Values' : 'Add Payroll Values', GrpvAttendanceHeaderBgStyle:$scope.edit ? 'orange' :'blue'});
    $scope.loader = {
        payrollGroup:false,
        payrollComponent:false,
        currency:false,
        saving:false
    }
    $scope.payrollValuesForm = {}
    $scope.payrollValuesFormGroup = function () { 
        let formData = {
        CompanyFeedChannelID: $scope.edit ? $scope.receivedData.companyfeedchannelid : compFeedChannelId,
        ExecutiveFeedChannelID: $scope.edit ? $scope.receivedData.executivefeedchannelid:'',
        LoginFeedChannelID: $scope.edit ? $scope.receivedData.loginfeedchannelid : LoginUserDetails.LoginFeedChannelID,
        GroupID: $scope.edit ? $scope.receivedData.groupid:'',
        PayComponentID: $scope.edit ? $scope.receivedData.paycomponentid:'',
        YearMonth: $scope.edit ? $scope.receivedData.yearmonth:'',
        Currency: $scope.edit ? $scope.receivedData.currency:'',
        GroupValue: $scope.edit ? $scope.receivedData.groupvalue:'',
        Value: $scope.edit ? $scope.receivedData.value:'',
        }
        $scope.payrollValuesForm = angular.copy(formData);
    }
   
  

    $scope.savePayrollEnteredValue = function () {
        
        if ($scope.addEditPayrollValuesForm.$valid) {
            $scope.loader.saving = true;
            const data = {
                CompanyFeedChannelID: $scope.edit ? $scope.receivedData.companyfeedchannelid : compFeedChannelId, //"93997",
                ExecutiveFeedChannelID: $scope.payrollValuesForm.ExecutiveFeedChannelID,
                LoginFeedChannelID: LoginUserDetails.LoginFeedChannelID,
                GroupID: $scope.payrollValuesForm.GroupID,
                PayComponentID: $scope.payrollValuesForm.PayComponentID,
                YearMonth: $scope.payrollValuesForm.YearMonth,
                Currency: $scope.payrollValuesForm.Currency, // currencyid
                GroupValue: $scope.payrollValuesForm.GroupValue,
                Value: $scope.payrollValuesForm.Value,
            }
            $http.post("/payrollEnteredValues/savePayrollEnteredValue", { data: JSON.stringify(data) }).then((res) => {
                $scope.loader.saving = false;
                this.GoBackActivity()
                donetoast("Payroll Values " + ($scope.edit ? 'update' : 'save') + " Succesfully")

            }, (err) => {
                $scope.loader.saving = false
                warningtoast("Unexpected Issue 95558")
            });

        } else {

            angular.forEach($scope.addEditPayrollValuesForm.$error, function (fields) {
                angular.forEach(fields, function (field) {
                    field.$setTouched();
                });
            });
        }
        
    }

   
    $scope.dropdownListing = function () {
        $scope.getCurrencyList();
        $scope.getPayrollGroupList();
        $scope.getCompanyEmployees()
    }
    $scope.getPayrollGroupList = function () {
        $scope.loader.payrollGroup = true
        const data = {
          //  CompanyFeedChannelID: $scope.edit ? $scope.receivedData.companyfeedchannelid : compFeedChannelId, //"93997",
           }
        $http.post("/payrollEnteredValues/getPayrollGroupList", data).then((res) => {
            $scope.loader.payrollGroup = false;
            $scope.payrollGroupListing = res.data[0]
         }, (err) => {
            $scope.loader.payrollGroup = false
            donetoast("Unexpected Issue 2434350")
        });

    }
    $scope.getPayrollComponentList = function (GroupID = 0) {
         
        $scope.loader.payrollComponent = true
        const data = {
            GroupID: GroupID
        }
         
        $http.post("/payrollEnteredValues/getPayrollComponentList", data).then((res) => {
            $scope.loader.payrollComponent = false;
            $scope.payrollComponentList = res.data[0]  
        }, (err) => {
            $scope.loader.payrollComponent = false
            donetoast("Unexpected Issue 3135554")
        });

    }
    $scope.getCompanyEmployees = function () {
        $scope.loader.executive = true
           
        const data = {
            CompanyFeedChannelID: compFeedChannelId
        }
         
        $http.post("/workplace/getCompanyEmployees", data).then((res) => {
            $scope.loader.executive = false;
            $scope.companyEmployeesListing = JSON.parse(res.data.ActionResult.result[0]).table
        }, (err) => {
            $scope.loader.executive = false
            warningtoast("Unexpected Issue 252411044")
        });


    }

    $scope.getCurrencyList = function () {
        $scope.loader.currency = true
        $scope.currencylist = CurrencyList();
        $scope.loader.currency = false
    }
    if ($scope.edit) {
        $scope.payrollValuesFormGroup()
        $scope.getPayrollComponentList($scope.payrollValuesForm.GroupID)
      $timeout(function () {
          selectInBoxSet($("#ExecutiveFeedChannelID"))
          selectInBoxSet($("#GroupID"))
          selectInBoxSet($("#PayComponentID"))
          selectInBoxSet($("#Currency"))
            selectInBoxSet($("#test"))
            selectInBoxSet($("#test"))
          selectInBoxSet($("#test"))
          M.updateTextFields();
      },1000)
    }
   
    $scope.dropdownListing();


}]);


