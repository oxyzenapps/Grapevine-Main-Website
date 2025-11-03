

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
app.controller("DashboardController", function ($scope, $http, $timeout, $filter, $compile, $rootScope, DashboardsFactory,$q) {
    //alert("loaded");
    $("#Create_Parameter").modal({
        onOpenEnd: function (modal) {
            // This code will run every time the modal finishes opening
            $(modal).find('select').formSelect();
            M.updateTextFields();
        }
    });

    $(".MobileHTML").hide();
    $scope.html_model = {};
    $scope.parameter_model = {};
    $scope.element_model = {};
    $scope.graph_model = {};
    $scope.parameter_type_model = {};
    $scope.ParameterList = [];
    $scope.dashboard_model = {};
    $scope.child_layout = {};
    $scope.LogUserDetail = { ContactID: "", AgencyID: "", DevelperID: "", EntityFeedChannelID: "", LoginFeedChannelID: "" };
    $scope.dynamic_table = {};
    var d = new Date();
    var year = d.getFullYear();
    var month = String(d.getMonth() + 1).padStart(2, '0');
    var day = String(d.getDate()).padStart(2, '0');
    var current_date = year + month + day;

    function LoginUserDetails() {
        $.ajax({
            type: "GET",
            url: "/OxyzenCRM/GetLoginUserDetail",
            data: {},
            async: false,
            success: function (response) {
                if (response.ContactID == "" || response.ContactID == undefined || response.ContactID == null) {
                    setTimeout(function () {
                        $("#Model_Welcome").modal("open");
                        $(".toast").remove();
                    }, 100);
                    $(".LoginClose").addClass("hide");
                }
                else {
                    $scope.LogUserDetail.ContactID = response.ContactID;
                    $scope.LogUserDetail.EntityFeedChannelID = response.EntityFeedChannelID;
                    $scope.LogUserDetail.LoginFeedChannelID = response.LoginFeedChannelID;
                    if (response.EntityTypeID == "2") {
                        $scope.LogUserDetail.AgencyID = response.EntityID;
                    }
                    else if (response.EntityTypeID == "1") {
                        $scope.LogUserDetail.DevelperID = response.EntityID;
                    }
                    if (response._ListLoginInfo.length > 0) {
                        $scope.LogUserDetail.LoginName = response._ListLoginInfo[0].name;
                        $scope.LogUserDetail.LoginLogo = response._ListLoginInfo[0].image;
                        $scope.LogUserDetail.LoginMobile = response._ListLoginInfo[0].mobile;
                    }
                    
                }
            }
        })
    }
    LoginUserDetails();

    $scope.PreviewHtml = function () {
        debugger;
        // Get which tab is active ("Desktop_HTML" or "Mobile_HTML")
        var chkHTML = $(".chkHTML:checked").attr("chkType");
        if (!chkHTML) {
            M.toast({ html: "Please select Desktop or Mobile tab first." });
            return;
        }
        // Get the correct property: 'desktop_html' or 'mobile_html'
        var htmlKey = chkHTML.toLowerCase().replace('_html', '') + '_html'; // "desktop_html" or "mobile_html"
        var html = $scope.html_model[htmlKey] || '';
        var result = $compile(html)($scope);

        $("#" + chkHTML).html(result);
    };



    $scope.activeHtmlType = 'desktop'; // update on tab change as before

    $scope.divBuilder = {
        mode: 'desktop',
        modeLabel: 'Desktop',
        currentRow: 0,
        colInput: null,
        columns: [],
        preview: "",
        fullHtml: "",
        finished: false,

        reset: function (mode) {
            this.mode = mode || 'desktop';
            this.modeLabel = (this.mode === 'mobile') ? 'Mobile' : 'Desktop';
            this.currentRow = 0;
            this.colInput = null;
            this.columns = [];
            this.preview = "";
            this.fullHtml = "";
            this.finished = false;
            $scope.$applyAsync();
        },

        addRow: function () {
            if (!this.colInput || this.colInput < 1) {
                M.toast({ html: "Enter valid column count" });
                return;
            }
            this.columns.push(this.colInput);
            this.colInput = null;
            this.currentRow++;
            this.generatePreview();
            $scope.$applyAsync();
        },

        finish: function () {
            this.finished = true;
            this.generateFullHtml();
            $scope.$applyAsync();
        },

        // Build only the <body> layout for preview
        generatePreview: function () {
            let html = '';
            for (let i = 0; i < this.columns.length; i++) {
                html += '<div style="display:flex;gap:10px;margin-bottom:30px;">';
                for (let j = 0; j < this.columns[i]; j++) {
                    html += `<div id="div${i + 1}${j + 1}" style="border:1px solid #90caf9;padding:90px;flex:1;text-align:center;background:#e3f2fd;">
          Div${i + 1}${j + 1}
        </div>`;
                }
                html += '</div>\n';
            }
            this.preview = html;
        },

        // Build the full HTML document for copying/saving
        generateFullHtml: function () {
            let bodyHtml = '';
            for (let i = 0; i < this.columns.length; i++) {
                bodyHtml += '<div style="display:flex;gap:10px;margin-bottom:150px;">';
                for (let j = 0; j < this.columns[i]; j++) {
                    bodyHtml += `<div id="div${i + 1}${j + 1}" style="border:1px solid #90caf9;padding:90px;flex:1;text-align:center;background:#e3f2fd;">
          Div${i + 1}${j + 1}
        </div>`;
                }
                bodyHtml += '</div>\n';
            }
            this.fullHtml = `<!DOCTYPE html>
                <html>
                <head>
                  <meta name="viewport" content="width=device-width, initial-scale=1">
                  <title>Dynamic Div Layout</title>
                  <style>
                    body { font-family: Arial, sans-serif; margin:16px;}
                    /* Custom styling can go here */
                  </style>
                </head>
                <body>
                ${bodyHtml}
                </body>
                </html>`;
        },

        // Save to model (insert into textarea for current mode)
        saveDivLayout: function () {
            if (this.mode === 'desktop') {
                $scope.html_model.desktop_html = this.fullHtml;
            } else {
                $scope.html_model.mobile_html = this.fullHtml;
            }
            $('#dynamicDivBuilderModal').modal('close');
            $scope.$applyAsync();
        }
    };

    $scope.openDivBuilder = function () {
        // Find which radio is selected (Desktop/Mobile)
        var checked = document.querySelector("input[name='HTMLTab']:checked");
        var htmlType = 'desktop'; // Default

        if (checked) {
            var type = checked.getAttribute("chkType"); // Will be "Desktop_HTML" or "Mobile_HTML"
            // Normalize to 'desktop' or 'mobile'
            htmlType = (type && type.toLowerCase().indexOf('mobile') !== -1) ? 'mobile' : 'desktop';
        }

        $scope.activeHtmlType = htmlType; // Set for builder

        $scope.divBuilder.reset(htmlType);
        setTimeout(function () {
            $('#dynamicDivBuilderModal').modal('open');
        }, 50);
    };


    $scope.closeDivBuilder = function () {
        $('#dynamicDivBuilderModal').modal('close');
    };



    $(document).on("click", "#Desktop_HTML div[divType='Parameters'] input,#Mobile_HTML div[divType='Parameters'] input,#Desktop_HTML div[divType='Parameters'] select,#Mobile_HTML div[divType='Parameters'] select", function () {
        debugger;
        $scope.parameter_model = {};
        var DivID = $(this).closest("[divType='Parameters']").attr("id");
        var ParameterID = $(this).attr("name");
        if (!ParameterID) {
            ParameterID = $(this).parent().find("select").attr("name");
        }
        var Type = $(this).attr("type");
        var Parameter_Name = $(this).closest("[divType='Parameters']").find("label").text();

        //$("#Create_Layout_Parameter").modal("open");
        $("#Create_Parameter").modal("open");

        $scope.$apply(function () {

            $scope.parameter_model.divid = DivID;
            $scope.parameter_model.parameter_id = ParameterID;
            $scope.parameter_model.parameter_name = Parameter_Name;
            
            if (Type == "text") {
                Type = "String";
            }
            else if (Type == "date") {
                Type = "Date";
            }
            else if ($(this).prop('tagName') == "SELECT") {
                Type = "String Options";
            }
            var ind = $scope.Parameter_Types.findIndex(x => x.parameter_type == Type);
            if (ind > -1) {
                $scope.parameter_model.parameter_type_id = $scope.Parameter_Types[ind].parameter_type_id.toString();
            }
            ind = $scope.ParameterList.findIndex(x => x.divid == DivID && x.layoutid == $scope.html_model.layout_id && x.parameterid == ParameterID);
            if (ind > -1) {
                $scope.parameter_model.option_string = $scope.ParameterList[ind].option_string;
                $scope.parameter_model.procedure_name_for_dynamic_options = $scope.ParameterList[ind].procedure_name_for_dynamic_options;
                $scope.parameter_model.parameter_string = $scope.ParameterList[ind].parameter_string;
                $scope.parameter_model.parameter_type_id = $scope.ParameterList[ind].parameter_type_id.toString();
                $scope.parameter_model.default_value = $scope.ParameterList[ind].default_value;
                $scope.parameter_model.parameter_type = $scope.ParameterList[ind].parameter_type;
            }
        });

    });

    $(document).on("click", "#Desktop_HTML div[divType!='Parameters'],#Mobile_HTML div[divType!='Parameters']", function () {
        debugger;
        var divid = $(this).attr("id");
        var divType = $(this).attr("divType");
        if (!$scope.dynamic_table) $scope.dynamic_table = {};

        if (divid && !divType) {
            $("#Create_Elements").modal("open");
            $scope.insert_update_Graph_Type("Get");
            $scope.Open_Create_Elements_Forms('Add');
            var Layout_ID = $scope.html_model.layout_id;
            var Dashboard_ID = $scope.Selected_Dashboard.dashboard_id;
            if (Layout_ID) {
                insert_update_Layout_Elements("Get", Layout_ID, divid, "0", "", "", "",
                    "", "", Dashboard_ID);
            }

            $scope.$apply(function () {
                if (!$scope.element_model) {
                    $scope.element_model = {};
                }
                $scope.element_model.divid = divid;
                $scope.dynamic_table.divid = divid;
                $scope.insert_update_Dashboard_Dynamic_Table_Style("Get", Layout_ID)
            });

        }
        else {

        }

    });

    // Add this function to a global script file like workplace_js.js

    function fnConfirmBoxPopup(message, title) {
        // Return a promise
        return new Promise((resolve, reject) => {
            // Remove any existing confirmation modals to prevent duplicates
            $('#confirmationModal').remove();

            // Create the modal HTML
            const modalHTML = `
            <div id="confirmationModal" class="modal">
                <div class="modal-content">
                    <h4>${title || 'Confirmation'}</h4>
                    <p>${message}</p>
                </div>
                <div class="modal-footer">
                    <a href="#!" class="modal-close waves-effect waves-green btn-flat" id="confirmBtn_Yes">Yes</a>
                    <a href="#!" class="modal-close waves-effect waves-red btn-flat" id="confirmBtn_No">No</a>
                </div>
            </div>
        `;

            // Append the modal to the body
            $('body').append(modalHTML);

            // Initialize the modal with Materialize
            const modalInstance = M.Modal.init(document.querySelector('#confirmationModal'), {
                dismissible: false // User must click a button
            });

            // Set up event listeners for the buttons
            document.querySelector('#confirmBtn_Yes').addEventListener('click', () => {
                resolve(true); // Resolve the promise with 'true' when user clicks "Yes"
            });

            document.querySelector('#confirmBtn_No').addEventListener('click', () => {
                resolve(false); // Resolve the promise with 'false' when user clicks "No"
            });

            // Open the modal
            modalInstance.open();
        });
    }

    $scope.Open_Create_Parameters_Forms = function (type, param) {
        if (type === 'Edit' && param) {
            // Clone the parameter object to avoid two-way binding issues
            $scope.parameter_model = angular.copy(param);
            $scope.parameter_model.parameter_name = param.parametername;
            $scope.parameter_model.parameter_id = param.parameterid;
        } else {
            $scope.parameter_model = {};
        }
        // Open the modal
        $('#Create_Parameter').modal('open');
        // Re-initialize Materialize selects and text fields
        setTimeout(function () {
            $('#Create_Parameter select').formSelect();
            M.updateTextFields();
        }, 100);
    };

    $scope.Graph_Detail = [];
    $scope.AddGraphDetails = function () {
        var Column_Name = $scope.graph_detail.column_name;
        var bar_color = $scope.graph_detail.bar_color;
        var bar_title = $scope.graph_detail.bar_title;
        var text_field = $scope.graph_detail.text_field;
        var Column_Style = $scope.graph_detail.column_style;
        $scope.Graph_Detail.push({ column_name: Column_Name, bar_color: bar_color, bar_title: bar_title, text_field: text_field, column_style: Column_Style });
        $scope.graph_detail = {};
    }

    $scope.RemoveGraphDetail = function () {
        var ColumnName = this.x.column_name;
        var ind = $scope.Graph_Detail.findIndex(x => x.column_name == ColumnName);
        if (ind > -1) {
            $scope.Graph_Detail.splice(ind, 1);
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
            var Dashboard_ID = 0;
            if (type == "Delete") {
                fnConfirmBoxPopup("Do you want to delete this Layout", "Delete Layout").then((response) => {
                    if (response) {
                        $scope.insert_update_Dashboard_Layout("Delete");
                    }
                });

            }
            else {
                insert_update_Layout_Parameters("Get", $scope.html_model.layout_id, "", "", "", "", "", "", "","", Dashboard_ID,"");
                $scope.insert_update_Parameter_Types('Get');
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
        var LoginFeedChannelID = $scope.LogUserDetail.LoginFeedChannelID;

        var EntityFeedChannelID = $scope.LogUserDetail.EntityFeedChannelID;
        var Dashboard_ID = $scope.Selected_Dashboard.dashboard_id;
        
        DashboardsFactory.insert_update_Dashboard_Layout(ActionType, Layout_ID, Layout_Name, DesktopHTML, MobileHTML,
            LoginFeedChannelID, EntityFeedChannelID, Dashboard_ID).then(function mySuccess(response) {
                debugger;
            var obj = $.parseJSON(response.ActionResult.result[0]);
            if (ActionType == "Insert" || ActionType == "Delete") {
                $scope.html_model = {};
                $scope.Selected_Layout = {};
                if (ActionType == "Insert") {
                    $scope.Selected_Layout.layout_id = obj[0].layout_id;


                    $scope.insert_update_Layout_Elements(obj[0].layout_id, "Insert", Dashboard_ID);
                    $scope.insert_update_Layout_Parameters(obj[0].layout_id, "Insert", Dashboard_ID);
                    $scope.insert_update_Dashboard_Dynamic_Table_Style("Insert", obj[0].layout_id);
                }
                

                //if ($scope.LayoutStack.length > 0) {
                //    var ElementDivID = $scope.LayoutStack[$scope.LayoutStack.length - 1].divid;
                //    var ParentLayoutID = $scope.LayoutStack[$scope.LayoutStack.length - 1].layout_id;
                //    var Column_Name = $scope.LayoutStack[$scope.LayoutStack.length - 1].column_name;
                //    insert_update_Layout_Events("Insert", $scope.Selected_Layout.layout_id, ElementDivID, ParentLayoutID, Column_Name, Dashboard_ID);
                //    $scope.ClearDynamicDashboard();
                //}
                //else {
                $scope.ClearDynamicDashboard();
                    $("#CreateHTML").modal("close");
                    $scope.insert_update_Dashboard_Layout("Get");
                //}
            }
            else {
                $scope.LayoutList = obj;
            }

        });
    }
    function insert_update_Layout_Events(ActionType, Calling_Layout_ID, DivID, Called_Layout_ID, Column_Name, Dashboard_ID) {
        $.ajax({
            type: "GET",
            url: "/Dashboards/insert_update_Layout_Events",
            asnyc: false,
            data: { ActionType: ActionType, Calling_Layout_ID: Calling_Layout_ID, DivID: DivID, Called_Layout_ID: Called_Layout_ID, Column_Name: Column_Name, Dashboard_ID: Dashboard_ID },
            success: function (response) {

            }
        })
    }


    $scope.Layout_Elements = [];

    $scope.AddLayoutElements = function () {
        
        var DivID = $scope.element_model.divid;
        var Graph_Type_ID = $scope.element_model.graph_type_id;
        var Graph_Properties_Json = $scope.element_model.graph_properties_json;
        var Calling_Type = $scope.element_model.calling_type;
        var ProcedureName = $scope.element_model.procedurename;
        var parameter_string = $scope.element_model.parameter_string;
        var category_field_name = $scope.element_model.category_field_name;
        var Graph_Detail = $scope.Graph_Detail;
        

        $scope.Layout_Elements.push({
            divid: DivID, Graph_Type_ID: Graph_Type_ID, Graph_Properties_Json: Graph_Properties_Json,
            ProcedureName: ProcedureName, parameter_string: parameter_string, category_field_name: category_field_name,
            Graph_Detail: Graph_Detail, Calling_Type: Calling_Type
        });
        $scope.Graph_Detail = [];
        
    }
    $scope.insert_update_Layout_Elements = function (Layout_ID,ActionType,Dashboard_ID) {

        $.each($scope.Layout_Elements, function (i) {
            var obj = $scope.Layout_Elements[i];
            var DivID = obj.divid;
            var Graph_Type_ID = obj.Graph_Type_ID;
            var Graph_Properties_Json = obj.Graph_Properties_Json;
            var Calling_Type = obj.Calling_Type;
            var ProcedureName = obj.ProcedureName;
            var Parameter_String = obj.parameter_string;
            var Category_Field_Name = obj.category_field_name;
            var Graph_Detail = obj.Graph_Detail;
            
            
            $.each(Graph_Detail, function (k) {
                if (k == 0) {
                    insert_update_Layout_Element_Columns("Delete", Layout_ID, DivID, "", "", "", "", Dashboard_ID,"");
                }
                var Column_Name = Graph_Detail[k].column_name;
                var Bar_Color = Graph_Detail[k].bar_color;
                var Bar_Title = Graph_Detail[k].bar_title;
                var Text_Field = Graph_Detail[k].text_field;
                var Calling_Layout_ID = Graph_Detail[k].calling_layout_id;
                var Column_Style = Graph_Detail[k].column_style;

                insert_update_Layout_Element_Columns("Insert", Layout_ID, DivID, Column_Name, Bar_Color,
                    Bar_Title, Text_Field, Dashboard_ID, Column_Style);

                insert_update_Layout_Events("Insert", Calling_Layout_ID, DivID, Layout_ID, Column_Name, Dashboard_ID);
            });
            
            if (Parameter_String) {
                Parameter_String = Parameter_String.replace(/'/g, "''");
            }
            if (ProcedureName) {
                ProcedureName = ProcedureName.replace(/'/g, "''");
            }
            insert_update_Layout_Elements(ActionType, Layout_ID, DivID, Graph_Type_ID, Graph_Properties_Json, ProcedureName, Parameter_String,
                Category_Field_Name, Calling_Type,Dashboard_ID);
        });
        
    }

    function insert_update_Layout_Elements(ActionType, Layout_ID, DivID, Graph_Type_ID, Graph_Properties_Json, ProcedureName, Parameter_String,
        Category_Field_Name, Calling_Type,Dashboard_ID) {
        $.ajax({
            type: "GET",
            url: "/Dashboards/insert_update_Layout_Elements",
            data: {
                ActionType: ActionType, Layout_ID: Layout_ID, DivID: DivID, Graph_Type_ID: Graph_Type_ID, Graph_Properties_Json: Graph_Properties_Json,
                ProcedureName: ProcedureName, Parameter_String: Parameter_String,
                Category_Field_Name: Category_Field_Name, Calling_Type: Calling_Type, Dashboard_ID: Dashboard_ID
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
                        
                        insert_update_Layout_Element_Columns("Get", Layout_ID, DivID, "", "", "", "", Dashboard_ID);
                    }
                    else {
                        $scope.LayoutElements = obj;
                    }
                    
                    
                }
            }
        })
    }
    function insert_update_Layout_Element_Columns(ActionType, Layout_ID, DivID, Column_Name, Bar_Color,
        Bar_Title, Text_Field, Dashboard_ID, Column_Style) {
        var result = "";
        $.ajax({
            type: "GET",
            url: "/Dashboards/insert_update_Layout_Element_Columns",
            data: {
                ActionType: ActionType, Layout_ID: Layout_ID, DivID: DivID, Column_Name: Column_Name, Bar_Color: Bar_Color,
                Bar_Title: Bar_Title, Text_Field: Text_Field, 'Dashboard_ID': Dashboard_ID, 'Column_Style': Column_Style
            },
            async: false,
            success: function (response) {
                result = $.parseJSON(response.ActionResult.result[0]);
                if (ActionType == "Get") {
                    
                    $scope.Graph_Detail = result;
                }
            }
        });
        if (ActionType == "Get") {
            return result;
        }
        
    }

    $scope.Open_Single_Layout = function () {
        debugger;
        $scope.Selected_Layout = this.x;
        var Layout_ID = this.x.layout_id;
        var Dashboard_ID = $scope.Selected_Dashboard.dashboard_id;

        // Show the modal immediately with a loading indicator
        if ($scope.Selected_Layout.masterlayout == 1 || $scope.Selected_Layout.masterlayout == 0) {
            $("#DashboardDiv").html('<div class="progress"><div class="indeterminate"></div></div>');
            $("#DynamicDashboard").modal("open");
        }

        // Step 1: Fetch all required data asynchronously
        var promises = [
            DashboardsFactory.getLayoutParameters("Get", Layout_ID, Dashboard_ID),
            DashboardsFactory.getLayoutElements("Get", Layout_ID, Dashboard_ID),
            DashboardsFactory.getLayoutElementColumns("Get", Layout_ID, Dashboard_ID)
        ];

        // $q.all waits for all promises to complete
        $q.all(promises).then(function (responses) {
            // --- All data has been successfully loaded ---

            // Assign data from responses
            $scope.ParameterList = $.parseJSON(responses[0].ActionResult.result[0]);
            $scope.LayoutElements = $.parseJSON(responses[1].ActionResult.result[0]);
            $scope.Graph_Detail = $.parseJSON(responses[2].ActionResult.result[0]);

            // --- Now, build and render the HTML ---

            // 1. Group parameters by their DivID (This part is the same)
            var groupedParameters = {};
            $.each($scope.ParameterList, function (i, param) {
                if (param.generated_html) {
                    if (!groupedParameters[param.divid]) {
                        groupedParameters[param.divid] = [];
                    }
                    groupedParameters[param.divid].push(param.generated_html);
                }
            });

            // 2. Build the HTML for all panels
            var panelsHtml = '';
            for (var divId in groupedParameters) {
                if (groupedParameters.hasOwnProperty(divId)) {
                    panelsHtml += `
                    <div class="col s12 m4" style="padding: 0 8px;">
                        <div class="card-panel" style="background-color: #fafafa; width: 100%; margin-top: 20px;">
                            <div class="row" style="margin-bottom: 0;">${groupedParameters[divId].join('')}</div>
                        </div>
                    </div>`;
                }
            }

            // 3. Wrap all the generated panels in a SINGLE row container.
            var finalParametersHtml = `<div class="row">${panelsHtml}</div>`;

            // 4. Add the search button in its own row, aligned to the right.
            var searchButtonHtml = `
                    <div class="row">
                        <div class="col s12 right-align" style="margin-top: 20px;">
                            <button type="button" name="btnSearch" is_save="1" class="btn-floating btn-large waves-effect waves-light blue" title="Search">
                                <i class="material-icons">search</i>
                            </button>
                        </div>
                    </div>`;

            // 5. Build the placeholders for the charts and tables.
            var elementsHtml = '';
            $.each($scope.LayoutElements, function (i, element) {
                elementsHtml += `
                        <div class="row">
                          <div class="col s12" style="position: relative;">
                            <div id="panel_${element.divid}" style="position:relative; min-height:420px;">
                              <div id="${element.divid}" style="min-height:400px;width:100%;"></div>
                            </div>
                          </div>
                        </div>`;

            });



            // 6. Combine everything into a final dashboard structure.
            var finalDashboardHtml = `
                <div class="container-fluid" style="padding: 15px;">
                    ${finalParametersHtml}
                    ${searchButtonHtml}
                    <hr>
                    ${elementsHtml}
                </div>`;

            // 7. Inject the fully dynamic HTML into the DOM and compile it for Angular.
            $("#DashboardDiv").html($compile(finalDashboardHtml)($scope));

            // --- Finally, populate the dynamic controls and draw the charts ---

            // Populate dynamic dropdowns
            $.each($scope.ParameterList, function (i, obj) {
                if (obj.parameter_type == "Dynamic Options") {
                    var procedure = "Exec " + obj.procedure_name_for_dynamic_options + " " + obj.parameter_string;
                    var DataSource = exec_Dynamic_Proc(procedure); // This still uses async:false, it should be updated in the future
                    var input_name = obj.parameterid;
                    var option_html = "<option value='' disabled>--Select--</option>";
                    $.each(DataSource, function (j) {
                        var option = DataSource[j];
                        option_html += `<option value="${option.col}">${option.col}</option>`;
                    });
                    $("#DashboardDiv").find("select[name='" + input_name + "']").html($compile(option_html)($scope));
                }
            });

            // Fetch and apply saved filter data
            $scope.isInitialLoad = true;
            DashboardsFactory.saveLayoutFilterData($scope.LogUserDetail.EntityFeedChannelID, $scope.LogUserDetail.LoginFeedChannelID, Layout_ID, Dashboard_ID, '', '', '', 'Get')
                .then(function (response) {
                    var result = [];
                    if (response && response.ActionResult && response.ActionResult.result && response.ActionResult.result.length > 0) {
                        result = $.parseJSON(response.ActionResult.result[0]);
                    }

                    if (result && result.length > 0) {
                        $.each(result, function (i, obj) {
                            var paramId = obj.parameterid;
                            var value = obj.default_value;
                            var $input = $("#DashboardDiv").find("[name='" + paramId + "']");
                            if ($input.length > 0) {
                                $input.val(value);
                            }
                        });
                    }

                    // Re-initialize all Materialize form components now that they are in the DOM
                    $('#DashboardDiv select').formSelect();
                    M.updateTextFields();

                    // Draw the charts
                    DrawChart($scope.LayoutElements, $scope.ParameterList, Layout_ID, Dashboard_ID, "");
                    $scope.isInitialLoad = false;
                });
        }, function (error) {
            // This function will run if any of the promises fail
            $("#DashboardDiv").html('<div class="card-panel red white-text">Error: Could not load dashboard data.</div>');
            console.error("Error loading dashboard layout:", error);
        });
    };


    $(document).on("click", "[name='btnSearch']", function () {
        debugger;
        var Layout_ID = $scope.Selected_Layout.layout_id;
        var Dashboard_ID = $scope.Selected_Layout.dashboard_id;
        var is_Save = $(this).attr('is_save');

        // Helper to perform save actions after delete completes
        function performSaveActions() {
            var savePromises = [];
            $.each($scope.ParameterList, function (i) {
                var obj_param = $scope.ParameterList[i];
                var value = $("[name='" + obj_param.parameterid + "']").val();
                var promise = saveLayoutFilterData(
                    $scope.LogUserDetail.EntityFeedChannelID,
                    $scope.LogUserDetail.LoginFeedChannelID,
                    Layout_ID,
                    Dashboard_ID,
                    $scope.ParameterList[i].divid,
                    $scope.ParameterList[i].parameterid,
                    value,
                    'Save'
                );
                savePromises.push(promise);
            });
            // Wait for all save requests to finish before drawing chart
            Promise.all(savePromises).then(function () {
                DrawChart($scope.LayoutElements, $scope.ParameterList, Layout_ID, Dashboard_ID, "");
            });
        }


        if (is_Save == 1) {
            // Wait for delete to finish, then save
            saveLayoutFilterData(
                $scope.LogUserDetail.EntityFeedChannelID,
                $scope.LogUserDetail.LoginFeedChannelID,
                Layout_ID,
                Dashboard_ID,
                '',
                '',
                '',
                'Delete'
            ).then(function () {
                performSaveActions();
            }, function (error) {
                performSaveActions(); // Still proceed if you want
            });
        } else {
            performSaveActions();
        }
    });

    function saveLayoutFilterData(EntityFeedChannelID, LoginFeedChannelID, Layout_ID, Dashboard_ID, DivID, Parameter_ID, value, ActionType) {
        return DashboardsFactory.saveLayoutFilterData(
            EntityFeedChannelID,
            LoginFeedChannelID,
            Layout_ID,
            Dashboard_ID,
            DivID,
            Parameter_ID,
            value,
            ActionType
        );
    }


    $(document).on("click", "[name='btnPng']", function () {
        debugger;
        var divId = $(this).attr('divid');
        if (!divId) {
            alert("No chart drawn yet!");
            return;
        }
        var chartDiv = document.getElementById(divId);
        if (!chartDiv) {
            alert("Chart not found!");
            return;
        }
        html2canvas(chartDiv).then(function (canvas) {
            var imgData = canvas.toDataURL("image/png");
            var link = document.createElement('a');
            link.href = imgData;
            link.download = "dashboard_chart.png";
            link.download = $scope.Selected_Dashboard.dashboard_name + '_' + divId + '_' + current_date + '.png';
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
        });
    });


    function DrawChart(LayoutElements, LayoutParameters, Layout_ID, Dashboard_ID, Type) {
        debugger;

        const graphTypes = [
            "Column & Bar", "Line & Area", "XY & Bubble", "Pie & Donut", "Maps",
            "Candlestick & OHLC", "Stock", "Gauges", "Radar & Polar", "Hierarchy",
            "Flow", "Funnel & Pyramid", "Miscellaneous"
        ];

        $.each(LayoutElements, function (j) {
            var obj = LayoutElements[j];
            var DivID = obj.divid;

            let buttonHtml = '';
            var buttonContainerStyle = "position: absolute; top: 8px; right: 20px; z-index: 10;";

            if (graphTypes.includes(obj.graph_type)) {
                // HTML for the "Download as Image" button for graphs
                buttonHtml = `
                <div style="${buttonContainerStyle}">
                    <button type="button" divid="${DivID}" name="btnPng" class="btn-floating waves-effect waves-light blue" title="Download as Image">
                        <i class="material-icons">download</i>
                    </button>
                </div>`;
            } else if (obj.graph_type === "Table") {
                // HTML for the "Export to Excel" button for tables
                buttonHtml = `
                <div style="${buttonContainerStyle}">
                    <button type="button" name="btnExcel" divid="${DivID}" class="btn-floating waves-effect waves-light green" title="Export to Excel">
                        <i class="material-icons">grid_on</i>
                    </button>
                </div>`;
            }

            // Inject the button HTML BEFORE the container. The duplicate block has been removed.
            if (buttonHtml) {
                var $chartDiv = $('#' + DivID);

                // If the chartDiv's parent does NOT have id="panel_${DivID}", wrap it in one!
                if ($chartDiv.parent().attr('id') !== 'panel_' + DivID) {
                    $chartDiv.wrap('<div id="panel_' + DivID + '" style="position:relative; min-height:420px;"></div>');
                }


                var isChart = graphTypes.includes(obj.graph_type);

                 buttonHtml = `
                    <div class="chart-table-btn-container" style="
                      position: absolute;
                      top: -22px;        /* move above the div */
                      right: 18px;
                      z-index: 20;
                    ">
                      <button type="button"
                        divid="${DivID}"
                        name="${isChart ? 'btnPng' : 'btnExcel'}"
                        class="btn-floating waves-effect waves-light ${isChart ? 'blue' : 'green'}"
                        title="${isChart ? 'Download as Image' : 'Export to Excel'}">
                          <i class="material-icons">${isChart ? 'download' : 'grid_on'}</i>
                      </button>
                    </div>`;

                var $panel = $('#panel_' + DivID);
                $panel.css('position', 'relative');
                $panel.find('.chart-table-btn-container').remove();
                $panel.prepend(buttonHtml);


                
            }
            var procedure_name = obj.procedurename;
            if (obj.calling_type == "Procedure") {
                procedure_name = obj.parameter_string;
            }
            $.each(LayoutParameters, function (i) {
                var obj_param = LayoutParameters[i];
                var value = $("[name='" + obj_param.parameterid + "']").val() || '';
                procedure_name = procedure_name.replace("#" + obj_param.parameterid, "'" + value + "'");
            });

            if (Type == "Child") {
                $.each($scope.Graph_Detail, function (j) {
                    var yValue = "$YValue";
                    var value = $scope.child_layout[$scope.Graph_Detail[j].column_name];
                    if (j > 0) {
                        yValue = yValue + j;
                    }
                    procedure_name = procedure_name.replace(yValue, "'" + value + "'");
                });
            }

            if (obj.calling_type == "Procedure") {
                procedure_name = "Exec " + obj.procedurename + " " + procedure_name;
            }

            var DataSource = exec_Dynamic_Proc(procedure_name);
            var LayoutColumns = [];
            if (Type == "Child") {
                LayoutColumns = child_insert_update_Layout_Element_Columns("Get", Layout_ID, DivID, "", "", "", "", Dashboard_ID, "");
            } else {
                LayoutColumns = insert_update_Layout_Element_Columns("Get", Layout_ID, DivID, "", "", "", "", Dashboard_ID, "");
            }

            if (obj.graph_type == "Column & Bar") { // Changed from graphTypes.includes for simplicity
                var graph_properties_json = obj.graph_properties_json;
                var Graph_JSON = ConvertJsonString($.parseJSON(graph_properties_json));
                Graph_JSON = $.parseJSON(Graph_JSON);

                var graphs = [];
                $.each(LayoutColumns, function (k) {
                    var layoutObj = LayoutColumns[k];
                    var json = {
                        "title": layoutObj.bar_title,
                        "fillAlphas": 0.8,
                        "fillColors": layoutObj.bar_color,
                        "labelText": "[[value]]",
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
                    "position": "left",
                    "tickLength": 0,
                    "labelFunction": function (value) {
                        return numDifferentiation(Math.abs(value));
                    },
                }];
                Graph_JSON.listeners = [{
                    event: "clickGraphItem",
                    method: function (e) {
                        var data = e.item.dataContext;
                        var title = e.item.graph.title;
                        var graphValue = data[title];
                        $scope.child_layout = data;
                        $scope.child_layout.divid = DivID;
                        $scope.child_layout.called_layout_id = $scope.Selected_Layout.layout_id;
                        $scope.child_layout.column_name = title;
                        $scope.child_layout.dashboard_id = $scope.Selected_Layout.dashboard_id;
                        $scope.child_layout.value = graphValue;
                        $scope.insert_update_Layout_Events("Get");
                    }
                }];
                var chart = AmCharts.makeChart(DivID, Graph_JSON);
            }
            else if (obj.graph_type == "Table") {
                DrawTable(DivID, DataSource, LayoutColumns, Layout_ID);
            }
        });
    }

    $scope.isTableRecord = false;

    $(document).on("click", "[name='btnExcel']", function () {
        debugger;
        // Get the last drawn table's DivID just like for the chart
        var divId = $(this).attr('divid');
        if (!divId) {
            alert("No table found to export!");
            return;
        }
        var tableDiv = document.getElementById(divId);
        if (!tableDiv) {
            alert("Table container not found!");
            return;
        }

        // Find the first table inside this div (since DrawTable inserts one)
        var table = tableDiv.querySelector("table");
        if (!table) {
            alert("No table element found in the container!");
            return;
        }

        // Create a Blob with the table HTML
        var html = "<html><head><meta charset='UTF-8'></head><body>" + table.outerHTML + "</body></html>";
        var blob = new Blob([html], { type: "application/vnd.ms-excel" });

        // Create a download link and trigger download
        var url = URL.createObjectURL(blob);
        var a = document.createElement('a');
        a.href = url;
        a.download = $scope.Selected_Dashboard.dashboard_name + '_' + divId + '_' + current_date + '.xls';
        //a.download = "table_export.xls";
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
    });


    function DrawTable(DivID, DataSource, LayoutElementColumns, Layout_ID) {
        debugger;
        if (!$scope.dynamic_table) $scope.dynamic_table = {};
        $scope.dynamic_table.divid = DivID;
        $scope.isTableRecord = false;
        $scope.insert_update_Dashboard_Dynamic_Table_Style("Get", Layout_ID);
        setTimeout(function run() {
            if ($scope.isTableRecord) {
                var obj = $scope.dynamic_table;
                var template = "";
                // Add border and border-collapse styles here
                template += "<table style='text-align:center; border-collapse:collapse; width:100%; border:1px solid #bbb;'>";
                if (obj.header_row) {
                    template += "<thead>";
                    template += "<tr>";
                    $.each(LayoutElementColumns, function (i) {
                        // Add border to th
                        template += "<th style='border:1px solid #ddd; font-weight:" + obj.header_font_weight +
                            ";background-color:" + obj.header_row_color +
                            ";color:" + obj.header_font_color +
                            ";width:50px;text-align:center'>" +
                            LayoutElementColumns[i].bar_title + "</th>";
                    });
                    template += "</tr>";
                    template += "</thead>";
                }

                template += "<tbody>";

                $.each(DataSource, function (i) {
                    var objD = DataSource[i];
                    var color = "";
                    if (i % 2 == 0) {
                        if (obj.banded_row) {
                            color = "style='background-color:" + obj.banded_even_row_color +
                                ";font-weight:" + obj.font_weight +
                                ";color:" + obj.font_color +
                                ";width:50px'";
                        } else {
                            color = "style='background-color:" + obj.row_color +
                                ";font-weight:" + obj.font_weight +
                                ";color:" + obj.font_color +
                                ";width:50px'";
                        }
                    } else {
                        if (obj.banded_row) {
                            color = "style='background-color:" + obj.banded_odd_row_color +
                                ";font-weight:" + obj.font_weight +
                                ";color:" + obj.font_color +
                                ";width:50px'";
                        } else {
                            color = "style='background-color:" + obj.row_color +
                                ";font-weight:" + obj.font_weight +
                                ";color:" + obj.font_color +
                                ";width:50px'";
                        }
                    }
                    template += "<tr " + color + ">";
                    $.each(LayoutElementColumns, function (j) {
                        var col_obj = LayoutElementColumns[j];
                        // Add border to td
                        template += "<td style='border:1px solid #ddd;" + col_obj.column_style + "'>" +
                            objD[col_obj.column_name] + "</td>";
                    });
                    template += "</tr>";
                });
                template += "</tbody>";

                if (obj.footer_row) {
                    template += "<tfoot>";
                    template += "<tr>";
                    $.each(LayoutElementColumns, function (j) {
                        // Add border to footer td
                        template += "<td style='border:1px solid #ddd; color:" + obj.footer_font_color +
                            ";font-weight:" + obj.footer_font_weight +
                            ";background-color:" + obj.footer_row_color +
                            ";width:50px;text-align:center'>--</td>";
                    });
                    template += "</tr>";
                    template += "</tfoot>";
                }

                var result = $compile(template)($scope);

                $("#" + DivID).html(result);
            } else {
                setTimeout(run, 200);
            }
        });
    }


    $scope.insert_update_Layout_Events = function (ActionType) {
        var Calling_Layout_ID = 0;
        var DivID = $scope.child_layout.divid;
        var Called_Layout_ID = $scope.child_layout.called_layout_id;
        var Column_Name = $scope.child_layout.column_name;
        var Dashboard_ID = $scope.child_layout.dashboard_id;
        DashboardsFactory.insert_update_Layout_Events(ActionType, Calling_Layout_ID, DivID, Called_Layout_ID, Column_Name, Dashboard_ID).then(function mySuccess(response) {
            var obj = $.parseJSON(response.ActionResult.result[0]);
            if (ActionType == "Insert" || ActionType == "Delete") {
                $scope.parameter_type_model = {};
            }
            else {
                $scope.ChildLayouts = obj;
                $scope.DrawChildLayout(obj[0].calling_layout_id);
            }
        })
    }
   
    $scope.Open_Single_Layout_Old = function () {
        debugger;
        $scope.Selected_Layout = this.x;
        var Layout_ID = this.x.layout_id;
        //insert_update_Layout_Parameters("Get", Layout_ID, "", "", "", "", "", "", "");
        $("#DynamicDashboard").modal("open");
        //return false;
        insert_update_Layout_Elements("Get", Layout_ID, "", "", "", "", "", "", "","");
        

        //insert_update_Layout_Element_Columns("Get", Layout_ID, "", "", "","", "");
        var result = $compile(this.x.desktop_html)($scope);
        
        $("#DashboardDiv").html(result);
        $("#DynamicDashboard").modal("open");
        return false;
        setTimeout(function () {
            $.each($scope.LayoutElements, function (i) {
                var obj = $scope.LayoutElements[i];
                var DivID = obj.divid;
                var graph_properties_json = obj.graph_properties_json;
                var Graph_JSON = ConvertJsonString($.parseJSON(graph_properties_json));
                Graph_JSON = $.parseJSON(Graph_JSON);
                var Calling_Type = obj.calling_type;
                var procedure = obj.procedurename +" "+ obj.parameter_string;
                
                var DataSource = exec_Dynamic_Proc(obj.procedurename + obj.parameter_string);
                var LayoutColumns = insert_update_Layout_Element_Columns("Get", Layout_ID, DivID, "", "","", "","");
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
    }

    $scope.ResetParameterModel = function () {
        $scope.parameter_model = {};
    };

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
    
    function exec_Dynamic_Proc(Procedure_Name) {
        debugger;
        var result = [];

        $.ajax({
            type: "GET",
            url: "/Dashboards/exec_Dynamic_Proc",
            data: { Procedure_Name: Procedure_Name },
            async: false,
            success: function (response) {
                result = $.parseJSON(response.ActionResult.result[0]);
            }

        });
        return result;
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

    $scope.Open_Create_Elements_Forms = function (type) {
        debugger;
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

    $scope.OpenInputPopup = function () {
        $("#Create_Layout_Parameter").modal("open");
        insert_update_Layout_Parameters("Get", $scope.html_model.layout_id);
        $scope.insert_update_Parameter_Types('Get');
    }
    $scope.insert_update_Parameter_Types = function (ActionType) {
        var Parameter_Type_ID = $scope.parameter_type_model.parameter_type_id;
        if (!Parameter_Type_ID) {
            Parameter_Type_ID = 0;
        }
        var Parameter_Type = $scope.parameter_type_model.parameter_type;
        if (!Parameter_Type) {
            Parameter_Type = "";
        }
        DashboardsFactory.insert_update_Parameter_Types(ActionType, Parameter_Type_ID, Parameter_Type).then(function mySuccess(response) {
            debugger;
            var obj = $.parseJSON(response.ActionResult.result[0]);
            if (ActionType == "Insert" || ActionType == "Delete") {
                $scope.parameter_type_model = {};
                $scope.insert_update_Parameter_Types("Get");
            }
            else {
                $scope.Parameter_Types = obj;
            }
        });
    }

    $scope.insert_update_Layout_Parameters = function (Layout_ID, ActionType, Dashboard_ID) {
        debugger;
        $.each($scope.ParameterList, function (i) {
            var obj = $scope.ParameterList[i];
            var DivID = obj.divid;
            var Parameter_Name = obj.parametername;
            var Parameter_ID = obj.parameterid;
            var Parameter_Type_ID = obj.parameter_type_id;
            var Option_String = obj.option_string;
            var Default_Value = obj.default_value;
            var Generated_HTML = obj.generated_html;

            var Procedure_Name_For_Dynamic_Options = obj.procedure_name_for_dynamic_options;
            var Parameter_String = obj.parameter_string;
            if (Parameter_String) {
                Parameter_String = Parameter_String.replace(/'/g, "''");
            }
            if (Procedure_Name_For_Dynamic_Options) {
                Procedure_Name_For_Dynamic_Options = Procedure_Name_For_Dynamic_Options.replace(/'/g, "''");
            }
            
            //if (i == 0) {
            //    insert_update_Layout_Parameters("Delete", Layout_ID, "", "", "", "", "", "", "");
            //}
            insert_update_Layout_Parameters(ActionType, Layout_ID, DivID, Parameter_Name, Parameter_ID, Parameter_Type_ID,
                Option_String, Procedure_Name_For_Dynamic_Options, Parameter_String, Default_Value, Dashboard_ID, Generated_HTML);

        });
        
        $scope.ParameterList = [];
    }
    
    $scope.RemoveParameterDetail = function () {
        var parameterToDelete = this.x; // Get the specific parameter object to delete

        // Use the existing confirmation popup
        fnConfirmBoxPopup("Are you sure you want to delete this parameter?", "Confirm Deletion")
            .then(function (isConfirmed) {
                if (!isConfirmed) {
                    return; // Exit if user clicks "No"
                }

                // User clicked "Yes", so call the new asynchronous factory method
                DashboardsFactory.deleteLayoutParameter(
                    $scope.html_model.layout_id,
                    parameterToDelete.parameterid,
                    $scope.Selected_Dashboard.dashboard_id
                ).then(function (response) {
                    // --- SUCCESS ---
                    // This code runs only after the server has confirmed the deletion.

                    // Find the index and remove the item from the list.
                    // Angular will automatically update the screen.
                    var ind = $scope.ParameterList.findIndex(p => p.parameterid === parameterToDelete.parameterid);
                    if (ind > -1) {
                        $scope.ParameterList.splice(ind, 1);
                    }

                    // Show the success message.
                    M.toast({ html: 'Parameter deleted successfully!' });

                }, function (error) {
                    // --- ERROR ---
                    // This code runs if the server returns an error.
                    console.error("Failed to delete parameter:", error);
                    M.toast({ html: 'Error: Could not delete the parameter.' });
                });
            });
    };

    $scope.onCascadeChange = function (changedParamId) {
        if ($scope.isInitialLoad) return;
        var changedIndex = $scope.ParameterList.findIndex(p => p.parameterid == changedParamId);
        if (changedIndex === -1) return;

        // Get the selected value of the changed dropdown
        var selectedValue = $("[name='" + changedParamId + "']").val();

        // Update all parameters after the changed one
        for (var i = changedIndex + 1; i < $scope.ParameterList.length; i++) {
            var param = $scope.ParameterList[i];

            // Only process if parameter_string is present and non-empty (dropdown check)
            if (!param.parameter_string || param.parameter_string.trim() === "") continue;

            var paramStr = param.parameter_string;

            // Append @value if a previous value is available
            if (selectedValue) {
                // Add comma if not already at the end of the param string
                if (paramStr.trim().length > 0 && !paramStr.trim().endsWith(',')) {
                    paramStr += ",";
                }
                paramStr += "@value='" + selectedValue + "'";
            }

            var procedure = "Exec " + param.procedure_name_for_dynamic_options + " " + paramStr;
            var data = exec_Dynamic_Proc(procedure);

            var optionsHtml = "<option value='' disabled selected>--Select--</option>";
            $.each(data, function (j, option) {
                optionsHtml += `<option value="${option.col}">${option.col}</option>`;
            });

            var $dropdown = $("[name='" + param.parameterid + "']");
            $dropdown.html(optionsHtml);
            if ($dropdown.formSelect) $dropdown.formSelect();
        }
    };



    $scope.AddLayoutParameter = function () {
        debugger;

        if (!$scope.parameter_model.parameter_type_id) {
            M.toast({ html: 'Please select parameter type!' });
            return;
        }

        var DivID = $scope.parameter_model.divid;
        var Parameter_Name = $scope.parameter_model.parameter_name;
        var Parameter_ID = $scope.parameter_model.parameter_id;
        var Parameter_Type_ID = $scope.parameter_model.parameter_type_id;
        var Option_String = $scope.parameter_model.option_string;
        var Procedure_Name_For_Dynamic_Options = $scope.parameter_model.procedure_name_for_dynamic_options;
        var Parameter_String = $scope.parameter_model.parameter_string;
        var Default_Value = $scope.parameter_model.default_value;

        var generatedHtml = '';
        var paramTypeObj = $scope.Parameter_Types.find(p => p.parameter_type_id == Parameter_Type_ID);

        if (paramTypeObj) {
            var paramType = paramTypeObj.parameter_type;

            // --- DEFINE ALL HTML WRAPPERS HERE FOR CONSISTENCY ---

            // Wrapper for standard inputs (Text, Number, Date, etc.)
            var inputLabelHtml = `<label for="${Parameter_ID}" class="active" style="font-size: 0.9rem;">${Parameter_Name}</label>`;
            var inputWrapperStart = `<div class="input-field col s12" style="padding-top: 1.2rem; margin: 0;">${inputLabelHtml}`;
            var inputWrapperEnd = `</div>`;

            // Wrapper for select dropdowns, which require a different label structure
            var selectWrapperStart = `<div class="input-field col s12" style="padding-top: 1.2rem; margin: 0;">`;
            var selectLabelHtml = `<label>${Parameter_Name}</label>`;
            var selectWrapperEnd = `${selectLabelHtml}</div>`;

            // --- SWITCH STATEMENT TO BUILD THE CORRECT CONTROL ---

            switch (paramType) {
                case 'String':
                case 'Number':
                case 'Date':
                case 'Month':
                    let inputType = 'text';
                    if (paramType === 'Number') inputType = 'number';
                    if (paramType === 'Date' || paramType === 'Month') inputType = paramType.toLowerCase();
                    generatedHtml = `${inputWrapperStart}<input id="${Parameter_ID}" name="${Parameter_ID}" type="${inputType}" class="validate">${inputWrapperEnd}`;
                    break;

                case 'Year':
                    var currentYear = new Date().getFullYear();
                    var yearOptionsHtml = '<option value="" disabled selected>Select Year</option>';
                    for (var y = currentYear + 2; y >= currentYear - 20; y--) {
                        yearOptionsHtml += `<option value="${y}">${y}</option>`;
                    }
                    generatedHtml = `${selectWrapperStart}<select id="${Parameter_ID}" name="${Parameter_ID}" data-cascade="true" onchange="angular.element(this).scope().onCascadeChange('${Parameter_ID}')">${yearOptionsHtml}</select>${selectWrapperEnd}`;
                    generatedHtml = generatedHtml.replace(/'/g, "''");
                    break;


                case 'String Options':
                case 'Dynamic Options':
                    var optionsHtml = (paramType === 'String Options')
                        ? '<option value="" disabled selected>--Select--</option>'
                        : '<option value="" disabled selected>Loading...</option>';

                    if (paramType === 'String Options' && Option_String) {
                        var options = Option_String.split(',');
                        options.forEach(function (opt) {
                            var trimmedOpt = opt.trim();
                            optionsHtml += `<option value="${trimmedOpt}">${trimmedOpt}</option>`;
                        });
                    }
                    //generatedHtml = `${selectWrapperStart}<select id="${Parameter_ID}" name="${Parameter_ID}">${optionsHtml}</select>${selectWrapperEnd}`;
                    generatedHtml = `${selectWrapperStart}<select id="${Parameter_ID}" name="${Parameter_ID}" data-cascade="true" onchange="angular.element(this).scope().onCascadeChange('${Parameter_ID}')">${optionsHtml}</select>${selectWrapperEnd}`;
                    generatedHtml = generatedHtml.replace(/'/g, "''");

                    break;

                default:
                    generatedHtml = `${inputWrapperStart}<input id="${Parameter_ID}" name="${Parameter_ID}" type="text" class="validate">${inputWrapperEnd}`;
                    break;
            }
        }

        var ind = $scope.ParameterList.findIndex(x => x.divid == DivID && x.layoutid == $scope.html_model.layout_id && x.parameterid == Parameter_ID);

        if (ind == -1) {
            $scope.ParameterList.push({
                divid: DivID,
                parametername: Parameter_Name,
                parameterid: Parameter_ID,
                parameter_type_id: Parameter_Type_ID,
                option_string: Option_String,
                procedure_name_for_dynamic_options: Procedure_Name_For_Dynamic_Options,
                parameter_string: Parameter_String,
                layoutid: $scope.html_model.layout_id,
                default_value: Default_Value,
                generated_html: generatedHtml
            });
        } else {
            $scope.ParameterList[ind].default_value = Default_Value;
            $scope.ParameterList[ind].generated_html = generatedHtml;
            $scope.ParameterList[ind].parameter_type_id = Parameter_Type_ID;
            $scope.ParameterList[ind].option_string = Option_String;
        }

        $scope.parameter_model = {};
    };


    function insert_update_Layout_Parameters(ActionType, Layout_ID, DivID, Parameter_Name, Parameter_ID, Parameter_Type_ID,
        Option_String, Procedure_Name_For_Dynamic_Options, Parameter_String, Default_Value, Dashboard_ID, Generated_HTML) {
        debugger;
        var encodedHtml = Generated_HTML ? btoa(Generated_HTML) : "";
        $.ajax({
            type: "POST",
            url: "/Dashboards/insert_update_Layout_Parameters",
            data: {
                ActionType: ActionType, Layout_ID: Layout_ID, DivID: DivID, Parameter_Name: Parameter_Name, Parameter_ID: Parameter_ID, Parameter_Type_ID: Parameter_Type_ID,
                Option_String: Option_String, Procedure_Name_For_Dynamic_Options: Procedure_Name_For_Dynamic_Options, Parameter_String: Parameter_String, Default_Value: Default_Value, Dashboard_ID: Dashboard_ID, Generated_HTML: encodedHtml
            },
            async: false,
            success: function (response) {
                var obj = $.parseJSON(response.ActionResult.result[0]);
                if (ActionType == "Insert" || ActionType == "Delete") {
                    $scope.parameter_model = {};
                    //insert_update_Layout_Parameters("Get");
                }
                else {
                    if (DivID) {
                        $scope.parameter_model = obj[0];
                        setTimeout(function () {
                            $('.updateleads_select').formSelect();
                            M.updateTextFields();
                        }, 1000);

                        insert_update_Layout_Parameters("Get", Layout_ID, DivID, "", "", "", "", "", "","", Dashboard_ID,"");
                    }
                    else {
                        $scope.ParameterList = obj;
                    }


                }
            }
        })
    }

    $scope.insert_update_Graph_Type = function (ActionType) {
        debugger;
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

    $scope.insert_update_Dashboard = function (ActionType) {
        
        var Dashboard_ID = $scope.dashboard_model.dashboard_id;
        if (!Dashboard_ID){
            Dashboard_ID = 0;
        }
        var Dashboard_Name = $scope.dashboard_model.dashboard_name;
        var Is_Active = $scope.dashboard_model.is_active;
        if (Is_Active) {
            Is_Active = 1;
        }
        else {
            Is_Active = 0;
        }
        var Layout_ID = $scope.dashboard_model.layout_id;
        if (!Layout_ID) {
            Layout_ID = 0;
        }
        var User_FeedChannel_ID = $scope.LogUserDetail.LoginFeedChannelID;

        var Entity_FeedChannel_ID = $scope.LogUserDetail.EntityFeedChannelID;

        DashboardsFactory.insert_update_Dashboard(ActionType, Dashboard_ID, Dashboard_Name,
            User_FeedChannel_ID, Entity_FeedChannel_ID, Is_Active, Layout_ID).then(function mySuccess(response) {
                var obj = $.parseJSON(response.ActionResult.result[0]);
                if (ActionType == "Insert" || ActionType == "Delete") {
                    $scope.dashboard_model = {};
                    $scope.insert_update_Dashboard("Get");
                }
                else {
                    $scope.DashboardList = obj;
                }
            });
    }

    $scope.Open_Create_Dashboard_Forms = function (type) {
        debugger;
        if (type == "Add") {
            $scope.dashboard_model = {};
        }
        else if (type == "Delete" || type == "Edit") {
            $scope.dashboard_model = this.x;

            if (type == "Delete") {
                fnConfirmBoxPopup("Do you want to delete this Dashboard", "Delete Layout").then((response) => {
                    if (response) {
                        $scope.insert_update_Dashboard("Delete");
                    }
                });

            }
        }
    }

    $scope.Open_Single_Dashboard = function () {
        $scope.Selected_Dashboard = this.x;
        var Dashboard_ID = this.x.dashboard_id;
        $scope.insert_update_Dashboard_Layout("Get");
        if ($scope.Selected_Dashboard.is_active == true) {
            $("#Create_Layout").modal("open");
        } else {
            var dashName = $scope.Selected_Dashboard.dashboard_name || "This Dashboard";
            M.toast({ html: "Dashboard '" + dashName + "' is Inactive !!" });
        }
    }

    $scope.insert_update_Dashboard("Get");

    $scope.ClearDynamicDashboard = function (type) {
        if (type == "Child") {
            $("#ChildDashboardDiv").html("");
        }
        else {
            $("#DashboardDiv").html("");
            $("#Desktop_HTML").html('<span class="bold6 f30px grptype">Preview Screen</span>');
            $("#Mobile_HTML").html('<span class="bold6 f30px grptype">Preview Screen</span>');

            $("#CreateHTML").modal("close");
        }
        

    }
    

    //Child Elements

    $scope.DrawChildLayout = function (LayoutID) {
        var LoginFeedChannelID = $scope.LogUserDetail.LoginFeedChannelID;

        var EntityFeedChannelID = $scope.LogUserDetail.EntityFeedChannelID;
        var Dashboard_ID = $scope.Selected_Dashboard.dashboard_id;
        var layout_obj = Child_insert_update_Dashboard_Layout("Get", LayoutID, "", "", "", LoginFeedChannelID, EntityFeedChannelID, Dashboard_ID);
        var child_parameters = Child_insert_update_Layout_Parameters("Get", LayoutID, "", "", "", "", "", "", "","", Dashboard_ID,"");
        var child_ele = child_insert_update_Layout_Elements("Get", LayoutID, "", "", "", "", "","", "", Dashboard_ID);
        //var child_ele_col = child_insert_update_Layout_Element_Columns("Get", LayoutID, "", "", "","", "", Dashboard_ID);
        $scope.ChildLayout = layout_obj[0];
        var result = $compile(layout_obj[0].desktop_html)($scope);
       
        $("#ChildDashboardDiv").html(result);
        $("#ChildDashboard").modal("open");
        if (child_parameters.length == 0) {
            child_parameters = $scope.ParameterList;
        }
        DrawChart(child_ele, child_parameters, LayoutID, Dashboard_ID,"Child");
    }

    function Child_insert_update_Dashboard_Layout(ActionType, Layout_ID, Layout_Name, DesktopHTML, MobileHTML,
        LoginFeedChannelID, EntityFeedChannelID, Dashboard_ID) {
        var result = [];
        $.ajax({
            type: "GET",
            url: "/Dashboards/insert_update_Dashboard_Layout",
            data: {
                ActionType: ActionType, Layout_ID: Layout_ID, Layout_Name: Layout_Name, DesktopHTML: DesktopHTML, MobileHTML: MobileHTML,
                LoginFeedChannelID: LoginFeedChannelID, EntityFeedChannelID: EntityFeedChannelID, Dashboard_ID: Dashboard_ID
            },
            async: false,
            success: function (response) {
                var obj = $.parseJSON(response.ActionResult.result[0]);
                result = obj;
            }

        });
        return result;
    }

    function Child_insert_update_Layout_Parameters(ActionType, Layout_ID, DivID, Parameter_Name, Parameter_ID, Parameter_Type_ID,
        Option_String, Procedure_Name_For_Dynamic_Options, Parameter_String, Default_Value, Dashboard_ID, Generated_HTML) {
        var result = [];
        $.ajax({
            type: "POST",
            url: "/Dashboards/insert_update_Layout_Parameters",
            data: {
                ActionType: ActionType, Layout_ID: Layout_ID, DivID: DivID, Parameter_Name: Parameter_Name, Parameter_ID: Parameter_ID, Parameter_Type_ID: Parameter_Type_ID,
                Option_String: Option_String, Procedure_Name_For_Dynamic_Options: Procedure_Name_For_Dynamic_Options, Parameter_String: Parameter_String, Default_Value: Default_Value, Dashboard_ID: Dashboard_ID, Generated_HTML: Generated_HTML
            },
            async: false,
            success: function (response) {
                result = $.parseJSON(response.ActionResult.result[0]);

            }
        });
        return result;
    }

    function child_insert_update_Layout_Elements(ActionType, Layout_ID, DivID, Graph_Type_ID, Graph_Properties_Json, ProcedureName, Parameter_String,
        Category_Field_Name, Calling_Type, Dashboard_ID) {
        var result = [];
        $.ajax({
            type: "GET",
            url: "/Dashboards/insert_update_Layout_Elements",
            data: {
                ActionType: ActionType, Layout_ID: Layout_ID, DivID: DivID, Graph_Type_ID: Graph_Type_ID, Graph_Properties_Json: Graph_Properties_Json,
                ProcedureName: ProcedureName, Parameter_String: Parameter_String,
                Category_Field_Name: Category_Field_Name, Calling_Type: Calling_Type, Dashboard_ID: Dashboard_ID
            },
            async: false,
            success: function (response) {
                result = $.parseJSON(response.ActionResult.result[0]);

            }
        });
        return result;
    }
    function child_insert_update_Layout_Element_Columns(ActionType, Layout_ID, DivID, Column_Name, Bar_Color,
        Bar_Title, Text_Field, Dashboard_ID, Column_Style) {
        var result = [];
        $.ajax({
            type: "GET",
            url: "/Dashboards/insert_update_Layout_Element_Columns",
            data: {
                ActionType: ActionType, Layout_ID: Layout_ID, DivID: DivID, Column_Name: Column_Name, Bar_Color: Bar_Color,
                Bar_Title: Bar_Title, Text_Field: Text_Field, 'Dashboard_ID': Dashboard_ID, 'Column_Style': Column_Style
            },
            async: false,
            success: function (response) {
                result = $.parseJSON(response.ActionResult.result[0]);
                
            }
        });
        return result;

    }

    $scope.DynamicTableArr = [];
    $scope.OpenCustomizeTable = function () {
        $scope.DynamicTableArr = [];
        if (!$scope.dynamic_table) $scope.dynamic_table = {};
        
        var header_row = $scope.dynamic_table.header_row;
        if (!header_row) {
            header_row = false;
        }
        var header_row_color = $scope.dynamic_table.header_row_color;
        if (!header_row_color) {
            header_row_color = "";
        }
        var header_font_color = $scope.dynamic_table.header_font_color;
        if (!header_font_color) {
            header_font_color = "";
        }
        var header_font_weight = $scope.dynamic_table.header_font_weight;
        if (!header_font_weight) {
            header_font_weight = "";
        }
        var footer_row = $scope.dynamic_table.footer_row;
        if (!footer_row) {
            footer_row = false;
        }
        var footer_row_color = $scope.dynamic_table.footer_row_color;
        if (!footer_row_color) {
            footer_row_color = "";
        }
        var footer_font_color = $scope.dynamic_table.footer_font_color;
        if (!footer_font_color) {
            footer_font_color = "";
        }
        var footer_font_weight = $scope.dynamic_table.footer_font_weight;
        if (!footer_font_weight) {
            footer_font_weight = "";
        }
        var font_color = $scope.dynamic_table.font_color;
        if (!font_color) {
            font_color = "";
        }
        var font_weight = $scope.dynamic_table.font_weight;
        if (!font_weight) {
            font_weight = "";
        }
        var banded_row = $scope.dynamic_table.banded_row;
        if (!banded_row) {
            banded_row = false;
        }
        var row_color = $scope.dynamic_table.row_color;
        if (!row_color) {
            row_color = "";
        }
        var banded_odd_row_color = $scope.dynamic_table.banded_odd_row_color;
        if (!banded_odd_row_color) {
            banded_odd_row_color = "";
        }
        var banded_even_row_color = $scope.dynamic_table.banded_even_row_color;
        if (!banded_even_row_color) {
            banded_even_row_color = "";
        }

        for (var i = 0; i < 5; i++) {
            $scope.DynamicTableArr.push({
                header_row: header_row,
                header_row_color: header_row_color,
                header_font_color: header_font_color,
                header_font_weight: header_font_weight,
                footer_row: footer_row,
                footer_row_color: footer_row_color,
                footer_font_color: footer_font_color,
                footer_font_weight: footer_font_weight,
                font_color: font_color,
                font_weight: font_weight,
                banded_row: banded_row,
                row_color: row_color,
                banded_odd_row_color: banded_odd_row_color,
                banded_even_row_color: banded_even_row_color,
                row_text:"---"
            });
        }
        $("#Dynamic_Table_HTML").html("");
        var template = "";
        template += "<table style='text-align:center'>";
        if ($scope.DynamicTableArr[0].header_row) {
            template += "<thead>";
            template += "<tr>";
            for (var i = 0; i < 5; i++) {
                template += "<th style='font-weight:" + $scope.DynamicTableArr[0].header_font_weight +";background-color:" + $scope.DynamicTableArr[0].header_row_color + ";color:" + $scope.DynamicTableArr[0].header_font_color +";width:50px;text-align:center'>" + $scope.DynamicTableArr[0].row_text + "</th>";
            }
            template += "</tr>";
            template += "</thead>";
        }

        template += "<tbody>";
        $.each($scope.DynamicTableArr, function (i) {
            var obj = $scope.DynamicTableArr[i];
            var color = "";
                if (i % 2 == 0) {
                    if (obj.banded_row) {
                        color = "style='background-color:" + obj.banded_even_row_color + ";font-weight:" + obj.font_weight + ";color:" + obj.font_color +";width:50px'";
                    }
                    else {
                        color = "style='background-color:" + obj.row_color + ";font-weight:" + obj.font_weight + ";color:" + obj.font_color +";width:50px'";
                    }
                }
                else {
                    if (obj.banded_row) {
                        color = "style='background-color:" + obj.banded_odd_row_color + ";font-weight:" + obj.font_weight + ";color:" + obj.font_color +";width:50px'";
                    }
                    else {
                        color = "style='background-color:" + obj.row_color + ";font-weight:" + obj.font_weight + ";color:" + obj.font_color +";width:50px'";
                    }
                }            
            template += "<tr " + color + ">";
            for (var i = 0; i < 5; i++) {
                
                template += "<td style='text-align:center'>" + obj.row_text + "</td>";
            }
            template += "</tr>";
        });

        template += "</tbody>";
        if ($scope.DynamicTableArr[0].footer_row) {
            template += "<tfoot>";
            template += "<tr>";
            for (var i = 0; i < 5; i++) {
                template += "<td style='color:" + $scope.DynamicTableArr[0].footer_font_color +";font-weight:" + $scope.DynamicTableArr[0].footer_font_weight +";background-color:" + $scope.DynamicTableArr[0].footer_row_color + ";width:50px;text-align:center'>" + $scope.DynamicTableArr[0].row_text + "</td>";
            }
            template += "</tr>";
            template += "</tfoot>";
        }

        template += "</table>";
        $("#Dynamic_Table_HTML").html(template);
    }

    $scope.insert_update_Dashboard_Dynamic_Table_Style = function (ActionType, Layout_ID) {
        if (!$scope.dynamic_table) $scope.dynamic_table = {};
        var DivID = $scope.dynamic_table.divid;
        var header_row = $scope.dynamic_table.header_row;
        if (!header_row) {
            header_row = false;
        }
        var header_row_color = $scope.dynamic_table.header_row_color;
        if (!header_row_color) {
            header_row_color = "";
        }
        var header_font_color = $scope.dynamic_table.header_font_color;
        if (!header_font_color) {
            header_font_color = "";
        }
        var header_font_weight = $scope.dynamic_table.header_font_weight;
        if (!header_font_weight) {
            header_font_weight = "";
        }
        var footer_row = $scope.dynamic_table.footer_row;
        if (!footer_row) {
            footer_row = false;
        }
        var footer_row_color = $scope.dynamic_table.footer_row_color;
        if (!footer_row_color) {
            footer_row_color = "";
        }
        var footer_font_color = $scope.dynamic_table.footer_font_color;
        if (!footer_font_color) {
            footer_font_color = "";
        }
        var footer_font_weight = $scope.dynamic_table.footer_font_weight;
        if (!footer_font_weight) {
            footer_font_weight = "";
        }
        var font_color = $scope.dynamic_table.font_color;
        if (!font_color) {
            font_color = "";
        }
        var font_weight = $scope.dynamic_table.font_weight;
        if (!font_weight) {
            font_weight = "";
        }
        var banded_row = $scope.dynamic_table.banded_row;
        if (!banded_row) {
            banded_row = false;
        }
        var row_color = $scope.dynamic_table.row_color;
        if (!row_color) {
            row_color = "";
        }
        var banded_odd_row_color = $scope.dynamic_table.banded_odd_row_color;
        if (!banded_odd_row_color) {
            banded_odd_row_color = "";
        }
        var banded_even_row_color = $scope.dynamic_table.banded_even_row_color;
        if (!banded_even_row_color) {
            banded_even_row_color = "";
        }
        $scope.isTableRecord = false;
        DashboardsFactory.insert_update_Dashboard_Dynamic_Table_Style(ActionType, Layout_ID, DivID,
            header_row, header_row_color, header_font_color, header_font_weight,
            footer_row, footer_row_color, footer_font_color, footer_font_weight,
            banded_row, banded_odd_row_color, banded_even_row_color,
            row_color, font_color, font_weight).then(function mySuccess(response) {
                $scope.isTableRecord = true;
                var obj = $.parseJSON(response.ActionResult.result[0]);
                if (ActionType == "Get") {
                    // Defensive fallback to empty object if server returns nothing
                    var data = (obj && obj[0]) ? obj[0] : {};
                    data.divid = DivID;
                    $scope.dynamic_table = data;
                }

            })
    }
});

app.factory('DashboardsFactory', function ($http, $timeout, $q) {
    return {

        insert_update_Dashboard: function (ActionType, Dashboard_ID, Dashboard_Name,
            User_FeedChannel_ID, Entity_FeedChannel_ID, Is_Active, Layout_ID){
            var deferred = $q.defer();

            var dataValue = JSON.stringify({
                'ActionType': ActionType, 'Dashboard_ID': Dashboard_ID, 'Dashboard_Name': Dashboard_Name, 'User_FeedChannel_ID': User_FeedChannel_ID,
                'Entity_FeedChannel_ID': Entity_FeedChannel_ID, 'Is_Active': Is_Active, 'Layout_ID': Layout_ID
            });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Dashboard', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        insert_update_Dashboard_Layout: function (ActionType, Layout_ID, Layout_Name, DesktopHTML, MobileHTML, LoginFeedChannelID, EntityFeedChannelID, Dashboard_ID) {
            var deferred = $q.defer();

            var dataValue = JSON.stringify({
                'ActionType': ActionType, 'Layout_ID': Layout_ID, 'Layout_Name': Layout_Name, 'DesktopHTML': DesktopHTML,
                'MobileHTML': MobileHTML, 'LoginFeedChannelID': LoginFeedChannelID, 'EntityFeedChannelID': EntityFeedChannelID, 'Dashboard_ID': Dashboard_ID
            });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Dashboard_Layout', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        insert_update_Layout_Parameters: function (ActionType, Layout_ID, DivID,
             Parameter_Name, Parameter_ID, Parameter_Type, Option_String,
            Procedure_Name_For_Dynamic_Options, Parameter_String, Default_Value, Dashboard_ID, Generated_HTML) {
            debugger;
            var deferred = $q.defer();

            var dataValue = JSON.stringify({
                'ActionType': ActionType, 'Layout_ID': Layout_ID, 'DivID': DivID,
                'Parameter_Name': Parameter_Name, 'Parameter_ID': Parameter_ID, 'Parameter_Type': Parameter_Type, 'Option_String': Option_String,
                'Procedure_Name_For_Dynamic_Options': Procedure_Name_For_Dynamic_Options, 'Parameter_String': Parameter_String, 'Default_Value': Default_Value, 'Dashboard_ID': Dashboard_ID, 'Generated_HTML': Generated_HTML
            });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Layout_Parameters', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        insert_update_Parameter_Types: function (ActionType, Parameter_Type_ID, Parameter_Type) {
            var deferred = $q.defer();

            var dataValue = JSON.stringify({
                'ActionType': ActionType, 'Parameter_Type_ID': Parameter_Type_ID, 'Parameter_Type': Parameter_Type
            });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Parameter_Types', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        insert_update_Layout_Elements: function (ActionType, Layout_ID, DivID, Graph_Type_ID, Graph_Properties_Json, ProcedureName, Parameter_String,
            Category_Field_Name, Calling_Type, Dashboard_ID) {
            var deferred = $q.defer();

            var dataValue = JSON.stringify({
                'ActionType': ActionType, 'Layout_ID': Layout_ID, 'DivID': DivID, 'Graph_Type_ID': Graph_Type_ID, 'Graph_Properties_Json': Graph_Properties_Json,
                'ProcedureName': ProcedureName, 'Parameter_String': Parameter_String, 'Category_Field_Name': Category_Field_Name, 'Calling_Type': Calling_Type,
                'Dashboard_ID': Dashboard_ID
            });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Layout_Elements', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },

        insert_update_Layout_Element_Columns: function (ActionType, Layout_ID, DivID, Column_Name, Bar_Color, Bar_Title, Text_Field, Dashboard_ID, Column_Style) {
            var deferred = $q.defer();

            var dataValue = JSON.stringify({
                'ActionType': ActionType, 'Layout_ID': Layout_ID, 'DivID': DivID, 'Column_Name': Column_Name, 'Bar_Color': Bar_Color,
                'Bar_Title': Bar_Title, 'Text_Field': Text_Field, 'Dashboard_ID': Dashboard_ID, 'Column_Style': Column_Style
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
        insert_update_Layout_Events: function (ActionType, Calling_Layout_ID, DivID, Called_Layout_ID, Column_Name, Dashboard_ID) {
            var deferred = $q.defer();

            var dataValue = JSON.stringify({
                ActionType: ActionType, Calling_Layout_ID: Calling_Layout_ID, DivID: DivID, Called_Layout_ID: Called_Layout_ID, Column_Name: Column_Name, Dashboard_ID: Dashboard_ID
            });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Layout_Events', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        insert_update_Dashboard_Dynamic_Table_Style: function (ActionType, Layout_ID, DivID,
            Header_Row, Header_Row_Color, Header_Font_Color, Header_Font_Weight,
            Footer_Row, Footer_Row_Color, Footer_Font_Color, Footer_Font_Weight,
            Banded_Row, Banded_Odd_Row_Color, Banded_Even_Row_Color,
            Row_Color, Font_Color, Font_Weight) {
            var deferred = $q.defer();

            var dataValue = JSON.stringify({
                ActionType: ActionType, Layout_ID: Layout_ID, DivID: DivID,
                Header_Row: Header_Row, Header_Row_Color: Header_Row_Color, Header_Font_Color: Header_Font_Color, Header_Font_Weight: Header_Font_Weight,
                Footer_Row: Footer_Row, Footer_Row_Color: Footer_Row_Color, Footer_Font_Color: Footer_Font_Color, Footer_Font_Weight: Footer_Font_Weight,
                Banded_Row: Banded_Row, Banded_Odd_Row_Color: Banded_Odd_Row_Color, Banded_Even_Row_Color: Banded_Even_Row_Color,
                Row_Color: Row_Color, Font_Color: Font_Color, Font_Weight: Font_Weight
            });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Dashboard_Dynamic_Table_Style', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },

         
        saveLayoutFilterData: function(EntityFeedChannelID, LoginFeedChannelID, Layout_ID, Dashboard_ID, DivID, Parameter_ID,value,ActionType) {
            var deferred = $q.defer();

            var dataValue = JSON.stringify({
                'EntityFeedChannelID': EntityFeedChannelID, 'LoginFeedChannelID': LoginFeedChannelID, 'Layout_ID': Layout_ID, 'Dashboard_ID': Dashboard_ID, 'DivID': DivID, 'Parameter_ID': Parameter_ID,'value':value,'ActionType': ActionType
            });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Layout_Parameters_Filter_Data', data: dataValue, async: true }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },

        // Add these new functions inside the return block of your DashboardsFactory
        // ... existing factory functions ...

        getLayoutParameters: function (ActionType, Layout_ID, Dashboard_ID) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({ 'ActionType': ActionType, 'Layout_ID': Layout_ID, 'Dashboard_ID': Dashboard_ID });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Layout_Parameters', data: dataValue }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },

        getLayoutElements: function (ActionType, Layout_ID, Dashboard_ID) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({ 'ActionType': ActionType, 'Layout_ID': Layout_ID, 'Dashboard_ID': Dashboard_ID });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Layout_Elements', data: dataValue }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },

        getLayoutElementColumns: function (ActionType, Layout_ID, Dashboard_ID) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({ 'ActionType': ActionType, 'Layout_ID': Layout_ID, 'Dashboard_ID': Dashboard_ID });
            $http({ method: 'POST', url: '/Dashboards/insert_update_Layout_Element_Columns', data: dataValue }).success(deferred.resolve).error(deferred.reject);
            return deferred.promise;
        },
        deleteLayoutParameter: function (layoutId, parameterId, dashboardId) {
            var deferred = $q.defer();
            var dataValue = JSON.stringify({
                ActionType: 'Delete',
                Layout_ID: layoutId,
                Parameter_ID: parameterId,
                Dashboard_ID: dashboardId
            });
            // We use the same server endpoint, just with ActionType 'Delete'
            $http({ method: 'POST', url: '/Dashboards/insert_update_Layout_Parameters', data: dataValue })
                .success(deferred.resolve)
                .error(deferred.reject);
            return deferred.promise;
        }


    }
})