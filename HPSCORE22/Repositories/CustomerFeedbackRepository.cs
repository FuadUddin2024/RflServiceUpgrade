using CSWMS.Interface;
using CSWMS.Models;
using CSWMS.Utility;
using QCMS.Services;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CSWMS.Repositories
{
    public class CustomerFeedbackRepository: ICustomerFeedbackRepository
    {
        private readonly DatabaseService _db;

        public CustomerFeedbackRepository(DatabaseService db)
        {
            _db = db;
        }

        public List<CustomerFeedbackModel> GetAllCustomerQuestion()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = _db.GetConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("SP_GET_ACTIVE_CUSTOMER_FEEDBACK_QUESTIONS", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 300;

                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return ExtractData.Convert<CustomerFeedbackModel>(dt).ToList();
        }
        public void InserQuestionAns(customerFeedbackReivew Review)
        {
            using (SqlConnection connection = _db.GetConnection())
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("SP_INSERT_CustomerFeedbackAnswer", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@QuestionID", Review.QuestionID);
                    cmd.Parameters.AddWithValue("@Answers", Review.Answers);
                    cmd.Parameters.AddWithValue("@TicketID", Review.TicketID);
                    cmd.ExecuteNonQuery(); // IMPORTANT
                }
            }
        }
        public bool UpdateFeedBack(int TickedID, string Rating, string Reviews)
        {
            bool IsUpdated = true;
            try
            {
                using (SqlConnection connection = _db.GetConnection())
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand("SP_UPDATE_Feedback", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@TicketID", TickedID);
                        cmd.Parameters.AddWithValue("@CustomerRating", Rating);
                        cmd.Parameters.AddWithValue("@CustomerReview", Reviews);

                        int rowsAffected = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) 
            {
                IsUpdated = false;
            }
            return IsUpdated;
        }
        public string GetHashCodeTicket(string Hashcode)
        {
            using (SqlConnection connection = _db.GetConnection())
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand("SP_GET_ASSIGN_BY_TICKETID", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TicketID", Hashcode);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return reader["TicketID"].ToString();
                        }
                    }
                }
            }

            return null;
        }
    }
}
