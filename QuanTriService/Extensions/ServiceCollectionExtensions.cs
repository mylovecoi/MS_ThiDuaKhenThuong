using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuanTriService.DataAccess;
using QuanTriService.Mappers;
using QuanTriService.Security;
using QuanTriService.Services.DanhMuc;
using QuanTriService.Services.DanhMuc.Interfaces;
using QuanTriService.Services.DiaBan;
using QuanTriService.Services.DiaBan.Interfaces;
using QuanTriService.Services.DonVi;
using QuanTriService.Services.DonVi.Interfaces;
using QuanTriService.Services.DsNhomTaiKhoan;
using QuanTriService.Services.DsNhomTaiKhoan.Interfaces;
using QuanTriService.Services.Permissions;
using QuanTriService.Services.System;
using QuanTriService.Services.System.Interfaces;
using QuanTriService.Services.TaiKhoan;
using QuanTriService.Services.TaiKhoan.Interfaces;


namespace QuanTriService.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddQuanTriHeThongModules(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<QuanTriDbContext>(options =>
                        options.UseSqlServer(connectionString));

            services.AddScoped <JWTService>();

            services.AddScoped<IDiaBanService, DiaBanService>();
            services.AddScoped<IDonViService, DonViService>();
            services.AddScoped<ITaiKhoanService, TaiKhoanService>();
            services.AddScoped<INhomTaiKhoanService, NhomTaiKhoanService>();
            services.AddScoped<IPermissionService, PermissionService>();

            services.AddScoped<IDmDeTaiSangKienService, DmDeTaiSangKienService>();
            services.AddScoped<IDmHinhThucKhenThuongService, DmHinhThucKhenThuongService>();
            services.AddScoped<IDmHinhThucThiDuaService, DmHinhThucThiDuaService>();
            services.AddScoped<IDmLoaiHinhKhenThuongService, DmLoaiHinhKhenThuongService>();
            services.AddScoped<IDmNguonThuChiQuyService, DmNguonThuChiQuyService>();
            services.AddScoped<IDmNhomPhanLoaiService, DmNhomPhanLoaiService>();

            services.AddScoped<IHeThongChungService, HeThongChungService>();

            services.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(typeof(MappingProfile).Assembly);
            });
            return services;
        }
    }
}
