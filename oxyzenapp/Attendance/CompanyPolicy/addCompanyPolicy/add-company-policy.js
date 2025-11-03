app.controller("addCompanyPolicyController", ['$scope', '$rootScope', '$location', 'reqaction', '$http', 'DataService', function ($scope, $rootScope, $location, reqaction, $http, DataService) {
    $scope.receivedData = DataService.getData();
    DataService.resetData();
    $scope.edit = $scope.receivedData !=  null ? true : false
    $rootScope.Activityfn({ ActivityAction: "open", title: $scope.edit ? 'Update Policy Documents' : 'Add Policy Documents', GrpvAttendanceHeaderBgStyle:$scope.edit ? 'orange' :'blue'});
    $scope.loader = {
        formLoader:false,
        fileUploader:false
    }

    $scope.companyPolicyDocForm = {
        policyTitle: $scope.edit ? $scope.receivedData.policytitle:'',
        EffectiveDate: $scope.edit ? $scope.receivedData.effectivedate : null,
       
    }
   
    $scope.policyFileUrl = {serverPath:null,url:null};
    $scope.policyDocUpload = function (file) {
        $scope.loader.fileUploader = true
        setTimeout(() => {
            let formdata = new FormData();
            formdata.append("Testing", file);
            let serverUrl = ServerReqforUploadfile({ fileData: formdata, folderpath: "attendance/conpantfeedchannelid/policydocuments/" }).fileUrl
            let path = ServerFolderpath(serverUrl)
            
            $scope.policyFileUrl = { serverPath: path, url: serverUrl, name: path.replaceAll("attendance/conpantfeedchannelid/policydocuments/","").replaceAll("//","") }
            $scope.loader.fileUploader = false
           

        })
       
    }

    $scope.saveCompanyPolicy = function () {
        if ($scope.companyPolicyDocForms.$valid) {
            $scope.loader.formLoader = true;
            const data = {
                CompanyFeedChannelID: $scope.edit ? $scope.receivedData.companyfeedchannelid : compFeedChannelId, //"93997",
                DocumentFileName: $scope.policyFileUrl.serverPath ? $scope.policyFileUrl.serverPath : $scope.receivedData.documentfilename ? $scope.receivedData.documentfilename : '',
                EffectivDate: $scope.companyPolicyDocForm.EffectiveDate,
                AddressID:0,
                PolicyTitle: $scope.companyPolicyDocForm.policyTitle,
          
                  }

            $http.post("/workplace/insertCompanyPolicy", data).then((res) => {
                $scope.loader.formLoader = false;
                this.GoBackActivity()
                donetoast("Company Policy "+ ($scope.edit ? 'update':'save')+ " Succesfully")

            }, (err) => {
                $scope.loader.formLoader = false
                donetoast("Unexpected Issue 808095")
            });

       }
        
    }
   

}]);


