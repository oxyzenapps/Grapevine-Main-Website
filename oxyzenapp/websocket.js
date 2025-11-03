$(document).ready(function () {
    var remotevideowidth;
    var remotevideoheight;
    var recordvideo = document.createElement('video');
 
    //var videoWidth = document.getElementById('video-width').value || 320;
    //var videoHeight = document.getElementById('video-height').value || 240;

    recordvideo = mergeProps(recordvideo, {
        controls: true,
        muted: true,
        width: remotevideowidth,
        height: remotevideoheight
    });
    var w;
    window.onload = function () {
        var con = new Connection();
        con.say();
        var webcam = document.getElementById("webcam");
        var video = {
            frameRate: { max: 20 },
        }
        var constraints = {
            audio: true,
            video: video
        }
        //navigator.mediaDevices.getUserMedia(constraints).then(function (stream) {
        //    webcam.srcObject = stream;
        //    webcam.onloadedmetadata = function (e) {
        //        webcam.play();
        //    };
        //})
        $(document).on("click", "#sendButton", function () {
            
            w.send($("#inputMessage").val());
        });

        var recorder;
        var mediaRecorder;
        function StartRecording() {
            // Request access to the media devices
            var localstream = [];
            localstream.push(webcam.srcObject);
            var stream = "";

            stream = getMixedMultipleCameras(localstream);
            // Display a live preview on the video element of the page
            //setSrcObject(stream, recordvideo);

            // Start to display the preview on the video element
            // and mute the video to disable the echo issue !

            //recordvideo.play();
            //recordvideo.muted = true;

            // Initialize the recorder
            //recorder = new RecordRTCPromisesHandler(stream, {
            //    mimeType: 'video/webm',
            //    bitsPerSecond: 128000
            //});

            // Start recording the video
            mediaRecorder = new MediaRecorder(stream, {
                mimeType: 'video/webm;codecs=h264',
                audioBitsPerSecond: 64000,
                videoBitsPerSecond: 400000
            });
            //stream.getTracks().forEach(function (tracks) {
            //    console.log(tracks);
            //})
            mediaRecorder.start(1000);
            console.log(mediaRecorder.state);
            console.log("recorder started");
           
            
            mediaRecorder.addEventListener('dataavailable', e => {
                 //Then send the binary data via the WebSocket connection!
                let chunks = [];
                chunks.push(e.data);
                //var enc = stringToUint(JSON.stringify(e.data));
                if (isConnected) {
                    w.send(e.data);
                }
                
                //chunks.push(e.data);
            });
            mediaRecorder.ondataavailable = function (e) {
               // chunks.push(e.data);
            }

            mediaRecorder.onstop = function (e) {
                console.log("recorder stopped");

                //const clipName = prompt('Enter a name for your sound clip');

                const clipContainer = document.createElement('article');
                const clipLabel = document.createElement('p');
                const audio = document.createElement('video');
                const deleteButton = document.createElement('button');

                //const blob = new Blob(chunks, { 'type': 'video/mp4; codecs=opus' });
                //const blob = new Blob(chunks, { 'type': 'video/webm; codecs=opus' });
                //chunks = [];

                //const audioURL = window.URL.createObjectURL(blob);
                //audio.src = audioURL;
                //$("#logOutput").html(audio);
                //audio.play();


            }


        }
        function stringToUint(string) {
            var string = btoa(unescape(encodeURIComponent(string))),
                charList = string.split(''),
                uintArray = [];
            for (var i = 0; i < charList.length; i++) {
                uintArray.push(charList[i].charCodeAt(0));
            }
            return new Uint8Array(uintArray);
        }

        $(document).on("click", "#startrecording", function () {
         
            var message = $("#name").val();
            var count = $(this).attr("count");
            if (count == "0") {
                isConnected = false;
                createconnection();
                $(this).attr("count","1");
            }
        });
        var isConnected = false;
        let chunks1 = [];
        function createconnection() {
            url = "wss://www.grapevine.work/webSocketServer.ashx?chatName=52892";
            w = new WebSocket(url);
            //w.binaryType = "blob";
            w.onopen = function () {
                log("open web socket");
                //w.send("thank you for accepting this web socket request");
            }
            w.onmessage = function (e) {
                var msg=e.data.toString();
                if (msg == "52892 has connected") {
                    isConnected = true;
                    //StartRecording();
                }
                else {
                   
                    chunks1.push(e.data);


                   
                }
                log(e.data.toString());
                return false;
            }
            w.onclose = function (e) {
                log("closed");
              
            }
            w.onerror = function (e) {
                log("error");
            }
        }
        $(document).on("click", "#stoprecording", function () {
            //StopeRecording();
            w.close();
            const audio = document.createElement('video');
            //const blob = new Blob(chunks, { 'type': 'video/mp4; codecs=opus' });
            const blob = new Blob(chunks1, { 'type': 'video/webm; codecs=opus' });
            chunks1 = [];

            const audioURL = window.URL.createObjectURL(blob);
            audio.src = audioURL;
            $("#logOutput").html(audio);
            audio.play();
        })
        function StopeRecording() {
            mediaRecorder.stop();
            console.log(mediaRecorder.state);
            console.log("recorder stopped");

        }
        function getMixedMultipleCameras(cameraStream) {
            var mixer;
            mixer = new MultiStreamsMixer(cameraStream);
            mixer.frameInterval = 1;
            mixer.startDrawingFrames();
            return mixer.getMixedStream();
            //myVideoRinger.srcObject = mixer.getMixedStream();
        }
        function setSrcObject(stream, element) {
            if ('srcObject' in element) {
                element.srcObject = stream;
            } else if ('mozSrcObject' in element) {
                element.mozSrcObject = stream;
            } else {
                element.srcObject = stream;
            }
        }
    }
    function log(s) {
        $("#logOutput").after("<p>" + s + "</p>");
       
    }

})