using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.ApplicationAcc.Interfaces;
using Accounting.DomainAcc.Entities;

namespace Accounting.ApplicationAcc.UseCases
{
    public class UserUseCase
    {
        private IPasswordHasher _passwordHasher;
        public UserUseCase(IPasswordHasher passwordHasher)
        {
            _passwordHasher = passwordHasher;
        }

        public User CreateUser(string username, string password,int roleid, string rolename)
        {
            var Role = new Role(roleid,rolename);
            // Business logic for creating a user
            var user = new User(username, _passwordHasher.Hash(password), Role);
           
            // Additional logic can be added here (e.g., validation, hashing password, etc.)
            return user;
        }
    }
}
