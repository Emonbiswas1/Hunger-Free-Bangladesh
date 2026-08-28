using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository
{
    public class DistributionRepo
    {
        NgoManagementDbContext db;

        public DistributionRepo(NgoManagementDbContext db)
        {
            this.db = db;
        }
        public bool create(Distribution dt)
        {
            db.Distributions.Add(dt);
            return db.SaveChanges() > 0;
        }

        public List<Distribution> GetAll()
        {
            return db.Distributions.ToList();
        }
        public Distribution GetDistributionById(int id)
        {
            return db.Distributions.Find(id);
        }
    }
}
