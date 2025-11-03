app.service('LocationService', ['$rootScope', '$timeout', 'reqaction', function ($rootScope, $timeout,reqaction) {
     this.Search = function (obj = {}) {
        // {SearchString:}
         if ($("#SelectInBox").hasClass("open")) {
             obj.SelectID = "#CityLocalitySelect";
              SelectInWrap($(obj.SelectID), { action: 'refresh' });

         }
         $rootScope.LocationList = {}
         $rootScope.LocationList.Loading = true
         let req = reqaction.httpsreq({ ...obj, url: '/workplace/ode_get_location_search', stringify: false })
            req.then((res) => {
                $rootScope.LocationList.Data = res;
                $rootScope.LocationList.Loading = false
                if ($("#SelectInBox").hasClass("open")) {
                    $timeout(() => {
                        SelectInWrap($(obj.SelectID))
                    }, 1000)
                   
                    }

            }, (err) => { warningtoast("Unexpected Error 5825505" + err) });

        }
      
 }]);
function SearchLocation(String) {
    // angular.injector(['ng', 'grapevineAngularApp']).get("LocationService").Search(Obj);
    if (String.trim().length > 0) {
        angular.element(document.body).injector().get("LocationService").Search({ SearchString: String })
    }
}
app.directive("selectLocalityCityLocationDirective",['LocationService', function (LocationService) {
    let event = "'change'";
   
    
    return {
        compile: function (element, attr) {
            let inpid = "'" + attr.inpid + "'"
            let value = "LocalityID:{{x.LocalityID}},CityID:{{x.CityID}},RegionID:{{x.RegionID}}"
            let DataHtml = "<div>  <div class='grey-text padding5px brds5px mb5px d-inline text-darken-3 grey lighten-3'>{{x.PlaceType}}</div> <div>{{x.PlaceName}} </div> </div>"
            element.html('<select title="Search  City/Locality" class= "browser-default d-none" searchonkeyup="SearchLocation($(this).val())" onchange = "$(' + inpid + ')[0].value = $(this).val();$(' + inpid + ')[0].dispatchEvent(new Event(' + event + '))" id="CityLocalitySelect" > ' +
                '<option html-data="' + DataHtml +'" value="'+value+'" ng-repeat="x in LocationList.Data" ng-if="x.PlaceType==' + String("'LocalityID'") +'" ></option >' +
                '</select>')
        }
    }

}])
 
 
 