namespace CSWMS.Models
{
    public class CustomerFeedbackModel
    {
        public int CustomerQuestionID { get; set; }
        public string? CustomerQuestion { get; set; }
        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
    }
    public class customerFeedbackReivew
    {
        public int CustomerAnsID { get; set; }
        public int QuestionID { get; set; }
        public string? Answers { get; set; }
        public int TicketID { get; set; }
    }
}
