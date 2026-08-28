using AutoMapper;
using BLL.Models;
using DAL.EF.Tables;

namespace BLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CollectRequest, CollectRequestModel>().ReverseMap();
            CreateMap<Distribution, DistributionModel>().ReverseMap();
            CreateMap<Employee, EmployeeModel>().ReverseMap();
            CreateMap<Restaurant, RestaurantModel>().ReverseMap();

        }

    }
}
