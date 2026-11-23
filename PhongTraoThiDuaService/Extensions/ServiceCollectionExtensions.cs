using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PhongTraoThiDuaService.DataAccess;
using QuanTriService.Mappers;



namespace PhongTraoThiDuaService.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddPhongTraoThiDuaModules(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<PhongTraoDbContext>(options =>
                        options.UseSqlServer(connectionString));



            services.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(typeof(MappingProfile).Assembly);
            });
            return services;
        }
    }
}
