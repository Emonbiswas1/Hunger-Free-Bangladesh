using AutoMapper;
using BLL.Models;
using DAL.EF.Tables;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class EmployeeService
    {
        EmployeeRepo repo;
        IMapper mapper;

        public EmployeeService(EmployeeRepo repo, IMapper mapper)
        {
            this.repo = repo;
            this.mapper = mapper;
        }

        public EmployeeModel GetEmployeeById(int id)
        {
            var employee = repo.GetEmployeeById(id);
            return mapper.Map<EmployeeModel>(employee);
        }
        public EmployeeModel GetAll()
        {
            var data = repo.GetAll();
            var model = mapper.Map<EmployeeModel>(data);
            return model;
        }

        public bool Create(EmployeeModel model)
        {
            var data = mapper.Map<Employee>(model);
            return repo.Create(data);
        }

        public bool Update(EmployeeModel model)
        {
            var data = mapper.Map<Employee>(model);
            return repo.Update(data);
        }


        public void DeleteById(int id)
        {
            repo.DeleteById(id);
        }

    }
}
