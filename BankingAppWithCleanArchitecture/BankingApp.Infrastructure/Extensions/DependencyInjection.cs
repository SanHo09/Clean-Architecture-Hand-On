using BankingApp.Application.Interfaces;
using BankingApp.Application.Services;
using BankingApp.Domain.Interfaces;
using BankingApp.Infrastructure.Data;
using BankingApp.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BankingApp.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Registers Infrastructure and Application services.
        /// The DbContext is configured here
        /// </summary>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            // DbContext configuration lives in Infrastructure, not in Presentation
            services.AddDbContext<BankingDbContext>(options =>
                options.UseInMemoryDatabase("BankingDb"));

            // Register the concrete repository — swap to AngryBankRepository as needed
            services.AddScoped<IBankAccountRepository, SacamBankRepository>();

            // Register Application service
            services.AddScoped<IAccountService, AccountService>();

            return services;
        }
    }
}
