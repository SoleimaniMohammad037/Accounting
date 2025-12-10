using Accounting.ApplicationAcc.DTOs;
using Accounting.ApplicationAcc.Interfaces;
using Accounting.InfrastructureAcc.DIContainer;
using Accounting.InfrastructureAcc.Implementations;
using Accounting.UIAcc;
using Accounting.UIAcc.Controls;
using Accounting.UIAcc.Customers;
using Accounting.UIAcc.MainForm;
using Accounting.UIAcc.Transactions;
using Accounting.UIAcc.UsersAndLogin;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Windows.Forms;

namespace Accounting.UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.AddInfrastructureServices();
                    //instead of above extension method defined by DependencyInjection class in DIContainer in Infrastructure we can add them here like the line under:
                    //services.AddScoped<ICustomerService, CustomerService>();
                    // Register MainForm (forms can have injected services)
                    services.AddSingleton<UserSession>();
                    services.AddTransient<frmLogin>();
                    services.AddTransient<frmUsers>();
                    services.AddTransient<frmReport>();
                    services.AddTransient<frmNewTransaction>();
                    services.AddTransient<frmCustomers>();
                    services.AddTransient<frmAddUser>();
                    services.AddTransient<frmCustomers>();
                    services.AddTransient<frmAddOrEditCustomer>();
                    services.AddTransient<FirstForm>();
                })
                .Build();

            //these 3 lines do what ApplicationConfiguration.Initialize() does
            //Application.SetHighDpiMode(HighDpiMode.SystemAware);
            //Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);

            ApplicationConfiguration.Initialize();


            var login = host.Services.GetRequiredService<frmLogin>();

            // Resolve MainForm from DI and run
            if(login.ShowDialog() == DialogResult.OK)
            {
                var mainForm = host.Services.GetRequiredService<FirstForm>();
                Application.Run(mainForm);
            }
            
            
            
        }
    }
}