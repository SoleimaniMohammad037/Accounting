using Accounting.ApplicationAcc.Common.Models;
using Accounting.ApplicationAcc.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.DomainAcc.Entities;

namespace Accounting.ApplicationAcc.Interfaces
{
    public interface IUserService
    {
        Task<OperationResult<UserDto>> CreateUser(User user);
        Task<List<UsernameAndRoleDto>> GetAllUsersAsync();
        Task<UserDto> GetUserByUsername(string username);
        Task<UserDto> GetUserByUserId(int userId);
        Task<UserDto> UpdateUser(User user);
        Task<bool> DeleteUser(int userid);
        Task<List<RoleDto>> GetAllRolesAsync();
    }
}
