using ClosedXML.Excel;
using CSWMS.Models.ReportModels;
using CSWMS.Models.ViewModel;
using CSWMS.Repositories;
using Microsoft.AspNetCore.Mvc;
using QCMS.Repositories;
using System.Composition;

namespace CSWMS.Controllers
{
    public class ReportManagementController : Controller
    {
        private readonly ReportManagementRepository _reportManagementRepository;
        private readonly ZoneRepository _ZoneDetails;
        private readonly Repositories.StatusRepository _StatusDetails;
        public ReportManagementController(ReportManagementRepository reportManagementRepository, ZoneRepository zoneDetails, Repositories.StatusRepository statusDetails)
        {
            _reportManagementRepository = reportManagementRepository;
            _ZoneDetails = zoneDetails;
            _StatusDetails = statusDetails;
        }
        // working days report start
        public IActionResult FeedbackReportAllZoneWorkingDays()
        {
            ReportManagementViewModel reportIntial = new ReportManagementViewModel();
            reportIntial.ZoneList = _ZoneDetails.GetALlZoneistForAssing().ToList();
            reportIntial.StatusList = _StatusDetails.GetALLStatus().ToList();
            return View("~/Views/ReportManagement/FeedbackReportAllZoneWorkingDays.cshtml", reportIntial);
        }
        [HttpPost]
        public IActionResult FeedbackReportAllZoneWorkingDays(ReportManagementViewModel FilteringData)
        {
            ReportManagementViewModel Filteringvalue = new ReportManagementViewModel();
            if (FilteringData.CommonOptions.FilteringOption.StartDate != null)
            {
                if (FilteringData.CommonOptions.FilteringOption.EndDate != null)
                {
                    Filteringvalue.FeedbackWorkingDays = _reportManagementRepository.FeedbackdataWorkingDays(FilteringData.CommonOptions.FilteringOption).ToList();
                    if (Filteringvalue.FeedbackWorkingDays.Count == 0)
                    {
                        TempData["ERRORMSG"] = "No Data Found";
                        return View("~/Views/ReportManagement/FeedbackReportAllZoneWorkingDays.cshtml");
                    }
                    else
                    {
                        return View("~/Views/ReportManagement/FeedbackReportAllZoneWorkingDays.cshtml", Filteringvalue);
                    }
                }
                else
                {
                    TempData["ERRORMSG"] = "Enter End Date";
                }
            }
            else
            {
                TempData["ERRORMSG"] = "Enter Start Date";
            }
            return View("~/Views/ReportManagement/FeedbackReportAllZoneWorkingDays.cshtml");
        }
        // working days report end

        // Complain  report start
        public IActionResult ComplainReport()
        {
            ReportManagementViewModel reportIntial = new ReportManagementViewModel();
            reportIntial.StatusList = _StatusDetails.GetALLStatus().ToList();
            return View("~/Views/ReportManagement/ComplainReport.cshtml", reportIntial);
        }
        [HttpPost]
        public IActionResult ComplainReportsSubmit(ReportManagementViewModel FilteringData)
        {
            ReportManagementViewModel Filteringvalue = new ReportManagementViewModel();
            if (FilteringData.CommonOptions.FilteringOption.StartDate != null)
            {
                if (FilteringData.CommonOptions.FilteringOption.EndDate != null)
                {
                    Filteringvalue.PendingComplainReport = _reportManagementRepository.PendingComplainReport(FilteringData.CommonOptions.FilteringOption).ToList();
                    if (Filteringvalue.PendingComplainReport.Count == 0)
                    {
                        TempData["ERRORMSG"] = "No Data Found";
                        return View("~/Views/ReportManagement/ComplainReport.cshtml");
                    }
                    else
                    {
                        return View("~/Views/ReportManagement/ComplainReport.cshtml", Filteringvalue);
                    }
                }
                else
                {
                    TempData["ERRORMSG"] = "Enter End Date";
                }
            }
            else
            {
                TempData["ERRORMSG"] = "Enter Start Date";
            }
            return View("~/Views/ReportManagement/ComplainReport.cshtml");
        }

        // ================= ADDED: Excel downloads start =================

        // Complain report -> Excel (same filter as ComplainReportsSubmit, no table loaded)
        [AcceptVerbs("GET", "POST")]
        public IActionResult ComplainReportExcel(ReportManagementViewModel FilteringData)
        {
            var f = FilteringData?.CommonOptions?.FilteringOption;
            if (f == null || f.StartDate == null) return ExcelMessage("Enter Start Date");
            if (f.EndDate == null) return ExcelMessage("Enter End Date");

            var data = _reportManagementRepository.PendingComplainReport(f).ToList();
            if (data.Count == 0) return ExcelMessage("No Data Found");

            var cols = ColumnsFor(data)
                .Add("Complain Date", x => x.EntryDate)
                .Add("Complain Status", x => x.StatusName)
                .Add("Ticket ID", x => x.TicketID)
                .Add("Customer Name", x => x.CustomerName)
                .Add("Contact No", x => x.ContactNo)
                .Add("Location", x => x.Location)
                .Add("Product Name", x => x.ProductName)
                .Add("Problem Name", x => x.ProblemName)
                .Add("Assign Zone", x => x.ZoneName)
                .Add("Assign Person", x => x.TechnicianName)
                .Add("Staff ID", x => x.HRISStaffID)
                .Add("Product Qty", x => x.ProductQty)
                .Add("Duration(Day)", x => x.Duration)
                .Add("Remarks", x => x.Remarks);

            return ExcelFile(data,
                $"ComplainReport_{f.StartDate:yyyyMMdd}_{f.EndDate:yyyyMMdd}",
                "Complain Report For All Zone",
                $"From {f.StartDate:dd-MMM-yyyy} to {f.EndDate:dd-MMM-yyyy}",
                cols);
        }

