app.directive('appAddPoi', [function () {
    return {
        templateUrl: '/Attendance/POI/AddPoi/add-poi-component.html'
    };
}]);

app.controller("addPoiController", ['$scope', '$rootScope', '$location', 'reqaction', '$http', 'DataService', 'LoginUserDetails', '$timeout', function ($scope, $rootScope, $location, reqaction, $http, DataService, LoginUserDetails, $timeout) {
    // $rootScope.Activityfn({ ActivityAction: "open", title: 'Add Pont Of Intent (POI)', GrpvAttendanceHeaderBgStyle: 'blue' });
   
 
        $rootScope.Activityfn({ ActivityAction: "open", title: 'Add Point Of Intent (POI)', GrpvAttendanceHeaderBgStyle: 'blue' });
    var imgPath;
    $scope.takePhoto = function () {

   
    let selfi = GrpvWebCamera({ cameratype: 'user' });
    selfi.then(function (value) {
        if (value.sts == true) {

             GrpvWebCamera({ caction: "close" })
             imgPath = value.url;
            $scope.$apply(function () {
                $scope.capture(imgPath)
            });
            } else if (value.sts == "failed") {
            confirmtoast('<div class="center-align"> <div class="f20px mb10px left-align d-flex alignv"><a href="#!" id="confirmNo" class="box35px circle  point-flex  waves-effect material-icons blue-text">close</a></div> <div class="mb"> <i class="material-icons large mb10px grey-text text-darken-1">no_photography</i> <br> <b> Camera not found. Check camera permission </b>  </div> ' +
                '<ol class="browser-default left-align   paddinglr20px mb20px">' +
                '<li>Go to mobile setting</li>' +
                '<li>Find App permission option</li>' +
                '<li>Select Grapevine App</li>' +
                '<li>Allow  the camera permission</li>' +
                '</ol > <div class="grey-text lighten-5">' + value.error + '</div', { icon: 'none', button: false }).then(function (value) {
                    /*                    <div class=""><a href="#!" class="btn red brds30px waves-effect mr10px" id="confirmNo">Cancel</a> <a href="#!" class="btn blue waves-effect brds30px" id="confirmYes">Check-in</a></div></div >*/
                    if (value == true) {
                        statustoast(msg);
                        AttendenceLogChecker(obj, { fn: 'LogCheckInOutRet', res: obj });
                    }
                })
        }
   
    })
    }

    $scope.capture = function (imgPath) {
        $scope.selfiImgData = imgPath

        $scope.currentLocation = GoogleMap({ type: 'CurrentLocation', ContactID: LoginUserDetails.applicantid })

        console.log($scope.currentLocation)
    }

    $scope.addEmpPOI = function () {
        
        statustoast("POI Saving...")
        
        $scope.saving = true;
      
        setTimeout(() => {
            
            let path = ServerFolderpath(serveruploadfile({ fileData: imgPath }, "Attendancepoi", "self")[0].img);
            let FeedId = GetNewFeedID()
            let ObjectIDGetNewFeedID = GetNewFeedID({ SequenceID: 3 })
            let InsertFeed = InsertFeedObjects({ WebsiteID: 9, FeedChannelID: LoginUserDetails.feedchannelid, FeedID: FeedId, ObjectID: ObjectIDGetNewFeedID, FeedObjectFilePath: path})
             if (InsertFeed) {
           
      

        const data = {
            CompanyFeedChannelID: compFeedChannelId, //"93997",
            ExecutiveFeedChannelID: LoginUserDetails.feedchannelid,
            FeedID: FeedId,
            Lat: $scope.currentLocation.latitude,
            Lng: $scope.currentLocation.longitude,
            Comments: $scope.comments

             
                 }
                 debugger

            $http.post("/empPOI/addEmpPOI", data).then((res) => {
                donetoast("POI  saved successfully.")
            $scope.saving = false;
   
                this.GoBackActivity()
        }, (err) => {
            $scope.saving = false;
            warningtoast("Unexpected Issue 2505")
        });
        } else {
                unexpectedError("2515464")
            }
        }, 1000)
    }

    $scope.takePhoto()

    $scope.retake = function () {
        $scope.takePhoto()
    }



}]);


