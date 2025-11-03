

var app = angular.module("Dashboard", ['angular.filter']).config([
    '$compileProvider',
    function ($compileProvider) {
        $compileProvider.aHrefSanitizationWhitelist(/^\s*(https?|tel|ftp|mailto|chrome-extension|intent):/);
    }
]);
app.filter("trust", ['$sce', function ($sce) {
    return function (htmlCode) {
        return $sce.trustAsHtml(htmlCode);
    }
}]);
app.filter('unsafe', function ($sce) {
    return function (val) {
        return $sce.trustAsHtml(val);
    };
});

app.directive('compileHtml', function ($compile) {
    return {
        restrict: 'AE',
        link: function (scope, element, attr) {
            attr.$observe('ngBindHtml', function () {
                if (attr.ngBindHtml) {
                    $compile(element[0].children)(scope);
                }
            })
        }
    };
});
app.controller("DashboardController", function ($scope, $http, $timeout, $filter, $compile, $rootScope, DashboardsFactory) {
    //alert("loaded");
    $(".MobileHTML").hide();
    $scope.html_model = {};
    $scope.parameter_model = {};
    $scope.element_model = {};
    $scope.graph_model = {};
    $scope.PreviewHtml = function () {
        var chkHTML = $(".chkHTML:checked").attr("chkType");
        var html = $scope.html_model[chkHTML.toLowerCase()];
        var result = $compile(html)($scope);
        $("#" + chkHTML).html(result);
    }

    $(document).on("click", "#Desktop_HTML div,#Mobile_HTML div", function () {
        debugger;
        var divid = $(this).attr("id");
        if (divid) {
            $("#Create_Elements").modal("open");
            $scope.insert_update_Graph_Type("Get");
            $scope.Open_Create_Elements_Forms('Add');
            var Layout_ID = $scope.html_model.layout_id;
            if (Layout_ID) {
                insert_update_Layout_Elements("Get", Layout_ID, divid, "0", "", "", "",
                    "", "");
            }
            
            $scope.$apply(function () {
                $scope.element_model.divid = divid;
            });

        }


    });

    $scope.Graph_Detail = [];
    $scope.AddGraphDetails = function () {
        var Column_Name = $scope.graph_detail.column_name;
        var bar_color = $scope.graph_detail.bar_color;
        var bar_title = $scope.graph_detail.bar_title;
        var text_field = $scope.graph_detail.text_field;
        $scope.Graph_Detail.push({ column_name: Column_Name, bar_color: bar_color, bar_title: bar_title, text_field: text_field });
        $scope.graph_detail = {};
    }

    $scope.RemoveGraphDetail = function () {
        var ColumnName = this.x.column_name;
        var ind = $scope.Graph_Detail.findIndex(x => x.column_name == ColumnName);
        if (ind > -1) {
            $scope.Graph_Detail.splice(ind, 1);
        }
    }

    $scope.Parameter_Value_Array = [];
    $scope.AddParameterValue = function () {
        var parameter_value = $scope.graph_detail.parameter_value;
        $scope.Parameter_Value_Array.push({ parameter_value: parameter_value });
        $scope.graph_detail = {};
    }

    $scope.RemoveParmeterValue = function () {
        var parameter_value = this.x.parameter_value;
        var ind = $scope.Parameter_Value_Array.findIndex(x => x.parameter_value == parameter_value);
        if (ind > -1) {
            $scope.Parameter_Value_Array.splice(ind, 1);
        }
    }
    $scope.Open_Create_Layouts_Forms = function (type) {
        if (type == "Add") {
            $scope.html_model = {};
        }
        else if (type == "Delete" || type == "Edit") {
            $scope.html_model = this.x;
            var Desktop_HTML = this.x.desktop_html;
            var result = $compile(Desktop_HTML)($scope);
            $("#Desktop_HTML").html(result);

            var Mobile_HTML = this.x.mobile_html;
            var result = $compile(Mobile_HTML)($scope);
            $("#Mobile_HTML").html(result);

            if (type == "Delete") {
                fnConfirmBoxPopup("Do you want to delete this Layout", "Delete Layout").then((response) => {
                    if (response) {
                        $scope.insert_update_Dashboard_Layout("Delete");
                    }
                });

            }   
        }
    }

    $scope.insert_update_Dashboard_Layout = function (ActionType) {
        var Layout_ID = $scope.html_model.layout_id;
        if (!Layout_ID) {
            Layout_ID = 0;
        }
        var Layout_Name = $scope.html_model.layout_name;
        var DesktopHTML = $scope.html_model.desktop_html;
        var MobileHTML = $scope.html_model.mobile_html;
        DashboardsFactory.insert_update_Dashboard_Layout(ActionType, Layout_ID, Layout_Name, DesktopHTML, MobileHTML).then(function mySuccess(response) {
            var obj = $.parseJSON(response.ActionResult.result[0]);
            if (ActionType == "Insert" || ActionType == "Delete") {
                $scope.html_model = {};
                $scope.Selected_Layout = {};
                if (ActionType == "Insert") {
                    $scope.Selected_Layout.layout_id = obj[0].layout_id;

                    $scope.insert_update_Layout_Elements(obj[0].layout_id, "Insert");
                }
                $("#CreateHTML").modal("close");
                $scope.insert_update_Dashboard_Layout("Get");
            }
            else {
                $scope.LayoutList = obj;
            }

        });
    }
    $scope.insert_update_Dashboard_Layout("Get");

    $scope.Layout_Elements = [];

    $scope.AddLayoutElements = function () {
        
        var DivID = $scope.element_model.divid;
        var Graph_Type_ID = $scope.element_model.graph_type_id;
        var Graph_Properties_Json = $scope.element_model.graph_properties_json;
        var ProcedureName = $scope.element_model.procedurename;
        var parameter_string = $scope.element_model.parameter_string;
        var category_field_name = $scope.element_model.category_field_name;
        var Graph_Detail = $scope.Graph_Detail;
        var Parameter_Value_Array = $scope.Parameter_Value_Array;

        $scope.Layout_Elements.push({
            divid: DivID, Graph_Type_ID: Graph_Type_ID, Graph_Properties_Json: Graph_Properties_Json,
            ProcedureName: ProcedureName, parameter_string: parameter_string, category_field_name: category_field_name,
            Graph_Detail: Graph_Detail, Parameter_Value_Array: Parameter_Value_Array
        });
        $scope.Graph_Detail = [];
        $scope.Parameter_Value_Array = [];
    }
    $scope.insert_update_Layout_Elements = function (Layout_ID,ActionType) {

        $.each($scope.Layout_Elements, function (i) {
            var obj = $scope.Layout_Elements[i];
            var DivID = obj.divid;
            var Graph_Type_ID = obj.Graph_Type_ID;
            var Graph_Properties_Json = obj.Graph_Properties_Json;
            var ProcedureName = obj.ProcedureName;
            var Parameter_String = obj.parameter_string;
            var Category_Field_Name = obj.category_field_name;
            var Graph_Detail = obj.Graph_Detail;
            var Parameter_Value_Array = "";

            $.each(obj.Parameter_Value_Array, function (k) {
                if (!Parameter_Value_Array) {
                    Parameter_Value_Array = obj.Parameter_Value_Array[k].parameter_value;
                }
                else {
                    Parameter_Value_Array = Parameter_Value_Array + "," + obj.Parameter_Value_Array[k].parameter_value;
                }
            });
            
            $.each(Graph_Detail, function (k) {
                if (k == 0) {
                    insert_update_Layout_Element_Columns("Delete", Layout_ID, DivID, "", "", "", "");
                }
                var Column_Name = Graph_Detail[k].column_name;
                var Bar_Color = Graph_Detail[k].bar_color;
                var Bar_Title = Graph_Detail[k].bar_title;
                var Text_Field = Graph_Detail[k].text_field;
                insert_update_Layout_Element_Columns("Insert", Layout_ID, DivID, Column_Name, Bar_Color,
                    Bar_Title, Text_Field);
            });
            insert_update_Layout_Elements(ActionType, Layout_ID, DivID, Graph_Type_ID, Graph_Properties_Json, ProcedureName, Parameter_String,
                Parameter_Value_Array, Category_Field_Name);
        });
        
    }

    function insert_update_Layout_Elements(ActionType, Layout_ID, DivID, Graph_Type_ID, Graph_Properties_Json, ProcedureName, Parameter_String,
        Parameter_Value_Array, Category_Field_Name) {
        $.ajax({
            type: "GET",
            url: "/Dashboards/insert_update_Layout_Elements",
            data: {
                ActionType: ActionType, Layout_ID: Layout_ID, DivID: DivID, Graph_Type_ID: Graph_Type_ID, Graph_Properties_Json: Graph_Properties_Json,
                ProcedureName: ProcedureName, Parameter_String: Parameter_String,
                Parameter_Value_Array: Parameter_Value_Array, Category_Field_Name: Category_Field_Name
            },
            async: false,
            success: function (response) {
                var obj = $.parseJSON(response.ActionResult.result[0]);
                if (ActionType == "Insert" || ActionType == "Delete") {
                    $scope.element_model = {};
                    insert_update_Layout_Elements("Get");
                }
                else {
                    if (DivID) {
                        $scope.element_model = obj[0];
                        setTimeout(function () {
                            $('.updateleads_select').formSelect();
                            M.updateTextFields();
                        }, 1000);
                        var Parameter_Value_Array = obj[0].parameter_value_array.split(",");
                        $scope.Parameter_Value_Array = [];
                        $.each(Parameter_Value_Array, function (i) {
                            $scope.Parameter_Value_Array.push({ parameter_value: Parameter_Value_Array[i] })
                        });
                        insert_update_Layout_Element_Columns("Get", Layout_ID, DivID, "", "", "", "");
                    }
                    else {
                        $scope.LayoutElements = obj;
                    }
                    
                    
                }
            }
        })
    }
    function insert_update_Layout_Element_Columns(ActionType, Layout_ID, DivID, Column_Name, Bar_Color,
        Bar_Title, Text_Field) {
        var result = "";
        $.ajax({
            type: "GET",
            url: "/Dashboards/insert_update_Layout_Element_Columns",
            data: {
                ActionType: ActionType, Layout_ID: Layout_ID, DivID: DivID, Column_Name: Column_Name, Bar_Color: Bar_Color,
                Bar_Title: Bar_Title, Text_Field: Text_Field
            },
            async: false,
            success: function (response) {
                if (ActionType == "Get") {
                    result = $.parseJSON(response.ActionResult.result[0]);
                    $scope.Graph_Detail = result;
                }
            }
        });
        if (ActionType == "Get") {
            return result;
        }
        
    }
    $scope.Open_Single_Layout = function () {
        $scope.Selected_Layout = this.x;
        var Layout_ID = this.x.layout_id;
        insert_update_Layout_Elements("Get", Layout_ID, "", "", "", "", "", "", "");
        //insert_update_Layout_Element_Columns("Get", Layout_ID, "", "", "","", "");
        var result = $compile(this.x.desktop_html)($scope);
        
        $("#DashboardDiv").html(result);
        $("#DynamicDashboard").modal("open");
        setTimeout(function () {
            $.each($scope.LayoutElements, function (i) {
                var obj = $scope.LayoutElements[i];
                var DivID = obj.divid;
                var graph_properties_json = obj.graph_properties_json;
                var Graph_JSON = ConvertJsonString($.parseJSON(graph_properties_json));
                Graph_JSON = $.parseJSON(Graph_JSON);
                //var Graph_JSON = $.parseJSON(obj.graph_properties_json);
                //var jsonObject = JSON.parse(obj.graph_properties_json);
                //var jsonObject = angular.fromJson(obj.graph_properties_json);
                //jsonObject = eval(graph_properties_json);
                var DataSource = exec_Dynamic_Proc(obj.procedurename, obj.parameter_string);
                var LayoutColumns = insert_update_Layout_Element_Columns("Get", Layout_ID, DivID, "", "",
                    "", "");
                var graphs = [];
                if (obj.graph_type == "Column & Bar") {
                    $.each(LayoutColumns, function (k) {

                        var layoutObj = LayoutColumns[k];
                        var json = {
                            "title": layoutObj.bar_title,
                            "fillAlphas": 0.8,
                            "fillColors": layoutObj.bar_color,
                            "labelText": "[[" + layoutObj.bar_title + "]]",
                            "balloonText": layoutObj.text_field,
                            "lineAlpha": 0.3,
                            "type": "column",
                            "color": "#000000",
                            "valueField": layoutObj.column_name
                        }
                        graphs.push(json);


                    });
                    Graph_JSON.dataProvider = DataSource;
                    Graph_JSON.graphs = graphs;
                    Graph_JSON.categoryField = obj.category_field_name;
                    Graph_JSON.valueAxes = [{
                        "axisAlpha": 0,
                        "guides": [{
                            "fillAlpha": 0.1,
                            //"fillColor": "#888888",
                            "lineAlpha": 0,
                            "toValue": 16,
                            "value": 10
                        }],
                        "position": "left",
                        "tickLength": 0,
                        "labelFunction": function (value) {
                            return numDifferentiation(Math.abs(value));
                        },
                        
                    }];
                    Graph_JSON.listeners = [{
                        event: "clickGraphItem",
                        method: function (e) {
                            debugger;
                            var data = e.item.dataContext;
                            var title = e.item.graph.title;

                        }
                    }];
                }
                var chart = AmCharts.makeChart(DivID, Graph_JSON);

            });
        }, 100);
        
        //$scope.insert_update_Graph_Type("Get");
        //$scope.insert_update_Layout_Parameters("Get");
    }

    function ConvertJsonString(string) {
        var result = {};
        $.ajax({
            type: "GET",
            url: "/Dashboards/ConvertJsonString",
            data: { jsonString: string },
            async: false,
            success: function (response) {
                result = response;
            }

        });
        return result;
    }
    function DrawDynamicGraph(Graph_JSON, DataSourcce,DivID,ColumnName,BarColor,BarTitle,TextField) {
        Graph_JSON.dataProvider = DataSourcce;
        var chart = AmCharts.makeChart(DivID, Graph_JSON);
    }
    function exec_Dynamic_Proc(Procedure_Name, ParameterString) {
        var result = [];

        $.ajax({
            type: "GET",
            url: "/Dashboards/exec_Dynamic_Proc",
            data: { Procedure_Name: Procedure_Name, ParameterString: ParameterString },
            async: false,
            success: function (response) {
                result = $.parseJSON(response.ActionResult.result[0]);
            }

        });
        return result;
    }
   
    function developmentStatusOptionWise(resource) {
        //debugger;
        $.each(resource, function (i) {
            resource[i].ev_formatted = numDifferentiation(resource[i].av);
            resource[i].mc_formatted = numDifferentiation(resource[i].mc);
        })

        var chart = AmCharts.makeChart("amchart_div", {
            "type": "serial",
            "theme": "light",
            "depth3D": 0,
            "angle": 10,
            "legend": {
                "align": "center",
                "enabled": true,
                "position": "bottom"
                , "useGraphSettings": true
                , "valueWidth": 90

            },
            "valueAxes": [{
                "axisAlpha": 0,
                "guides": [{
                    "fillAlpha": 0.1,
                    //"fillColor": "#888888",
                    "lineAlpha": 0,
                    "toValue": 16,
                    "value": 10
                }],
                "position": "left",
                "tickLength": 0,
                "labelFunction": function (value) {
                    return numDifferentiation(Math.abs(value));
                },
            }],
            "dataProvider": resource,

            "graphs": [{
                "title": "AV",
                "fillAlphas": 0.8,
                "fillColors": "#118DFF",
                "labelText": "[[ev_formatted]]",
                "balloonText": "Workteam Name <b>[[workteamname]]</b></br> Bookings <b>[[bookingcount]]</b>, AV: <b>[[ev_formatted]]</b> ",
                "lineAlpha": 0.3,
                "type": "column",
                "color": "#000000",
                "valueField": "av"
            },
            {
                "title": "MC",
                "fillAlphas": 0.8,
                "fillColors": "#ED7D31",
                "labelText": "[[mc_formatted]]",
                "balloonText": "Workteam Name <b>[[workteamname]]</b></br> Bookings <b>[[bookingcount]]</b>, MC: <b>[[mc_formatted]]</b> ",
                "lineAlpha": 0.3,
                "type": "column",
                "color": "#000000",
                "valueField": "mc"
            }

            ],
            "categoryField": "workteamname",
            "categoryAxis": {

                "gridPosition": "start",
                "autoGridCount": !1,
                "gridCount": 50,
                "axisAlpha": 0,
                "gridAlpha": 0,
                "labelRotation": 45,
                "position": "bottom",
                "boldLabels": "bold",

            },
            "export": {
                "enabled": true
            },
            "xAxes": [{
                // ...
                "renderer": {
                    "minGridDistance": 30
                }
            }],
            "listeners": [{
                event: "clickGraphItem",
                method: function (e) {
                    debugger;
                    var data = e.item.dataContext;
                    var title = e.item.graph.title;

                }
            }],
            //"rotate": true,
            "fontSize": 10
        });


    }

    function numDifferentiation(value) {
        const val = Math.abs(value)
        if (val >= 100000000000) return `${(value / 10000000).toFixed(2)} Cr`//Kh
        if (val >= 1000000000) return `${(value / 10000000).toFixed(2)} Cr`//ar
        if (val >= 10000000) return `${(value / 10000000).toFixed(2)} Cr`
        if (val >= 100000) return `${(value / 100000).toFixed(2)} L`
        if (val >= 1000) return `${(value / 1000).toFixed(2)} K`
        return value;
    }


    $scope.Open_Create_Parameters_Forms = function (type) {
        if (type == "Add") {
            $scope.parameter_model = {};
        }
        else if (type == "Delete" || type == "Edit") {
            $scope.parameter_model = this.x;
            if (type == "Delete") {
                fnConfirmBoxPopup("Do you want to delete this Parameter", "Delete Parameter").then((response) => {
                    if (response) {
                        $scope.insert_update_Layout_Parameters("Delete");
                    }
                });

            }
        }
    }

    $scope.Open_Create_Elements_Forms = function (type) {
        if (type == "Add") {
            $scope.element_model = {};
        }
        else if (type == "Delete" || type == "Edit") {
            $scope.element_model = this.x;
            if (type == "Delete") {
                fnConfirmBoxPopup("Do you want to delete this Elements", "Delete Elements").then((response) => {
                    if (response) {
                        $scope.insert_update_Layout_Elements("Delete");
                    }
                });

            }
            else {
                $scope.element_model.parameter_id_string = $scope.element_model.parameter_id_string.split(",");
            }
        }
    }


    
    $scope.insert_update_Layout_Parameters = function (ActionType) {
        var Layout_ID = $scope.Selected_Layout.layout_id;
        if (!Layout_ID) {
            Layout_ID = 0;
        }
        var Parameter_Name = $scope.parameter_model.parameter_name;
        var Parameter_ID = $scope.parameter_model.parameter_id;
        DashboardsFactory.insert_update_Layout_Parameters(ActionType, Layout_ID, Parameter_ID, Parameter_Name).then(function mySuccess(response) {
            var obj = $.parseJSON(response.ActionResult.result[0]);
            if (ActionType == "Insert" || ActionType == "Delete") {
                $scope.parameter_model = {};
                $scope.insert_update_Layout_Parameters("Get");
            }
            else {
                $scope.ParameterList = obj;
            }

        });
    }

    $scope.insert_update_Graph_Type = function (ActionType) {
        var Graph_Type_ID = $scope.graph_model.graph_type_id;
        if (!Graph_Type_ID) {
            Graph_Type_ID = 0;
        }
        var Graph_Type = $scope.graph_model.graph_type;
        DashboardsFactory.insert_update_Graph_Type(ActionType, Graph_Type_ID, Graph_Type).then(function mySuccess(response) {
            var obj = $.parseJSON(response.ActionResult.result[0]);
            if (ActionType == "Insert" || ActionType == "Delete") {
                $scope.graph_model = {};
                $scope.insert_update_Graph_Type("Get");
            }
            else {
                $scope.GraphTypeList = obj;
            }

        });
    }

    //$.ajax({
    //    type: "Get",
    //    url: "/workplace/GetSaleBookings",
    //    data: {},
    //    async: false,
    //    success: function (response) {
    //        var data = $.parseJSON(response.ActionResult.result[0]);
    //        developmentStatusOptionWise(data);
    //    }
    //});
});

