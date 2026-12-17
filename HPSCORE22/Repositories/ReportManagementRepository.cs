using CSWMS.Interface;
using CSWMS.Models;
using CSWMS.Models.CommonModels;
using CSWMS.Models.ReportModels;
using CSWMS.Utility;
using Dapper;
using Microsoft.Data.SqlClient;
using QCMS.Services;
using System.Data;
using System.Text;

namespace CSWMS.Repositories
{
    public class ReportManagementRepository
    {
        private readonly DatabaseService _db;

        public ReportManagementRepository(DatabaseService db)
        {
            _db = db;
        }

        public List<FeedbackWorkingDaysModel> FeedbackdataWorkingDays(FilteringOption Filters)
        {
            var where = new StringBuilder(" WHERE 1=1 ");
            var p = new DynamicParameters();

            if (Filters.StartDate.HasValue)
            {
                where.Append(" AND f.WorkingDate >= @FromDate ");
                p.Add("@FromDate", Filters.StartDate.Value.Date, DbType.Date);
            }

            if (Filters.EndDate.HasValue)
            {
                where.Append(" AND f.WorkingDate < @ToDateExclusive ");
                p.Add("@ToDateExclusive", Filters.EndDate.Value.Date.AddDays(1), DbType.Date);
            }

            if (Filters.StatusID.HasValue && Filters.StatusID.Value > 0)
            {
                where.Append(" AND f.StatusId = @StatusId ");
                p.Add("@StatusId", Filters.StatusID.Value, DbType.Int32);
            }

            if (Filters.ZoneID.HasValue && Filters.ZoneID.Value > 0)
            {
                where.Append(" AND asn.AssignZoneId = @ZoneId ");
                p.Add("@ZoneId", Filters.ZoneID.Value, DbType.Int32);
            }

            const string sql = @"
                SELECT  
                       f.TicketID as TicketID, f.ProductQty as Qty, f.SolvedBy,f.UsedSpareParts,
                       f.SubProblem, f.Remarks, f.PurchaseDate, f.WorkingDate,
                       f.SerialNo, asn.EntryDate, asn.CustomerName, asn.CustomerContactNo, asn.CustomerAddress,
                       it.ItemName, zn.ZoneName,
                       p.ProductName, pm.ModelCode, pm.PrModelName, st.StatusName,
                       tc.TechnicianName, tc.HRISStaffID, sp.SupervisorName, np.ProblemName,
                       DATEDIFF(day, com.EntryDate, f.WorkingDate) AS Duration,
                       tech1.HRISStaffID AS Tech1StaffId, tech1.TechnicianName AS SolvedBy1,
                       tech2.HRISStaffID AS Tech2StaffId, tech2.TechnicianName AS SolvedBy2,
                       tech3.HRISStaffID AS Tech3StaffId, tech3.TechnicianName AS SolvedBy3,
                       ct.ComTypeName, w.WaName, f.BarcodeNo, f.TransactionId, f.BillAmount
                FROM dbo.Feedback AS f
                INNER JOIN dbo.Assign AS asn ON asn.TicketID = f.TicketID
                INNER JOIN dbo.Complain AS com ON com.TicketCode = asn.TicketID
                INNER JOIN dbo.Zone AS zn ON zn.ZoneId = asn.AssignZoneId
                INNER JOIN dbo.Item AS it ON it.ItemId = f.ItemId
                INNER JOIN dbo.Product AS p ON p.ProductId = f.ProductId
                INNER JOIN dbo.ProductModel AS pm ON pm.PrModelId = f.PrModelId
                INNER JOIN dbo.Status AS st ON st.StatusId = f.StatusId
                INNER JOIN dbo.Technician AS tc ON tc.TechnicianId = asn.TechnicianId
                INNER JOIN dbo.Supervisor AS sp ON sp.SupervisorId = asn.SupervisorId
                INNER JOIN dbo.NatureOfProblem AS np ON np.problemId = f.ActualProblemId
                LEFT OUTER JOIN dbo.Technician AS tech1 ON tech1.TechnicianId = f.TechId1
                LEFT OUTER JOIN dbo.Technician AS tech2 ON tech2.TechnicianId = f.TechId2
                LEFT OUTER JOIN dbo.Technician AS tech3 ON tech3.TechnicianId = f.TechId3
                LEFT OUTER JOIN dbo.ComplainType AS ct ON ct.CTypeId = f.CTypeId
                LEFT OUTER JOIN dbo.WarrantyCardInfo AS w ON w.WacId = f.WacId
                ";

            using (var connection = _db.GetConnection())
            {
                return connection
                    .Query<FeedbackWorkingDaysModel>(sql + where + " OPTION (RECOMPILE)", p, commandTimeout: 300)
                    .AsList();
            }
        }
        public List<PendingComplainModel> PendingComplainReport(FilteringOption Filters)
        {
            var where = new StringBuilder(" WHERE 1=1 ");
            var p = new DynamicParameters();

            if (Filters.StartDate.HasValue)
            {
                where.Append(" AND com.EntryDate >= @FromDate ");
                p.Add("@FromDate", Filters.StartDate.Value.Date, DbType.Date);
            }

            if (Filters.EndDate.HasValue)
            {
                where.Append(" AND com.EntryDate < @ToDateExclusive ");
                p.Add("@ToDateExclusive", Filters.EndDate.Value.Date.AddDays(1), DbType.Date);
            }

            if (Filters.StatusID.HasValue && Filters.StatusID.Value > 0)
            {
                where.Append(" AND asn.StatusId = @StatusId ");
                p.Add("@StatusId", Filters.StatusID.Value, DbType.Int32);
            }

            const string sql = @"
              SELECT        com.TicketCode, com.CustomerName, com.ContactNo, com.Location, com.ProductName, com.ProblemName, com.EntryDate, asn.TicketID, asn.AssignZoneId, asn.StatusId, asn.AssignDate, asn.FinishDate, asn.TechnicianId, 
                         asn.SupervisorId, tc.TechnicianName, tc.HRISStaffID, st.StatusName, zn.ZoneName, sp.SupervisorName, f.Remarks, DATEDIFF(day, com.EntryDate, GETDATE()) AS Duration, 1 AS ProductQty
             FROM        dbo.Complain AS com INNER JOIN
                         dbo.Assign AS asn ON asn.TicketID = com.TicketCode INNER JOIN
                         dbo.Status AS st ON st.StatusId = asn.StatusId INNER JOIN
                         dbo.Zone AS zn ON zn.ZoneId = asn.AssignZoneId INNER JOIN
                         dbo.Supervisor AS sp ON sp.SupervisorId = asn.SupervisorId LEFT OUTER JOIN
                         dbo.Technician AS tc ON tc.TechnicianId = asn.TechnicianId LEFT OUTER JOIN
                         dbo.Feedback AS f ON f.TicketID = asn.TicketID
                ";

            using (var connection = _db.GetConnection())
            {
                return connection
                    .Query<PendingComplainModel>(sql + where + " OPTION (RECOMPILE)", p, commandTimeout: 300)
                    .AsList();
            }
        }
    }
}
