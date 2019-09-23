using Eng.Id.Challenge.Net.Domain.Entities;
using Eng.Id.Challenge.Net.Domain.Persistence;
using Eng.Id.Challenge.Net.Interface;
using Eng.Id.Challenge.Net.Interface.Repositories;
using Eng.Id.Challenge.Net.Interface.Services;
using Eng.Id.Challenge.Net.Service.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Eng.Id.Challenge.Net.IoC
{
    public static class DependencyInjection
    {
        public static void ConfigureService(IServiceCollection services, IConfiguration configuration)
        {
            services
                .AddEntityFrameworkSqlServer()
                .AddDbContext<IDContext>(options =>
                    options.UseSqlServer(configuration["ConnectionString"]));

            services.AddScoped<IMapper, ValueInjectorMapper>();

            /** REPOSITORIES */
            services.AddScoped<IRepository<Exchange>, Repository<Exchange>>();
            services.AddScoped<IRepository<School>, Repository<School>>();

            /** SERVICES */
            services.AddScoped<IExchangeService, ExchangeService>();
            services.AddScoped<ISchoolService, SchoolService>();
        }
    }
}