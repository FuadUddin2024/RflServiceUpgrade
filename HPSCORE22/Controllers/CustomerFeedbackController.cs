using CSWMS.CommonMethod;
using CSWMS.Interface;
using CSWMS.Models;
using CSWMS.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace CSWMS.Controllers
{
    public class CustomerFeedbackController : Controller
    {
        public readonly ICustomerFeedbackRepository _CustomerFeedbackRepository;
        public readonly ICommonMethod _AllCommonMethod;
        public CustomerFeedbackController(ICustomerFeedbackRepository CustomerFeedbackRepository, ICommonMethod AllCommonMethod) 
        {
            _CustomerFeedbackRepository = CustomerFeedbackRepository;
            _AllCommonMethod = AllCommonMethod;
        }
        public IActionResult CustomerQuestions(string id)
        {
            CustomerFeedbackViewModel viewModel = new CustomerFeedbackViewModel();
            viewModel.TicketID = _CustomerFeedbackRepository.GetHashCodeTicket(id);
            viewModel.CustomerQuestion = _CustomerFeedbackRepository.GetAllCustomerQuestion();
            return View("~/Views/CustomerFeedback/CustomerQuestions.cshtml", viewModel);
        }
        [HttpPost]
        public IActionResult SaveCustomerQuestions(List<customerFeedbackReivew> feedbacks, string reviewscore,string commenttext,int TicketID)
        {
            CustomerFeedbackViewModel viewModel = new CustomerFeedbackViewModel();
            foreach (var feedback in feedbacks)
            {
                var CustomerAnswer = new customerFeedbackReivew()
                {
                    QuestionID = feedback.QuestionID,
                    Answers = feedback.Answers,
                    TicketID= feedback.TicketID
                };
                _CustomerFeedbackRepository.InserQuestionAns(CustomerAnswer);
            }
            var isUpdated = _CustomerFeedbackRepository.UpdateFeedBack(TicketID, reviewscore, commenttext);
            if (isUpdated)
            {
                ViewBag.IsSubmitted = true;
            }
            viewModel.TicketID = TicketID.ToString();
            viewModel.CustomerQuestion = _CustomerFeedbackRepository.GetAllCustomerQuestion();
            return View("~/Views/CustomerFeedback/CustomerQuestions.cshtml", viewModel);
        }
    }
}
