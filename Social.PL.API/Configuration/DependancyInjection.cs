using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Social.Infrastructure.Presistance.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.PL.API.Configuration
{
    public static class DependancyInjection
    {
        public static IServiceCollection AddAPIService(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDBContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("ApiConnString")));
            return services;
        }

        public static WebApplication AddAPIWeb(this WebApplication app)
        {
            // http request pipeline
            return app;
        }

    }
}