        // Feedback working days report -> Excel (same filter as FeedbackReportAllZoneWorkingDays POST)
        [AcceptVerbs("GET", "POST")]
        public IActionResult FeedbackReportAllZoneWorkingDaysExcel(ReportManagementViewModel FilteringData)
        {
            var f = FilteringData?.CommonOptions?.FilteringOption;
            if (f == null || f.StartDate == null) return ExcelMessage("Enter Start Date");
            if (f.EndDate == null) return ExcelMessage("Enter End Date");

            var data = _reportManagementRepository.FeedbackdataWorkingDays(f).ToList();
            if (data.Count == 0) return ExcelMessage("No Data Found");

            var cols = ColumnsFor(data)
                .Add("Entry Date", x => x.EntryDate)
                .Add("Ticket ID", x => x.TicketID)
                .Add("Customer Name", x => x.CustomerName)
                .Add("Contact No", x => x.CustomerContactNo)
                .Add("Location", x => x.CustomerAddress)
                .Add("Class Name", x => x.ItemName)
                .Add("Product Name", x => x.ProductName)
                .Add("Product Qty", x => x.ProductQty)
                .Add("ComType Name", x => x.ComTypeName)
                .Add("Main Problem", x => x.ProblemName)
                .Add("Sub Problem", x => x.SubProblem)
                .Add("Model Name", x => x.PrModelName)
                .Add("Model Code", x => x.ModelCode)
                .Add("Serial No", x => AsText(x.SerialNo))
                .Add("Assign Zone", x => x.ZoneName)
                .Add("Assign Person", x => x.TechnicianName)
                .Add("Staff ID", x => x.HRISStaffID)
                .Add("Working Date", x => x.WorkingDate)
                .Add("Status", x => x.StatusName)
                .Add("Used Spare Parts", x => x.UsedSpareParts)
                .Add("Main Solved By", x => x.SolvedBy)
                .Add("Tech1 StaffId", x => x.Tech1StaffId)
                .Add("Solved By", x => x.SolvedBy1)
                .Add("Tech2 StaffId", x => x.Tech2StaffId)
                .Add("Assist1", x => x.SolvedBy2)
                .Add("Tech3 StaffId", x => x.Tech3StaffId)
                .Add("Assist2", x => x.SolvedBy3)
                .Add("Duration (Day)", x => x.Duration)
                .Add("Remarks", x => x.Remarks)
                .Add("Purchase Date", x => x.PurchaseDate)
                .Add("Warranty Status", x => x.WaName)
                .Add("Trxn Id", x => x.TransactionId)
                .Add("Bill Amount", x => x.BillAmount)
                .Add("Real Time Used Days", x => x.ActiveDuration);

            return ExcelFile(data,
                $"FeedbackWorkingDays_{f.StartDate:yyyyMMdd}_{f.EndDate:yyyyMMdd}",
                "Feedback Report For All Zone Working Days Wise",
                $"From {f.StartDate:dd-MMM-yyyy} to {f.EndDate:dd-MMM-yyyy}",
                cols);
        }

        // Shows a popup message and goes back to the report page (inputs stay filled)
        private ContentResult ExcelMessage(string message)
        {
            var safe = System.Text.Encodings.Web.JavaScriptEncoder.Default.Encode(message);
            return Content($"<script>alert('{safe}');history.back();</script>", "text/html");
        }

        // Lets the compiler pick the row type from the list, so no model class name is needed
        private static ExcelColumns<T> ColumnsFor<T>(IEnumerable<T> rows) => new ExcelColumns<T>();

        // ---------- Common Excel builder (reusable by every report in this controller) ----------

        // One column: header text + how to read the value + optional Excel format
        private class ExcelColumn<T>
        {
            public ExcelColumn(string header, Func<T, object?> value, string? format)
            {
                Header = header;
                Value = value;
                Format = format;
            }
            public string Header { get; }
            public Func<T, object?> Value { get; }
            public string? Format { get; }
        }

        // Fluent list: ColumnsFor(data).Add("Ticket ID", x => x.TicketID).Add(...)
        private class ExcelColumns<T> : List<ExcelColumn<T>>
        {
            public ExcelColumns<T> Add(string header, Func<T, object?> value, string? format = null)
            {
                base.Add(new ExcelColumn<T>(header, value, format));
                return this;
            }
        }

