using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Social.Domain.Interface;
using Social.Infrastructure.Presistance.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Infrastructure.Configuration
{
    public static class DependancyInjection
    {
        public static IServiceCollection AddInfrastructureService(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IPostRepository, PostRepository>();
            services.AddScoped<IGroupRepository, GroupRepository>();
            services.AddScoped<IPageRepository, PageRepositroy>();
            services.AddScoped<ICommentRepository, CommentRepository>();
            services.AddScoped<IHashtagRepository, HashtagRepository>();
            return services;
        }

        public static WebApplication AddInFrastructureWeb(this WebApplication app)
        {
            // http request pipeline
            return app;
        }


    }
}
