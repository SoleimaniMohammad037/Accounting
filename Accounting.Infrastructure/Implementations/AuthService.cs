using Accounting.ApplicationAcc.Common.Models;
using Accounting.ApplicationAcc.Interfaces;
using Accounting.DomainAcc.Entities;
using Accounting.InfrastructureAcc.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.DomainAcc.ValueObjects;
using Accounting.ApplicationAcc.DTOs;

namespace Accounting.InfrastructureAcc.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IDbContextFactory<AccountingDBContext> _dbContextFactory;
        private readonly IPasswordHasher _passwordHasher;
        public AuthService(IDbContextFactory<AccountingDBContext> dbContextFactory, IPasswordHasher passwordHasher)
        {
            _dbContextFactory = dbContextFactory;
            _passwordHasher = passwordHasher;
        }
        public LoginResult Login(string username, string password)
        {
            using var _db = _dbContextFactory.CreateDbContext();
            var user = _db.ViewUsers.Where(x => x.Username == username).SingleOrDefault();
            if (user == null)
                return new LoginResult { Success = false, ErrorMessage = "نام کاربری یافت نشد" };

            if (!_passwordHasher.Verify(password, new PasswordHash(user.PasswordHashed)))
                return new LoginResult { Success = false, ErrorMessage = "رمز اشتباه است" };


            return new LoginResult { Success = true,
                UserDto = new UserDto() { UserId = user.UserId, Username = user.Username, PasswordHash = new PasswordHash(user.PasswordHashed),
                    RoleDto = new RoleDto() { RoleId=user.FkroleId, RoleName = user.RoleName} } };
        }
    }
}
