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
            ReportManagementViewModel Filteringvalue= new ReportManagementViewModel();
            if (FilteringData.CommonOptions.FilteringOption.StartDate != null)
            {
                if(FilteringData.CommonOptions.FilteringOption.EndDate != null)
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

    }
}