app.factory('DashboardsFactory', function ($http, $timeout, $q) {
    return {
        insert_update_Dashboard_Layout: function (ActionType, Layout_ID, Layout_Name, DesktopHTML, MobileHTML) {
            var deferred = $q.defer();

            var dataValue = JSON.stringify({
                'ActionType': ActionType, 'Layout_ID': Layout_ID, 'Layout_Name': Layout_Name, 'DesktopHTML': DesktopHTML,
                'MobileHTML': MobileHTML
            });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Dashboard_Layout', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        insert_update_Layout_Parameters: function (ActionType, Layout_ID,Parameter_ID, Parameter_Name) {
            var deferred = $q.defer();

            var dataValue = JSON.stringify({
                'ActionType': ActionType, 'Layout_ID': Layout_ID, 'Parameter_ID': Parameter_ID, 'Parameter_Name': Parameter_Name
            });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Layout_Parameters', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        insert_update_Layout_Elements: function (ActionType, Layout_ID, DivID, Graph_Type_ID, Graph_Properties_Json, ProcedureName, Parameter_String,
            Parameter_Value_Array, Category_Field_Name) {
            var deferred = $q.defer();

            var dataValue = JSON.stringify({
                'ActionType': ActionType, 'Layout_ID': Layout_ID, 'DivID': DivID, 'Graph_Type_ID': Graph_Type_ID, 'Graph_Properties_Json': Graph_Properties_Json,
                'ProcedureName': ProcedureName, 'Parameter_String': Parameter_String, 'Parameter_Value_Array': Parameter_Value_Array, 'Category_Field_Name': Category_Field_Name
            });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Layout_Elements', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },

        insert_update_Layout_Element_Columns: function (ActionType, Layout_ID, DivID, Column_Name, Bar_Color, Bar_Title, Text_Field) {
            var deferred = $q.defer();

            var dataValue = JSON.stringify({
                'ActionType': ActionType, 'Layout_ID': Layout_ID, 'DivID': DivID, 'Column_Name': Column_Name, 'Bar_Color': Bar_Color,
                'Bar_Title': Bar_Title, 'Text_Field': Text_Field
            });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Layout_Element_Columns', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },

        insert_update_Graph_Type: function (ActionType, Graph_Type_ID, Graph_Type) {
            var deferred = $q.defer();

            var dataValue = JSON.stringify({
                'ActionType': ActionType, 'Graph_Type_ID': Graph_Type_ID, 'Graph_Type': Graph_Type
            });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Graph_Type', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
    }
})