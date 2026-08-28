using AutoMapper;
using BLL.Models;
using DAL.EF.Tables;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class CollectRequestService
    {
        CollectRequestRepo repo;
        IMapper mapper;
        public CollectRequestService(CollectRequestRepo repo, IMapper mapper)
        {
            this.repo = repo;
            this.mapper = mapper;
        }

        public bool Create(CollectRequestModel model)
        {
            var data = mapper.Map<CollectRequest>(model);

            data.RequestDate = DateTime.Now;
            data.Status = "Pending";

            repo.Create(data);

            return true;
        }

        public bool AcceptAndAssign(CollectRequestModel cr)
        {
            var data = mapper.Map<CollectRequest>(cr);

            return repo.AcceptAndAssign(data);
        }

        public bool Collected(CollectRequestModel cr)
        {
            var data = mapper.Map<CollectRequest>(cr);
            return repo.Collected(data);
        }

        public List<CollectRequestModel> GetAll()
        {
            var data = repo.GetAll();
            var model = mapper.Map<List<CollectRequestModel>>(data);
            return model;
        }
        public List<CollectRequestModel> GetUrgentRequests(int minutesThreshold = 30)
        {
            var cutoff = DateTime.Now.AddMinutes(minutesThreshold);
            var data = repo.GetUrgentRequests(cutoff);
            return mapper.Map<List<CollectRequestModel>>(data);
        }
        public bool Complete(int requestId)
        {
            return repo.Complete(requestId);
        }

    }
}
