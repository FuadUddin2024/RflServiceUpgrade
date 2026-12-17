    $(document).ready(function () {
        $('#locationTable').DataTable({
            pageLength: 5,
            lengthMenu: [5, 10, 25, 50],
            ordering: true,
            searching: true,
            paging: true,
            info: true,
            autoWidth: false,
            deferRender: true,   // only build table rows for the page being shown, not the whole result set
            processing: true,    // shows a "Processing..." indicator while the table (re)draws

            language: {
                processing: "Loading...",
                search: "🔍 Search:",
                lengthMenu: "Show _MENU_ entries",
                zeroRecords: "No matching locations found",
                info: "Showing _START_ to _END_ of _TOTAL_ locations",
                infoEmpty: "No data available"
            },

            columnDefs: [
                { orderable: false, targets: 5 } // action column
            ]
        });
    });

    function confirmDelete() {
        return confirm("⚠️ Are you sure you want to delete?");
    }

    $(document).on('click', '.assign-btn', function () {

        var id = $(this).data('id');

        $.ajax({
            url: '/ComplainList/GetAssignSingle',
            type: 'GET',
            data: { id: id },

            success: function (res) {

                debugger;
                console.log("Response:", res);

                if (!res || !res.complainList) {
                    alert("No data found");
                    return;
                }

                var data = res.complainList;

                console.log("Data:", data);

                // Inputs
                $('#txtTicketID').val(data.TicketID || '');
                $('#txtcustomername').val(data.CustomerName || '');
                $('#txtContactNumber').val(data.CustomerContactNo || '');
                $('#txtlocationname').val(data.CustomerAddress || '');
                $('#txtproductname').val(data.ProductName || '');

                // Dropdowns
                $('#txtStatusID').val(data.StatusId).trigger('change');
                $('#hiddenstatus').val(data.StatusId);

                $('#AssingedZonesupervisor').val(data.SupervisorId).trigger('change');
                $('#hiddensupervisor').val(data.SupervisorId);

                $('#txtCompany').val(data.CompanyId).trigger('change');
                $('#hiddenCompanyID').val(data.CompanyId);

                $('#AssingedZone').val(data.AssignZoneId).trigger('change');
                $('#hiddenZoneID').val(data.AssignZoneId);

                // Technician dropdown
                var ddl = $('#txtTechnician');

                ddl.empty();
                ddl.append('<option value="">Select Technician</option>');
				console.log("Technician List:", res.TechnicianList);
                if (res.TechnicianList && res.TechnicianList.length > 0) {

                    $.each(res.TechnicianList, function (i, item) {

                        ddl.append(
                            `<option value="${item.TechnicianId}">
                                ${item.TechnicianName}
                            </option>`
                        );

                    });

                    ddl.val(data.TechnicianId).trigger('change');
                }

                // Date
                if (data.FinishDate) {
                    $('#txtFinishDate').val(data.FinishDate.substring(0, 10));
                } else {
                    $('#txtFinishDate').val('');
                }

                $('#txtremark').val(data.Remarks || '');

                bootstrap.Modal
                    .getOrCreateInstance(
                        document.getElementById('assignModal')
                    )
                    .show();
            },

            error: function (xhr) {
                console.log(xhr);
                alert('Error: ' + xhr.responseText);
            }
        });

    });
    $(document).on('change', '#AssingedZone', function () {

          var zoneId = $(this).val();

          $.ajax({
              url: '/ComplainList/GetZoneWiseSupervisor',
              type: 'GET',
              data: { zoneId: zoneId },
              dataType: 'json',
              success: function (res) {

                  console.log(res);

                  var ddl = $('#AssingedZonesupervisor');
                  ddl.empty();
                  ddl.append('<option value="">Select Supervisor</option>');

                      $.each(res.SupervisorList, function (i, item) {

                          ddl.append(
                              '<option value="' + item.SupervisorId + '">' +
                              item.SupervisorName +
                              '</option>'
                          );
                      });
              },
              error: function (xhr) {
                  console.log(xhr.responseText);
              }
          });
      });
    $('#btnSaveAssign').click(function () {

        var errors = [];

        $('.text-danger').text('');

        if ($('#AssingedZone').val() == '') {
            errors.push('Assign Zone is required');
        }

        if ($('#AssingedZonesupervisor').val() == '') {
            errors.push('Supervisor is required');
        }

        if ($('#AssignModel_CompanyId').val() == '') {
            errors.push('Company is required');
        }

        if ($('#AssignModel_StatusId').val() == '') {
            errors.push('Status is required');
        }

        if ($('#AssignModel_FinishDate').val() == '') {
            errors.push('Finish Date is required');
        }
        if (errors.length > 0) {

            alert(errors.join('\n'));

            return false; // modal remains open
        }

        $('#myForm').submit();

    });
