using Microsoft.EntityFrameworkCore;
using QLKhenThuongService.DataAccess;
using QLKhenThuongService.Mappers;
using QLKhenThuongService.Services.CumKhoi;
using QLKhenThuongService.Services.CumKhoi.Interfaces;
using QLKhenThuongService.Services.KhenThuong;
using QLKhenThuongService.Services.KhenThuong.Interfaces;

namespace QLKhenThuongService.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddKhenThuongModules(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<KhenThuongDbContext>(options =>
                        options.UseSqlServer(connectionString));
            services.AddScoped<IDsHoSoKhenThuongService, DsHoSoKhenThuongService>();
            services.AddScoped<IDsHoSoKtCaNhanService, DsHoSoKtCaNhanService>();
            services.AddScoped<IDsHoSoKtTapTheService, DsHoSoKtTapTheService>();
            services.AddScoped<IDsHoSoKtTaiLieuService, DsHoSoKtTaiLieuService>();
            services.AddScoped<ITnHoSoDeNghiKhenThuongService, TnHoSoDeNghiKhenThuongService>();
            services.AddScoped<IQdPhanCumKhoiService, QdPhanCumKhoiService>();


            services.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(typeof(MappingProfile).Assembly);
            });
            return services;
        }
    }
}
