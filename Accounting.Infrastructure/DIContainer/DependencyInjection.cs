using Accounting.ApplicationAcc.Interfaces;
using Accounting.InfrastructureAcc.Data;
using Accounting.InfrastructureAcc.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Accounting.ApplicationAcc.UseCases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.ApplicationAcc;


namespace Accounting.InfrastructureAcc.DIContainer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            // Register your concrete services here
            // e.g., services.AddScoped<IUserRepository, UserRepository>();
            // e.g., services.AddDbContext<ApplicationDbContext>(...);
            services.AddDbContextFactory<AccountingDBContext>(options =>
                        options.UseSqlServer("Server=.;Database=Accounting_DB;Trusted_Connection=True;TrustServerCertificate=True;"));

            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddTransient<TransactionUseCase>();
            services.AddSingleton<IPasswordHasher,BcryptPasswordHasher>();
            services.AddScoped<IUserService, UserService>();
            services.AddTransient<UserUseCase>();

            return services;
        }
    }
}
