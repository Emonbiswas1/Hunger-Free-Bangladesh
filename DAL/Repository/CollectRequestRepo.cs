using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository
{
    public class CollectRequestRepo
    {
        NgoManagementDbContext db;

        public CollectRequestRepo(NgoManagementDbContext db)
        {
            this.db = db;
        }

        public CollectRequest Create(CollectRequest cr)
        {
            db.CollectRequests.Add(cr);
            db.SaveChanges();
            return cr;
        }

        public bool AcceptAndAssign(CollectRequest cr)
        {

            var ex = db.CollectRequests.Find(cr.RequestId);
            if (ex == null)
                return false;

            ex.EmployeeId = cr.EmployeeId;
            ex.Status = "Assigned";

            return db.SaveChanges() > 0;
        }

        public bool Collected(CollectRequest cr)
        {

            var ex = db.CollectRequests.Find(cr.RequestId);
            if (ex == null)
                return false;
            ex.CollectedAt = DateTime.Now;
            ex.Status = "Collected";

            return db.SaveChanges() > 0;
        }

        public List<CollectRequest> GetAll()
        {
            return db.CollectRequests.ToList();
        }

        public List<CollectRequest> GetUrgentRequests(DateTime cutoff)
        {
            return db.CollectRequests
                .Where(r => (r.Status == "Pending" || r.Status == "Assigned")
                            && r.MaximumPreserveTime <= cutoff)
                .OrderBy(r => r.MaximumPreserveTime)
                .ToList();
        }

        public bool Complete(int requestId)
        {
            var ex = db.CollectRequests.Find(requestId);
            if (ex == null) return false;
            if (ex.Status != "Collected") return false;   

            ex.Status = "Completed";
            ex.CompletedAt = DateTime.Now;
            return db.SaveChanges() > 0;
        }
    }
}
