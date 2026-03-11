document.getElementById("btnExport").addEventListener("click", generatePDF);

async function generatePDF() {
    const { jsPDF } = window.jspdf;
    var pdf = new jsPDF('p', 'pt', 'a4');

    var element = document.getElementById("exportArea");

    await html2canvas(element, { scale: 2 }).then(canvas => {
        var imgData = canvas.toDataURL('image/png');
        var imgWidth = 555;
        var pageHeight = 780;
        var imgHeight = canvas.height * imgWidth / canvas.width;
        var heightLeft = imgHeight;
        var position = 15;

        pdf.addImage(imgData, 'PNG', 20, position, imgWidth, imgHeight);
        heightLeft -= pageHeight;

        while (heightLeft > 0) {
            pdf.addPage();
            position = 15 - heightLeft;
            pdf.addImage(imgData, 'PNG', 20, position, imgWidth, imgHeight);
            heightLeft -= pageHeight;
        }

        pdf.save("fayda-user-info.pdf");
    });
}
