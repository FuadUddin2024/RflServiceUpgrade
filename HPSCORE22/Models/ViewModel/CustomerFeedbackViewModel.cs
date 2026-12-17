namespace CSWMS.Models.ViewModel
{
    public class CustomerFeedbackViewModel
    {
        public string? TicketID { get; set; }
        public List<CustomerFeedbackModel> CustomerQuestion { get; set; }
        public List<customerFeedbackReivew> AllReviewAns { get; set; }
    }
}
