const video = document.getElementById("video");

document.getElementById("startCamera").onclick = async () => {

    const stream = await navigator.mediaDevices.getUserMedia({
    video: {
        facingMode: {
            ideal: "environment"
        }
    },
    audio: false
})
.then(function(stream) {
    video.srcObject = stream;
})
.catch(function(err) {
    console.log(err);
});

    video.srcObject = stream;
};

document.getElementById("capture").onclick = () => {

    const canvas=document.getElementById("canvas");

    const ctx=canvas.getContext("2d");

    canvas.width=video.videoWidth;
    canvas.height=video.videoHeight;

    ctx.drawImage(video,0,0);

    document.getElementById("result").innerHTML =
    "✅ Image captured successfully!";
};