        // Builds the .xlsx and returns it as a download
        private IActionResult ExcelFile<T>(IEnumerable<T> rows, string fileName,
            string? title, string? subtitle, ExcelColumns<T> columns, bool addSerialNo = true)
        {
            try
            {
                int offset = addSerialNo ? 1 : 0;
                int totalCols = columns.Count + offset;

                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("Report");
                int row = 1;

                if (!string.IsNullOrWhiteSpace(title))
                {
                    ws.Cell(row, 1).Value = title;
                    ws.Range(row, 1, row, totalCols).Merge().Style.Font.SetBold().Font.SetFontSize(14);
                    row++;
                }
                if (!string.IsNullOrWhiteSpace(subtitle))
                {
                    ws.Cell(row, 1).Value = subtitle;
                    ws.Range(row, 1, row, totalCols).Merge().Style.Font.SetItalic().Font.SetFontColor(XLColor.Gray);
                    row++;
                }
                if (row > 1) row++; // blank line before header

                // Header
                int headerRow = row;
                if (addSerialNo) ws.Cell(headerRow, 1).Value = "SL";
                for (int c = 0; c < columns.Count; c++)
                    ws.Cell(headerRow, c + 1 + offset).Value = columns[c].Header;

                ws.Range(headerRow, 1, headerRow, totalCols).Style
                  .Font.SetBold()
                  .Font.SetFontColor(XLColor.White)
                  .Fill.SetBackgroundColor(XLColor.FromHtml("#1F4E78"));

                // Data
                row = headerRow + 1;
                int sl = 1;
                foreach (var item in rows)
                {
                    if (addSerialNo) ws.Cell(row, 1).Value = sl++;
                    for (int c = 0; c < columns.Count; c++)
                        WriteExcelCell(ws.Cell(row, c + 1 + offset), columns[c].Value(item), columns[c].Format);
                    row++;
                }

                var range = ws.Range(headerRow, 1, Math.Max(row - 1, headerRow), totalCols);
                range.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                           .Border.SetInsideBorder(XLBorderStyleValues.Thin);
                range.SetAutoFilter();
                ws.SheetView.FreezeRows(headerRow);
                ws.Columns().AdjustToContents(8, 60);

                using var ms = new MemoryStream();
                wb.SaveAs(ms);

                if (!fileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                    fileName += ".xlsx";
                return File(ms.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                return ExcelMessage("Excel could not be created: " + ex.Message);
            }
        }

        private static void WriteExcelCell(IXLCell cell, object? value, string? format)
        {
            switch (value)
            {
                case null:
                    return;
                case DateTime d:
                    cell.Value = d;
                    cell.Style.DateFormat.Format = format ?? "dd-MMM-yyyy";
                    return;
                case decimal m:
                    // Shown exactly as the system value (1 stays 1, 1500 stays 1500, 2.5 stays 2.5)
                    cell.Value = m;
                    if (format != null) cell.Style.NumberFormat.Format = format;
                    return;
                case int or long or short or byte:
                    // Long numbers (serial no, IMEI, account no...) go in as text,
                    // otherwise Excel shows them as 2.50222E+15 and rounds the last digits
                    if (Math.Abs(Convert.ToDecimal(value)) >= 100000000000m)
                    {
                        WriteText(cell, value.ToString());
                        return;
                    }
                    cell.Value = Convert.ToDouble(value);
                    if (format != null) cell.Style.NumberFormat.Format = format;
                    return;
                case double or float:
                    cell.Value = Convert.ToDouble(value);
                    if (format != null) cell.Style.NumberFormat.Format = format;
                    return;
                case bool b:
                    WriteText(cell, b ? "Yes" : "No");
                    return;
                default:
                    // All strings stay exactly as they are: keeps leading zeros (00863190)
                    // and full long numbers (2604281462368249)
                    WriteText(cell, value.ToString());
                    return;
            }
        }

        // Writes a value as real Excel text (cell format "@"), never converted to a number
        private static void WriteText(IXLCell cell, string? text)
        {
            cell.Style.NumberFormat.Format = "@";
            cell.SetValue(text ?? string.Empty);
        }

        // Turns any value into plain text exactly as the system has it:
        // no E+15, no rounding, no extra trailing zeros (2602051048314650.00 -> 2602051048314650)
        // Use in a column like: .Add("Serial No", x => AsText(x.SerialNo))
        private static string? AsText(object? value)
        {
            switch (value)
            {
                case null:
                    return null;
                case decimal d:
                    return d.ToString("0.############################", System.Globalization.CultureInfo.InvariantCulture);
                case double db:
                    return db.ToString("0.###############", System.Globalization.CultureInfo.InvariantCulture);
                case float fl:
                    return fl.ToString("0.#######", System.Globalization.CultureInfo.InvariantCulture);
                default:
                    return value.ToString()?.Trim();
            }
        }

        // ================= ADDED: Excel downloads end =================

    }
}

