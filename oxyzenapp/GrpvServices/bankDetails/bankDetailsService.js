app.service('GrpvBankDetails', ['$rootScope', 'reqaction', function ($rootScope, reqaction) {
    this.Add = function (obj = {}) {
        statustoast("Saving your bank Details...")
        obj.BankPrimaryAccount = (obj.BankPrimaryAccount == true) ? 1 : 0;
        let req = reqaction.httpsreq({ ...obj, url: '/workplace/Save_Applicant_Bank', stringify: false })
        req.then((res) => {
            donetoast("Saved Successfully")
        }, (err) => { warningtoast("Unexpected Error 241546" + err) });

    },
        this.Get = function (obj = {}) {
            $rootScope.BankDetailList = {}
            $rootScope.BankDetailList.Loading = true
            let req = reqaction.httpsreq({ ...obj, url: '/workplace/Get_Applicant_Banks_Details', stringify: false })
        req.then((res) => {
            if (obj.bankfeedchannelid > 0) {
                let resObj = res.table[0]
                $rootScope.BankDetailsObj = {
                    editMode: true,
                    ApplicantName: resObj.accountname,
                    Account_Number: parseInt(resObj.account_no),
                    bank_Ifsc_code: resObj.ifsc_code,
                    BankPrimaryAccount: resObj.primaryaccount,
                    BankAccountOperatingInstructions: resObj.operatinginstructions,
                    BankAccountRouteCode: resObj.bankroutecode,
                    BankAccountSwitftCode: resObj.bankswiftcode,
                    BankAccountBranchCode: resObj.bankbranchcode,
                    Account_Type: resObj.account_type,
                    BankAccountTypeDescription: resObj.bankaccounttypedescription,
                    BankAccountStatus: resObj.bankaccountstatusid,
                    BankAccountStatusDiscription: resObj.bankaccountstatus,
                    BankID: resObj.bankfeedchannelid,
                    bankbranch : resObj.branch,
                    bankname : resObj.bank,
                    
                }

            } else {
                $rootScope.BankDetailList.Data = res.table;
              
            }
            $rootScope.BankDetailList.Loading = false
            }, (err) => { warningtoast("Unexpected Error 75275278" + err) });

        },
        this.Delete = function (obj = {}) {
         //string FeedChannelID,string BankFeedChannelID, string Account_No
        confirmtoast("Do you want to delete <mark class='bold_ex'>" + obj.Account_No +"</mark> Bank Account?", { dailogType: 'delete' }).then((value) => {
            if (value) {
                statustoast("<mark class='bold_ex'>" +obj.Account_No+"</mark>'Deleting Bank Account...")
                let req = reqaction.httpsreq({ ...obj, url: '/workplace/Delete_Banks', stringify: false })
                req.then((res) => {
                    donetoast("Delete  Successfully")
                    this.Get()
                }, (err) => { warningtoast("Unexpected Error 75275278" + err) });
            }
        })

    }
    this.GetIfscCode = function (obj = {}) {
        $rootScope.IfscCodeBankList = {}
        $rootScope.IfscCodeBankList.Loading = true
        // obj  param { BankFeedChannelID, SearchString, LoginFeedChannelID,  PageTypeID,PageCategoryID}
        obj.type = 'AllBanks';
        let req = reqaction.httpsreq({ ...obj, url: '/workplace/Get_All_Banks_IFSC_Code', stringify: false})
        req.then((res) => {
            $rootScope.IfscCodeBankList.Data = res;
            $rootScope.IfscCodeBankList.Loading = false
        },(err) => { warningtoast("Unexpected Error 75275278" + err) });

        }
    this.GetBankStatus = (obj = {}) => {
        $rootScope.BankStatusList = {}
        $rootScope.BankStatusList.Loading = true
        let req = reqaction.httpsreq({ ...obj, url: '/workplace/ode_get_bank_status', stringify: false })
        req.then((res) => {
            $rootScope.BankStatusList.Data = res.table;
            $rootScope.BankStatusList.Loading = false
        }, (err) => { warningtoast("Unexpected Error 85258528" + err) });
    }
}]);
app.directive("selectIfscCodeDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            element.html('<select title="Choose IFSC Code" class= "browser-default d-none" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option value="{{x.bot_id}}" ng-repeat="x in IfscCodeList" >{{x.description}}</option >' +
                '</select>')
        }
    }

})
app.directive("selectBankStatusDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            element.html('<select title="Choose  Bank Status" class= "browser-default d-none" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option value="{{x.bankaccountstatusid}}" ng-repeat="x in BankStatusList.Data" >{{x.bankaccountstatus}}</option >' +
                '</select>')
        }
    }

})
app.directive("selectAccountTypeDirective", () => {
    let event = "'change'";
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            element.html('<select title="Choose Account Type" class= "browser-default d-none" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" > ' +
                '<option value="1">Current</option >' +
                '<option value="2">Overdraft</option >' +
                '<option value="3">Term Loan</option >' +
                '<option value="4">Fixed Deposit</option >' +
                '<option value="5">Savings</option >' +
                '</select>')
        }
    }

})
app.directive('bankDetailsListTemplate', [function () {
    return {
        templateUrl: '/GrpvServices/bankDetails/BankDetailsTemplate.html'
    };
}]);
app.directive('bankDetailsFormTemplate', [function () {
    return {
        templateUrl: '/GrpvServices/bankDetails/BankDetailsFormTemplate.html'
    };
}]);
app.directive('findIfscTemplate', [function () {
    return {
        templateUrl: '/GrpvServices/bankDetails/findIfscTemplate.html'
    };
}]);
app.controller("BankDetailsCtrl", ['$scope', '$rootScope', '$location', 'reqaction', 'GrpvBankDetails', function ($scope, $rootScope, $location, reqaction, GrpvBankDetails) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "Bank Details" });
    GrpvBankDetails.Get();
    $scope.DeleteBankAccount = (obj = {}) => {
        GrpvBankDetails.Delete(obj)
       }

}]);


