using AutoMapper;
using QuanTriService.DataAccess.Entities;
using QuanTriService.DataAccess.Entities.DanhMuc;
using QuanTriService.Dtos.DanhMuc;
using QuanTriService.Dtos.DiaBan;
using QuanTriService.Dtos.DonVi;
using QuanTriService.Dtos.NhomTaiKhoan;
using QuanTriService.Dtos.NhomTaiKhoan_PhanQuyen;
using QuanTriService.Dtos.Permission;
using QuanTriService.Dtos.System;
using QuanTriService.Dtos.TaiKhoan;

namespace QuanTriService.Mappers
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<ThemDiaBanRequest, DanhSachDiaBan>();
            CreateMap<SuaDiaBanRequest, DanhSachDiaBan>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<DanhSachDiaBan, DiaBanDto>();

            CreateMap<ThemDonViRequest, DanhSachDonVi>();
            CreateMap<SuaDonViRequest, DanhSachDonVi>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<DanhSachDonVi, DonViDto>();

            CreateMap<ThemTaiKhoanRequest, DanhSachTaiKhoan>();
            CreateMap<SuaTaiKhoanRequest, DanhSachTaiKhoan>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<DanhSachTaiKhoan, TaiKhoanDto>();

            CreateMap<ThemNhomTaiKhoanRequest, NhomTaiKhoan>();
            CreateMap<SuaNhomTaiKhoanRequest, NhomTaiKhoan>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<NhomTaiKhoan, NhomTaiKhoanDto>();

            CreateMap<ThemPermissionRequest, Permission>();
            CreateMap<SuaPermissionRequest, Permission>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<Permission, PermissionDto>();

            CreateMap<UpsertNhomTaiKhoanPhanQuyenRequest, NhomTaiKhoan_PhanQuyen>();
            CreateMap<NhomTaiKhoan_PhanQuyen, NhomTaiKhoanPhanQuyenDto>();

            CreateMap<DmDeTaiSangKien, DeTaiSangKienDto>();
            CreateMap<DeTaiSangKienDto, DmDeTaiSangKien>();

            CreateMap<HinhThucKhenThuongDto, DmHinhThucKhenThuong>();
            CreateMap<DmHinhThucKhenThuong, HinhThucKhenThuongDto>();

            CreateMap<HinhThucThiDuaDto, DmHinhThucThiDua>();
            CreateMap<DmHinhThucThiDua, HinhThucThiDuaDto>();

            CreateMap<LoaiHinhKhenThuongDto, DmLoaiHinhKhenThuong>();
            CreateMap<DmLoaiHinhKhenThuong, LoaiHinhKhenThuongDto>();

            CreateMap<NguonThuChiQuyDto, DmNguonThuChiQuy>();
            CreateMap<DmNguonThuChiQuy, NguonThuChiQuyDto>();

            CreateMap<NhomPhanLoaiDto, DmNhomPhanLoai>();
            CreateMap<DmNhomPhanLoai, NhomPhanLoaiDto>();

            CreateMap<HeThongChungDto, HeThongChung>();
            CreateMap<HeThongChung, HeThongChungDto>();

        }
    }
}
