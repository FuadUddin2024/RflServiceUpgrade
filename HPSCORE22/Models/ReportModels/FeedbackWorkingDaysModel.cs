namespace CSWMS.Models.ReportModels
{
    public class FeedbackWorkingDaysModel
    {
        // Reporting model for feedback working days report start
        public DateTime? EntryDate { get; set; }
        public int TicketID { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerContactNo { get; set; }
        public string? CustomerAddress { get; set; }
        public string? ItemName { get; set; }
        public string? ProductName { get; set; }
        public int? ProductQty { get; set; }=1;
        public string? ComTypeName { get; set; }
        public string? ProblemName { get; set; }
        public string? SubProblem { get; set; }
        public string? PrModelName { get; set; }
        public int? ModelCode { get; set; }
        public string? SerialNo { get; set; }
        public string? ZoneName { get; set; }
        public string? TechnicianName { get; set; }
        public string? StaffID { get; set; }
        public DateTime? WorkingDate { get; set; }
        public string? StatusName { get; set; }
        public string? UsedSpareParts { get; set; }
        public string? SolvedBy { get; set; }
        public string? Tech1StaffId { get; set; }
        public string? SolvedBy1 { get; set; }
        public string? Tech2StaffId { get; set; }
        public string? SolvedBy2 { get; set; }
        public string? Tech3StaffId { get; set; }
        public string? SolvedBy3 { get; set; }
        public int? Duration { get; set; }
        public string? Remarks { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string? WaName { get; set; }
        public string? TransactionId { get; set; }
        public string? BillAmount { get; set; }
        public string? ActiveDuration { get; set; }
        public string? HRISStaffID { get; set; }
        // Reporting model for feedback working days report End
    }
    public class PendingComplainModel
    {
        public int? TicketCode { get; set; }
        public string? CustomerName { get; set; }
        public string? ContactNo { get; set; }
        public string? Location { get; set; }
        public string? ProductName { get; set; }
        public string? ProblemName { get; set; }
        public DateTime? EntryDate { get; set; }
        public int? TicketID { get; set; }
        public int? AssignZoneId { get; set; }
        public int? StatusId { get; set; }
        public DateTime? AssignDate { get; set; }
        public DateTime? FinishDate { get; set; }
        public int? TechnicianId { get; set; }
        public int? SupervisorId { get; set; }
        public string? TechnicianName { get; set; }
        public int? StaffID { get; set; }
        public string? StatusName { get; set; }
        public string? ZoneName { get; set; }
        public string? SupervisorName { get; set; }
        public string? Remarks { get; set; }
        public int? Duration { get; set; }
        public int? ProductQty { get; set; }
        public string? HRISStaffID { get; set; }
    }
}
