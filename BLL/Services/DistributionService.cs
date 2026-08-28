using AutoMapper;
using BLL.Models;
using DAL.EF.Tables;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class DistributionService
    {
        DistributionRepo repo;
        CollectRequestService collectRequestService;
        IMapper mapper;

        public DistributionService(DistributionRepo repo, CollectRequestService collectRequestService, IMapper mapper)
        {
            this.repo = repo;
            this.collectRequestService = collectRequestService;
            this.mapper = mapper;
        }

        public bool Create(DistributionModel model)
        {
            var data = mapper.Map<Distribution>(model);
            data.DistributionDate = DateTime.Now;
            repo.create(data);

            // Once food is distributed, the related CollectRequest's
            // lifecycle is finished -> mark it Completed automatically.
            collectRequestService.Complete(model.RequestId);

            return true;
        }

        public List<DistributionModel> GetAll()
        {
            var data = repo.GetAll();
            var model = mapper.Map<List<DistributionModel>>(data);
            return model;
        }

        public DistributionModel GetDistributionById(int id)
        {
            var data = repo.GetDistributionById(id);
            return mapper.Map<DistributionModel>(data);
        }
    }
}