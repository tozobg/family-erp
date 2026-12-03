window.addEventListener("load", () => {
    const qrCodeData = document.getElementById("qrCodeData");
    const qrCodeElement = document.getElementById("qrCode");

    if (!qrCodeData || !qrCodeElement || typeof QRCode === "undefined") {
        return;
    }

    const uri = qrCodeData.getAttribute("data-url");

    if (!uri) {
        return;
    }

    new QRCode(qrCodeElement, {
        text: uri,
        width: 180,
        height: 180
    });
});