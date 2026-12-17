/* =====================================================
   RFL E-Service - Common DataTable helper
   Put in: wwwroot/js/rfl-table.js
   Load in _Layout.cshtml AFTER jQuery and DataTables:
   <script src="~/js/rfl-table.js" asp-append-version="true"></script>

   Usage on any page:
   initRflTable('#myTable');
   initRflTable('#myTable', { pageLength: 25, columnDefs: [{ orderable: false, targets: 7 }] });
   ===================================================== */

(function (window, $) {
    'use strict';

    var defaults = {
        pageLength: 10,
        lengthMenu: [5, 10, 25, 50],
        ordering: true,
        searching: true,
        paging: true,
        info: true,
        autoWidth: false,
        responsive: true,
        language: {
            search: "Search:",
            searchPlaceholder: "Filter tickets...",
            lengthMenu: "Show _MENU_ entries",
            zeroRecords: "No matching locations found",
            info: "Showing _START_ to _END_ of _TOTAL_ locations",
            infoEmpty: "No data available",
            paginate: { previous: "Previous", next: "Next" }
        }
    };

    // Merges your page options over the defaults (language is merged too)
    window.initRflTable = function (selector, options) {
        var settings = $.extend(true, {}, defaults, options || {});
        return $(selector).DataTable(settings);
    };

})(window, jQuery);
