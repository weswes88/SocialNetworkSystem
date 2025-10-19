using Microsoft.Extensions.DependencyInjection;
using Social.Application.Service.Interface;
using Social.Application.Service.ServiceClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Social.Application.Configuration
{
    public static class DependancyInjection
    {
        public static IServiceCollection AddApllciationService(this IServiceCollection services)
        {
            services.AddScoped<IPostService, PostService>();
            services.AddScoped<IGroupService, GroupService>();
            services.AddScoped<IPageService, PageService>();
            services.AddScoped<ICommentService, CommentService>();

            // mapper
            services.AddAutoMapper(typeof(DependancyInjection).Assembly);

            return services;
        }

        //public static WebApplication AddInFrastructureWeb(this WebApplication app)
        //{
        //    // http request pipeline
        //    return app;
        //}


    }
}
