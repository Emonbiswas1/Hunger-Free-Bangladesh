using AutoMapper;
using BLL.Models;
using DAL.EF.Tables;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class RestaurantService
    {
        RestaurantRepo repo;
        IMapper mapper;
        public RestaurantService(RestaurantRepo repo, IMapper mapper)
        {
            this.repo = repo;
            this.mapper = mapper;
        }
        public List<RestaurantModel> GetAllRestaurants()
        {
            var Restaurants = repo.GetAllResturants();
            return mapper.Map<List<RestaurantModel>>(Restaurants);
        }

        public RestaurantModel GetRestaurantById(int id)
        {
            var Restaurant = repo.GetResturantById(id);
            return mapper.Map<RestaurantModel>(Restaurant);
        }

        public bool AddRestaurant(RestaurantModel rt)
        {
            var Restaurant = mapper.Map<Restaurant>(rt);
            return repo.AddResturant(Restaurant);
        }

        public bool update(RestaurantModel rt)
        {
            var data = mapper.Map<Restaurant>(rt);
            return repo.update(data);
        }

        public void DeleteById(int id)
        {
            repo.DeleteById(id);
        }
    }
}
