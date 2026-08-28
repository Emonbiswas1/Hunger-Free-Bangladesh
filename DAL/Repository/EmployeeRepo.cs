using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository
{
    public class EmployeeRepo
    {
        NgoManagementDbContext db;

        public EmployeeRepo(NgoManagementDbContext db)
        {
            this.db = db;
        }
        public List<Employee> GetAll()
        {
            return db.Employees.ToList();
        }
        public Employee GetEmployeeById(int id)
        {
            return db.Employees.FirstOrDefault(e => e.EmployeeId == id);
        }

        public bool Create(Employee em)
        {
            db.Employees.Add(em);
            return db.SaveChanges() > 0;
        }

        public bool Update(Employee em)
        {
            var existingEmployee = db.Employees.Find(em.EmployeeId);
            if (existingEmployee != null)
            {
                existingEmployee.EmployeeName = em.EmployeeName;
                existingEmployee.Phone = em.Phone;
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public void DeleteById(int id)
        {
            var employee = db.Employees.Find(id);
            if (employee != null)
            {
                db.Employees.Remove(employee);
                db.SaveChanges();
            }
        }
    }
}