app.controller("AddEditBankDetailsCtrl", ['$scope', '$rootScope', '$location', 'reqaction', 'GrpvBankDetails', function ($scope, $rootScope, $location, reqaction, GrpvBankDetails) {

    $scope.BankFeedChannelID = $location.hash();

    let ActivityObj = {}
    if ($scope.BankFeedChannelID > 0) {
        ActivityObj.title = "Update Bank Details";
        ActivityObj.GrpvAttendanceHeaderBgStyle = "orange";
        let AccountNumber = $location.search().ac_num
        GrpvBankDetails.Get({ bankfeedchannelid: $scope.BankFeedChannelID, account_no: AccountNumber });
    } else {
        ActivityObj.title = "Add Bank Details"
        $rootScope.BankDetailsObj = {}
    }
    $rootScope.Activityfn({ ActivityAction: "open", ...ActivityObj });
  //$scope.BankDetailsObj = { ifsccode: "" }
    GrpvBankDetails.GetBankStatus();
    $scope.GetBankInfo = (obj = {}) => {
        GrpvBankDetails.GetIfscCode(obj);
    }
    $scope.SaveBankDetails = (obj = {}) => {
        GrpvBankDetails.Add(obj);

    }

}]);
app.controller("findBankIfscCtrl", ['$scope', '$rootScope', '$location', 'reqaction', 'GrpvBankDetails', function ($scope, $rootScope, $location, reqaction, GrpvBankDetails) {
    $rootScope.Activityfn({ ActivityAction: "open", title: "Find IFSC" });
    GrpvBankDetails.GetIfscCode();
    $scope.GetBankInfo = (obj = {}) => {
        GrpvBankDetails.GetIfscCode(obj);
    }
    $scope.IfSCObj = {}
}]);