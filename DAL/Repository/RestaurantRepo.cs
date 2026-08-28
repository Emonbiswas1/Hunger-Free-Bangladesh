using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository
{
    public class RestaurantRepo
    {
        NgoManagementDbContext db;

        public RestaurantRepo(NgoManagementDbContext db)
        {
            this.db = db;
        }

        public List<Restaurant> GetAllResturants()
        {
            return db.Restaurants.ToList();
        }

        public Restaurant GetResturantById(int id)
        {
            return db.Restaurants.FirstOrDefault(r => r.RestaurantId == id);
        }

        public bool AddResturant(Restaurant rs)
        {
            db.Restaurants.Add(rs);
            return db.SaveChanges() > 0;
        }

        public bool update(Restaurant rs)
        {
            var existingRestaurant = db.Restaurants.Find(rs.RestaurantId);
            if (existingRestaurant != null)
            {
                existingRestaurant.RestaurantName = rs.RestaurantName;
                existingRestaurant.Phone = rs.Phone;
                existingRestaurant.Address = rs.Address;
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public void DeleteById(int id)
        {
            var restaurant = db.Restaurants.Find(id);
            if (restaurant != null)
            {
                db.Restaurants.Remove(restaurant);
                db.SaveChanges();
            }
        }



    }
}
