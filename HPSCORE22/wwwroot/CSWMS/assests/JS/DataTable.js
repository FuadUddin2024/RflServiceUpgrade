$(document).ready(function () {

    if (!$('#locationTable').length) return;

    var table = $('#locationTable').DataTable({
        // B = buttons (hidden, triggered by our custom buttons), r = processing, t = table, i = info, p = pagination
        dom: 'Brtip',
        buttons: [
            { extend: 'excelHtml5', title: 'Generated Complain List' },
            { extend: 'pdfHtml5', title: 'Generated Complain List', orientation: 'landscape' },
            { extend: 'print', title: 'Generated Complain List' }
        ],

        pageLength: 10,
        lengthMenu: [5, 10, 25, 50],
        ordering: true,
        searching: true,
        paging: true,
        info: true,
        autoWidth: false,
        responsive: true,

        language: {
            zeroRecords: "No matching Data found",
            info: "Showing _START_ to _END_ of _TOTAL_ Data",
            infoEmpty: "No data available",
            paginate: { previous: "&lsaquo; Prev", next: "Next &rsaquo;" }
        }
    });

    // ---- Custom toolbar wiring ----
    $('#tblSearch').on('keyup input', function () { table.search(this.value).draw(); });
    $('#tblLength').on('change', function () { table.page.len(+this.value).draw(); });

    $('#btnExcel').on('click', function () { table.button('.buttons-excel').trigger(); });
    $('#btnPdf').on('click', function () { table.button('.buttons-pdf').trigger(); });
    $('#btnPrint').on('click', function () { table.button('.buttons-print').trigger(); });

    // "10 of 148 Items" chip
    function updateChip() {
        var info = table.page.info();
        var shown = info.end - info.start;
        $('#tblDisplaying').text(shown + ' of ' + info.recordsDisplay + ' Items');
    }
    table.on('draw', updateChip);
    updateChip();
});

function confirmDelete() {
    return confirm("⚠️ Are you sure you want to delete?");
}