using SmartPantry.Models.Entities;
using SmartPantry.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartPantry.Models.Repositories
{
    public class MSSqlUserRepository : IUserRepository
    {
        public bool CreateUser(string username, string password)
        {
            return true;
        }

        public List<User> ListUsers()
        {
            return new List<User>();
        }
    }
}
