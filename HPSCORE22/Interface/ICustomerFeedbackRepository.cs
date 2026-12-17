using CSWMS.Models;

namespace CSWMS.Interface
{
    public interface ICustomerFeedbackRepository
    {
        public List<CustomerFeedbackModel> GetAllCustomerQuestion();
        public void InserQuestionAns(customerFeedbackReivew Review);
        public bool UpdateFeedBack(int TickedID,string Rating,string Reviews);
        public string GetHashCodeTicket(string Hashcode);
    }
}
