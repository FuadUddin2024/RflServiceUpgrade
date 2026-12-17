using System.ComponentModel.DataAnnotations;

namespace CSWMS.Models.CommonModels
{
    public class CommonModelsViewModel
    {
        public FilteringOption FilteringOption { get; set; } = new FilteringOption();
        public ConstantValues ConstantParameters { get; set; } = new ConstantValues();  
    }
    public class FilteringOption
    {
        [Display(Name = "Start Date")]
        [Required(ErrorMessage = "Please Enter start Date")]
        public DateTime? StartDate { get; set; } = DateTime.Now.AddMonths(-1);
        [Display(Name = "End Date")]
        [Required(ErrorMessage = "Please Enter End Date")]
        public DateTime? EndDate { get; set; } = DateTime.Now;
        [Display(Name = "Status")]
        public int? StatusID { get; set; }
        [Display(Name = "Zone")]
        public int? ZoneID { get; set; }
    }
    public class ConstantValues
    {
        // Need To be changed the URL here  
        public readonly string _ImageAPIURL = "http://pmc.prangroup.com/AlphaCareAPI/";
        // Need to be changed the URL here 
    }
}
