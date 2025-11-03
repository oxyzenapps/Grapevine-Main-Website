app.directive('appAddUAB', [function () {
    return {
        templateUrl: '/Bots/BotAAB/AddUAB/add-uab-component.html'
    };
}]);

app.controller("addUABCtrl", ['$window', '$rootScope', '$scope', '$http', '$timeout', '$location', 'LoginUserDetails', 'DataService', 'CompanyService', 'Preference', 'CommonService', 'BotService', function ($window, $rootScope, $scope, $http, $timeout, $location, LoginUserDetails, DataService, CompanyService, Preference, CommonService ,BotService) {
    $scope.edit = false
    $scope.receivedData = DataService.getData();
    if ($scope.receivedData && $scope.receivedData.bot_id) {
        $scope.details = $scope.receivedData
         
        $scope.edit = $scope.details.edit ?  true : false
        DataService.resetData();
    } else {
        $location.path("/")
    }
   $rootScope.Activityfn({ ActivityAction: "open", title:$scope.edit ? "Update UAB":"Add UAB", headerBgColorClass: $scope.edit ? 'orange':'blue' });
   $scope.setDataInService = function () {
        DataService.setData($scope.details);
    }
    $scope.loader = {
        applicationList: false,
        pageList: false,
        pageTypeList: false,
        pageCategoryList: false,
   }

    let addFormFields = {
        BOTID: $scope.details.bot_id,//$scope.receivedData.botid,
        ApplicationID: $scope.edit ? null: null,
        UABEntityFeedChannelID: null,
        UABPageFeedChannelID: null,
        UABPageTypeID: null,
        UABPageFeedChannelCategoryID: null,
        
       
        }
    

    $scope.addFormInit = function () {
        $scope.addForm = angular.copy(addFormFields);
    }
   
    $scope.save = function () {


        if ($scope.FormGroup.$valid) {

            let stsMsg =  "UAB  is saving..."
            let stsSuccessMsg =  "UAB  is saved successfully"
           /* if ($scope.channelForm.SCMSChannelID > 0) {
                stsMsg = "Channel partner is updating..."
                stsSuccessMsg = "Channel partner update successfully"
            }*/
            statustoast(stsMsg)
          
            const data = $scope.addForm
             debugger
            BotService.AddUAB(data)
                .then(function (res) {
                    donetoast(stsSuccessMsg)
                    $scope.setDataInService()
                    $scope.GoBackActivity()
                }, (err) => {
                    warningtoast("Unexpected Issue")
                });

        } else {

            angular.forEach($scope.FormGroup.$error, function (fields) {
                angular.forEach(fields, function (field) {
                    field.$setTouched();
                });
            });
        }


    }
  

    $scope.getApplication = function () {
     
        $scope.loader.applicationList = true
         
        const data = {
            ActionType: 'Get',
            EntityFeedChannelID: 0,
            FeedChannelID: LoginUserDetails.LoginFeedChannelID,
            loginID: LoginUserDetails.LoginFeedChannelID,
            LoginFeedChannelID: LoginUserDetails.LoginFeedChannelID,
        }
        BotService.crmInsertFeedApplication(data)
            .then(function (res) {
                $scope.loader.applicationList = false
                $scope.applicationList = JSON.parse(res.data.ActionResult.result[0])

            })
            .catch(function (err) {
                $scope.loader.applicationList = false
                console.error("Error fetching template:", err);
            });
    }
    $scope.getPageList = function (obj = {}) {
        $scope.loader.pageList = true
        let selectID = $('#page')
        const data = {
            ParticipantTypeID : 15,
            PageNo: selectID.attr('pagecount') ? selectID.attr('pagecount') : 1,
            PageSize: '10',
            SearchString:  $("#SelectInBoxSearchInp").length > 0 ? $("#SelectInBoxSearchInp").val() : ''
        }
        if (data.SearchString.trim(" ").length > 0) {
            SelectInWrap(selectID, { action: 'refresh' });
            $scope.pageList = []
            }
      //  SelectInWrap(selectID, { action: 'refresh' });
        CommonService.searchGrapvine(data)
            .then(function (res) {
                $scope.loader.pageList = false
                let resData = JSON.parse(res.data.ActionResult.result[0]).table
                if (data.PageNo > 1 || data.SearchString.trim(" ").length > 0) {
                    $scope.pageList = $scope.pageList.concat(resData)
                    SelectInWrap(selectID, { action: 'pagination', pagination: true });
                  
                 } else {
                    $scope.pageList = resData
                }
              
                SelectInWrap(selectID, { listUpdate: true });
                
               

            })
            .catch(function (err) {
                $scope.loader.pageList = false
                console.error("Error fetching template:", err);
            });
    }
    $scope.getPageTypeList = function () {

        $scope.loader.pageTypeList = true

        const data = {}
         
        CommonService.pageType(data)
            .then(function (res) {
                
                $scope.loader.pageTypeList = false
                $scope.pageTypeList = res.data

            })
            .catch(function (err) {
                $scope.loader.pageTypeList = false
                console.error("Error fetching template:", err);
            });
    }
    $scope.getPageCategoryList = function (FeedChannelPageTypeID) {

        $scope.loader.pageCategoryList = true

        const data = {
            FeedChannelPageTypeID: FeedChannelPageTypeID
        }
         
        CommonService.pageCategory(data)
            .then(function (res) {
                $scope.addForm.UABPageFeedChannelCategoryID = null
                $scope.loader.pageCategoryList = false
                $scope.pageCategoryList = res.data

            })
            .catch(function (err) {
                $scope.loader.pageCategoryList = false
                console.error("Error fetching template:", err);
            });
    }
    $scope.getAllBusinessList = function (obj = {}) {
        $scope.loader.allBusinessList = true
        let selectID = $('#allBusinessList')
        const data = {
            EntityFeedChannelID: 0,
            PageNo: selectID.attr('pagecount') ? selectID.attr('pagecount') : 1,
            PageSize: '10',
            SearchString: $("#SelectInBoxSearchInp").length > 0 ? $("#SelectInBoxSearchInp").val() : ''
        }
        if (data.SearchString.trim(" ").length > 0) {
            SelectInWrap(selectID, { action: 'refresh' });
            $scope.allBusinessList = []
        }
        //  SelectInWrap(selectID, { action: 'refresh' });
        CommonService.getAllBusiness(data)
            .then(function (res) {
                $scope.loader.allBusinessList = false
                debugger
                let resData = res.data._List_EntityList
                if (data.PageNo > 1 || data.SearchString.trim(" ").length > 0) {
                    $scope.allBusinessList = $scope.allBusinessList.concat(resData)
                    SelectInWrap(selectID, { action: 'pagination', pagination: true });

                } else {
                    $scope.allBusinessList = resData
                }

                SelectInWrap(selectID, { listUpdate: true });



            })
            .catch(function (err) {
                $scope.loader.allBusinessList = false
                console.error("Error fetching template:", err);
            });
    }
    $scope.dropdownList = function () {
       $scope.getPageList()
        $scope.getPageTypeList()
        $scope.getAllBusinessList()
        $scope.getApplication()
    }
  $scope.ngOnIt = function () {
         
        $scope.addFormInit()
      $scope.dropdownList()
     }
    $scope.ngOnIt()
}])