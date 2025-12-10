using Accounting.ApplicationAcc.Common.Models;
using Accounting.ApplicationAcc.DTOs;
using Accounting.ApplicationAcc.Interfaces;
using Accounting.InfrastructureAcc.Data;
using Accounting.InfrastructureAcc.DBModels;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.DomainAcc.Entities;
using Accounting.DomainAcc.ValueObjects;

namespace Accounting.InfrastructureAcc.Implementations
{
    public class UserService : IUserService
    {
        private readonly IDbContextFactory<AccountingDBContext> _dbContextFactory;
        public UserService(IDbContextFactory<AccountingDBContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        public async Task<OperationResult<UserDto>> CreateUser(User user)
        {
            try
            {
                using var _db = _dbContextFactory.CreateDbContext();
                 var RoleDto = new RoleDto() { RoleId = user.Role.RoleId, RoleName = user.Role.RoleName };
                var newUserDto = new UserDto()
                {
                    Username = user.Username,
                    PasswordHash = user.PasswordHash,
                    RoleDto = RoleDto
                };
                var newUser = new TblUser()
                {
                    Username = user.Username,
                    PasswordHashed = user.PasswordHash.Value,
                    FkroleId = user.Role.RoleId
                };
                _db.TblUsers.Add(newUser);
                await _db.SaveChangesAsync();
                return OperationResult<UserDto>.Ok(newUserDto);

            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx)
                {
                    // Error codes 2627 or 2601 indicate a unique constraint violation
                    if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                    {
                       
                        string exceptionMessage = sqlEx.Message;

                        // --- Check the Email Constraint ---
                        if (exceptionMessage.Contains("UQ_USERS_USERNAME"))
                        {
                            return OperationResult<UserDto>.Fail($"نام کاربری وارد شده : {user.Username} موجود است . لطفا نام کاربری دیگری وارد کنید");

                        }

                    }
                }
                return OperationResult<UserDto>.Fail("خطای ناخواسته ! لطفا دوباره تلاش کنید");
            }
        }

        public async Task<bool> DeleteUser(int userid)
        {
            try
            {
                using var _db = _dbContextFactory.CreateDbContext();
                var selectedCustomer = await _db.TblUsers.FirstOrDefaultAsync(x => x.UserId == userid);
                _db.TblUsers.Remove(selectedCustomer);
                await _db.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<RoleDto>> GetAllRolesAsync()
        {
            using var _db = _dbContextFactory.CreateDbContext();
            return await _db.TblRoles
                .Select(r => new RoleDto
                {
                    RoleId = r.RoleId,
                    RoleName = r.RoleName
                })
                .ToListAsync();
        }

        public async Task<List<UsernameAndRoleDto>> GetAllUsersAsync()
        {
            using var _db = _dbContextFactory.CreateDbContext();
            return await _db.ViewUsers.AsNoTracking().Select(a => new UsernameAndRoleDto { UserId = a.UserId, Username = a.Username, RoleName = a.RoleName}).ToListAsync();
        }

        public async Task<UserDto> GetUserByUserId(int userId)
        {
            using var _db = _dbContextFactory.CreateDbContext();
            return await _db.ViewUsers
                .Where(u => u.UserId == userId)
                .Select(u => new UserDto
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    PasswordHash = new PasswordHash(u.PasswordHashed),
                    RoleDto = new RoleDto
                    {
                        RoleId = u.FkroleId,
                        RoleName = u.RoleName
                    }
                })
                .FirstOrDefaultAsync();
        }

        public Task<UserDto> GetUserByUsername(string username)
        {
            throw new NotImplementedException();
        }

        public async Task<UserDto> UpdateUser(User user)
        {
            using var _db = _dbContextFactory.CreateDbContext();

            var chosenUser = _db.TblUsers.Where(x=>x.Username == user.Username).FirstOrDefault();
            chosenUser.PasswordHashed = user.PasswordHash.Value;
            chosenUser.FkroleId = user.Role.RoleId;

            await _db.SaveChangesAsync();
            return new UserDto()
            {
                Success = true,
                UserId = user.UserId,
                Username = user.Username,
                PasswordHash = user.PasswordHash,
                RoleDto = new RoleDto
                {
                    RoleId = user.Role.RoleId,
                    RoleName = user.Role.RoleName
                }
            };
        }
    }
}
