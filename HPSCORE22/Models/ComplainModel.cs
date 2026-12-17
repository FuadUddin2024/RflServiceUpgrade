namespace CSWMS.Models
{
    public class ComplainModel
    {
        public int TicketID { get; set; }
        public int? TicketCode { get; set; }
        public int? SalesInvoiceId { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string CustomerName { get; set; }
        public string CustomerFatherName { get; set; }
        public string ContactNo { get; set; }
        public string AlternativeContactNo { get; set; }
        public string Location { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; }
        public int? ProductQty { get; set; }
        public int? PrModelId { get; set; }
        public string ProSerialNo { get; set; }
        public int? problemId { get; set; }
        public string ProblemName { get; set; }
        public int? GroupId { get; set; }
        public int? StatusId { get; set; }
        public int? apid { get; set; }
        public string Assigned { get; set; }
        public bool? SendAssign { get; set; }
        public string EntryBy { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? EntryDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string EntryPC { get; set; }
        public string ModifiedPC { get; set; }
        public string fsp { get; set; }
        public int? technicianid { get; set; }
        public string technicianstaffid { get; set; }
    }
    public class ComplainAssignList
    {
        public int TicketID { get; set; }
        public int ? TicketCode { get; set; }
        public int ? SalesInvoiceId { get; set; }
        public  DateTime PurchaseDate { get; set; }
        public string CustomerName { get; set; }
        public string CustomerFatherName { get; set; }
        public string ContactNo { get; set; }
        public string AlternativeContactNo { get; set; }
        public string Location { get; set; }
        public int ? ProductId { get; set; }
        public string ProductName { get; set; }
        public int ? ProductQty { get; set; }
        public int ? PrModelId { get; set; }
        public string ProSerialNo { get; set; }
        public int ? problemId { get; set; }
        public string ProblemName { get; set; }
        public int ? GroupId { get; set; }
        public int ? StatusId { get; set; }
        public int ? apid { get; set; }
        public string Assigned { get; set; }
        public bool? SendAssign { get; set; }
        public string EntryBy { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime EntryDate { get; set; }
        public  DateTime ModifiedDate { get; set; }
        public string EntryPC { get; set; }
        public string ModifiedPC { get; set; }
    }
    public class FeedbackReportModel
    {
        public int FeedbackId { get; set; }
        public int TicketID { get; set; }
        public int ItemId { get; set; }
        public int ProductId { get; set; }
        public int PrModelId { get; set; }
        public int? ProductQty { get; set; }
        public int ActualProblemId { get; set; }
        public int StatusId { get; set; }
        public string? SolvedBy { get; set; }
        public string? UsedSpareParts { get; set; }
        public string? SubProblem { get; set; }
        public string? Remarks { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? WorkingDate { get; set; }
        public string? SerialNo { get; set; }
        public DateTime? EntryDate { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerContactNo { get; set; }
        public string? CustomerAddress { get; set; }
        public string? ItemName { get; set; }
        public int AssignZoneId { get; set; }
        public int TechnicianId { get; set; }
        public int SupervisorId { get; set; }
        public string? ZoneName { get; set; }
        public string? Expr1 { get; set; }
        public string? ProductName { get; set; }
        public string? ModelCode { get; set; }
        public string? PrModelName { get; set; }
        public string? StatusName { get; set; }
        public string? TechnicianName { get; set; }
        public string? StaffID { get; set; }
        public string? SupervisorName { get; set; }
        public string? ProblemName { get; set; }
        public int? AssistId1 { get; set; }
        public int? AssistId2 { get; set; }
        public int? Duration { get; set; }
        public string? Tech1StaffId { get; set; }
        public string? SolvedBy1 { get; set; }
        public string? Tech2StaffId { get; set; }
        public string? SolvedBy2 { get; set; }
        public string? Tech3StaffId { get; set; }
        public string? SolvedBy3 { get; set; }
        public string? ComTypeName { get; set; }
        public string? WaName { get; set; }
        public string? BarcodeNo { get; set; }
        public string? TransactionId { get; set; }
        public decimal? BillAmount { get; set; }
    }
}
