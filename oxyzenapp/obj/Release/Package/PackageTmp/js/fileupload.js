(function () {
    var _URL = window.URL || window.webkitURL;
    // getElementById
    function $id(id) {
        return document.getElementById(id);
    }


    // output information
    function Output(msg) {
        var m = $id("uploadimage");
        var s = $("#uploadimage").find('img');
        if (s.length > 0) {
            $("#uploadimage").find('img').remove();

        }

        m.innerHTML = msg + m.innerHTML;
    }


    // file drag hover
    function FileDragHover(e) {
        e.stopPropagation();
        e.preventDefault();
        e.target.className = (e.type == "dragover" ? "hover" : "");
    }


    // file selection
    function FileSelectHandler(e) {


        // cancel event and hover styling
        FileDragHover(e);

        // fetch FileList object
        var files = e.target.files || e.dataTransfer.files;

        // process all File objects
        for (var i = 0, f; f = files[i]; i++) {
            ParseFile(f);
            UploadFile(f);
        }
        $(this).addClass("inputfile inputfile-1");

        $(this).next().show();
    }
    function FileSelectHandler1(e) {


        // cancel event and hover styling
        FileDragHover(e);

        // fetch FileList object
        var files = e.target.files || e.dataTransfer.files;

        // process all File objects
        for (var i = 0, f; f = files[i]; i++) {
            ParseFile1(f, files);
            UploadFile(f);
        }
        var Findi = $(this).parent().parent().parent().parent().children(0).children(0);
        Findi.css("color", "#ea9f2b");
        $(this).addClass("inputfile inputfile-1");
        $(this).next().show();
    }
    function FileSelectHandler2(e) {


        // cancel event and hover styling
        FileDragHover(e);

        // fetch FileList object
        var files = e.target.files || e.dataTransfer.files;

        // process all File objects
        for (var i = 0, f; f = files[i]; i++) {
            ParseFile2(f, files);
            UploadFile(f);
        }
        $(this).addClass("inputfile inputfile-1");
        var Findi = $(this).parent().parent().parent().parent().children(0).children(0);
        Findi.css("color", "#ea9f2b");
        $(this).next().show();
    }
    function FileSelectHandler3(e) {


        // cancel event and hover styling
        FileDragHover(e);

        // fetch FileList object
        var files = e.target.files || e.dataTransfer.files;

        // process all File objects
        for (var i = 0, f; f = files[i]; i++) {
            ParseFile3(f, files);
            UploadFile(f);
        }
        $(this).addClass("inputfile inputfile-1");
        var Findi = $(this).parent().parent().parent().parent().children(0).children(0);
        Findi.css("color", "#ea9f2b");
        $(this).next().show();
    }
    function FileSelectHandler4(e) {


        // cancel event and hover styling
        FileDragHover(e);

        // fetch FileList object
        var files = e.target.files || e.dataTransfer.files;

        // process all File objects
        for (var i = 0, f; f = files[i]; i++) {
            ParseFile4(f, files);
            UploadFile(f);
        }
        $(this).addClass("inputfile inputfile-1");
        var Findi = $(this).parent().parent().parent().parent().children(0).children(0);
        Findi.css("color", "#ea9f2b");
        $(this).next().show();
    }
    function FileSelectHandler5(e) {


        // cancel event and hover styling
        FileDragHover(e);

        // fetch FileList object
        var files = e.target.files || e.dataTransfer.files;

        // process all File objects
        for (var i = 0, f; f = files[i]; i++) {
            ParseFile5(f, files);
            UploadFile(f);
        }
        $(this).addClass("inputfile inputfile-1");
        var Findi = $(this).parent().parent().parent().parent().children(0).children(0);
        Findi.css("color", "#ea9f2b");
        $(this).next().show();
    }


    function ParseFile(file) {




        img = new Image();
        img.onload = function () {
            $("#fileselect4").addClass("inputfile inputfile-1");
            if (file.type.indexOf("image") == 0) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $("#profile").attr("src", e.target.result);

                }
                reader.readAsDataURL(file);
            }

            // display text
            if (file.type.indexOf("text") == 0) {
                var reader = new FileReader();
                reader.onload = function (e) {

                }
                reader.readAsText(file);
            }


        };
        img.onerror = function () {

        };
        img.src = _URL.createObjectURL(file);






        // display an image


    }
    function ParseFile1(file, files) {




        img = new Image();
        img.onload = function () {

            if (file.type.indexOf("image") == 0) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $("#panimage").attr("src", e.target.result);

                }
                reader.readAsDataURL(file);

                if (files.length > 0) {
                    if (window.FormData !== undefined) {
                        var data = new FormData();
                        for (var x = 0; x < files.length; x++) {
                            data.append("file" + x, files[x]);
                        }


                    } else {
                        alert("This browser doesn't support HTML5 file uploads!");
                    }
                }


            }

            // display text
            if (file.type.indexOf("text") == 0) {
                var reader = new FileReader();
                reader.onload = function (e) {

                }
                reader.readAsText(file);
            }


        };
        img.onerror = function () {

        };
        img.src = _URL.createObjectURL(file);






        // display an image


    }
    function ParseFile2(file, files) {




        img = new Image();
        img.onload = function () {

            if (file.type.indexOf("image") == 0) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $("#aadharimage").attr("src", e.target.result);

                }
                reader.readAsDataURL(file);

                if (files.length > 0) {
                    if (window.FormData !== undefined) {
                        var data = new FormData();
                        for (var x = 0; x < files.length; x++) {
                            data.append("file" + x, files[x]);
                        }


                    } else {
                        alert("This browser doesn't support HTML5 file uploads!");
                    }
                }


            }

            // display text
            if (file.type.indexOf("text") == 0) {
                var reader = new FileReader();
                reader.onload = function (e) {

                }
                reader.readAsText(file);
            }


        };
        img.onerror = function () {

        };
        img.src = _URL.createObjectURL(file);






        // display an image


    }
    function ParseFile3(file, files) {
        img = new Image();
        img.onload = function () {

            if (file.type.indexOf("image") == 0) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $("#passportimage").attr("src", e.target.result);

                }
                reader.readAsDataURL(file);

                if (files.length > 0) {
                    if (window.FormData !== undefined) {
                        var data = new FormData();
                        for (var x = 0; x < files.length; x++) {
                            data.append("file" + x, files[x]);
                        }


                    } else {
                        alert("This browser doesn't support HTML5 file uploads!");
                    }
                }


            }

            // display text
            if (file.type.indexOf("text") == 0) {
                var reader = new FileReader();
                reader.onload = function (e) {

                }
                reader.readAsText(file);
            }


        };
        img.onerror = function () {

        };
        img.src = _URL.createObjectURL(file);






        // display an image


    }
    function ParseFile4(file, files) {




        img = new Image();
        img.onload = function () {

            if (file.type.indexOf("image") == 0) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $("#licenseimage").attr("src", e.target.result);

                }
                reader.readAsDataURL(file);

                if (files.length > 0) {
                    if (window.FormData !== undefined) {
                        var data = new FormData();
                        for (var x = 0; x < files.length; x++) {
                            data.append("file" + x, files[x]);
                        }


                    } else {
                        alert("This browser doesn't support HTML5 file uploads!");
                    }
                }


            }

            // display text
            if (file.type.indexOf("text") == 0) {
                var reader = new FileReader();
                reader.onload = function (e) {

                }
                reader.readAsText(file);
            }


        };
        img.onerror = function () {

        };
        img.src = _URL.createObjectURL(file);






        // display an image


    }
    function ParseFile5(file, files) {

        img = new Image();
        img.onload = function () {

            if (file.type.indexOf("image") == 0) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $("#votersimage").attr("src", e.target.result);

                }
                reader.readAsDataURL(file);

                if (files.length > 0) {
                    if (window.FormData !== undefined) {
                        var data = new FormData();
                        for (var x = 0; x < files.length; x++) {
                            data.append("file" + x, files[x]);
                        }


                    } else {
                        alert("This browser doesn't support HTML5 file uploads!");
                    }
                }


            }

            // display text
            if (file.type.indexOf("text") == 0) {
                var reader = new FileReader();
                reader.onload = function (e) {

                }
                reader.readAsText(file);
            }


        };
        img.onerror = function () {

        };
        img.src = _URL.createObjectURL(file);






        // display an image


    }
    // output File



    // upload JPEG files
    function UploadFile(file) {

        // following line is not necessary: prevents running on SitePoint servers
        if (location.host.indexOf("sitepointstatic") >= 0) return

        var xhr = new XMLHttpRequest();
        if (xhr.upload && file.type == "image/jpeg") {

            // create progress bar



            // progress bar
            xhr.upload.addEventListener("progress", function (e) {
                var pc = parseInt(100 - (e.loaded / e.total * 100));
                progress.style.backgroundPosition = pc + "% 0";
            }, false);

            // file received/failed
            xhr.onreadystatechange = function (e) {
                if (xhr.readyState == 4) {
                    progress.className = (xhr.status == 200 ? "success" : "failure");
                }
            };

            // start upload
            //xhr.open("POST", $id("upload").action, true);
            //xhr.setRequestHeader("X_FILENAME", file.name);
            //xhr.send(file);

        }

    }




    // initialize
    function Init() {

        var fileselect = $id("fileselect4");
        var fileselect1 = $id("fileIncome");
        var fileselect2 = $id("fileaadhar");
        var fileselect3 = $id("filepassport");
        var fileselect4 = $id("fileLicense");
        var fileselect5 = $id("fileVoters");


        if (fileselect != null) {
            fileselect.addEventListener("change", FileSelectHandler, false);
        }
        if (fileselect1 != null) {
            fileselect1.addEventListener("change", FileSelectHandler1, false);
        }
        if (fileselect2 != null) {
            fileselect2.addEventListener("change", FileSelectHandler2, false);
        }
        if (fileselect3 != null) {
            fileselect3.addEventListener("change", FileSelectHandler3, false);
        }
        if (fileselect4 != null) {
            fileselect4.addEventListener("change", FileSelectHandler4, false);
        }
        if (fileselect5 != null) {
            fileselect5.addEventListener("change", FileSelectHandler5, false);
        }
        // file select







    }

    // call initialization file
    if (window.File && window.FileList && window.FileReader) {
        Init();
    }







})();