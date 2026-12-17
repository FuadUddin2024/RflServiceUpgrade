using CSWMS.Models.CommonModels;
using CSWMS.Models.ReportModels;

namespace CSWMS.Models.ViewModel
{
    public class ReportManagementViewModel
    {
        // Filtering Optrions start
        public List<StatusModel> StatusList { get; set; } = new List<StatusModel>();
        public List<ZoneModel> ZoneList { get; set; } = new List<ZoneModel>();
        // Filtering Optrions End

        public CommonModelsViewModel CommonOptions { get; set; } = new CommonModelsViewModel();
        public List<FeedbackWorkingDaysModel> FeedbackWorkingDays { get; set; }=new List<FeedbackWorkingDaysModel>();
        public List<PendingComplainModel> PendingComplainReport { get; set; } = new List<PendingComplainModel>();
    }

}
