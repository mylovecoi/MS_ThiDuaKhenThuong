
using AutoMapper;
using QLKhenThuongService.DataAccess.Entities;
using QLKhenThuongService.Dtos.CumKhoi;
using QLKhenThuongService.Dtos.KhenThuong;

namespace QLKhenThuongService.Mappers
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        { 
        CreateMap<DsHoSoKhenThuong, DsHoSoKhenThuongDto>();
        CreateMap<DsHoSoKhenThuongDto, DsHoSoKhenThuong>();
        CreateMap<CreateHoSoKhenThuongDto, DsHoSoKhenThuong>();
        CreateMap<UpdateHoSoKhenThuongDto, DsHoSoKhenThuong>()
                .ForMember(d => d.Id, opt => opt.Ignore());
            CreateMap<DsHoSoKhenThuong_CaNhan, DsHoSoKhenThuong_CaNhanDto>();
        CreateMap<DsHoSoKhenThuong_CaNhanDto, DsHoSoKhenThuong_CaNhan>();
            CreateMap<DsHoSoKhenThuong_TapThe, DsHoSoKhenThuong_TapTheDto>();
            CreateMap<DsHoSoKhenThuong_TapTheDto, DsHoSoKhenThuong_TapThe>();
            CreateMap<DsHoSoKhenThuong_TaiLieu, DsHoSoKhenThuong_TaiLieuDto>();
            CreateMap<DsHoSoKhenThuong_TaiLieuDto, DsHoSoKhenThuong_TaiLieu>();
            CreateMap<DsHoSoKhenThuong_XuLyDto, DsHoSoKhenThuong_XyLy>();
            CreateMap<DsHoSoKhenThuong_XyLy, DsHoSoKhenThuong_XuLyDto>();
            //Cụm khối
            CreateMap<DsCumKhoi, DsCumKhoiDto>();
            CreateMap<DsCumKhoiDto, DsCumKhoi>();
            CreateMap<DsCumKhoi_ChiTiet, DsCumKhoi_ChiTietDto>();
            CreateMap<QdPhanCumKhoi, QdPhanCumKhoiDto>();
            CreateMap<DsPhongTraoThiDuaCumKhoiDto, DsPhongTraoThiDuaCumKhoi>();
            CreateMap<DsPhongTraoThiDuaCumKhoi, DsPhongTraoThiDuaCumKhoiDto>();
            CreateMap<ThemDsPhongTraoCumKhoiDto, DsPhongTraoThiDuaCumKhoi>();
            CreateMap<SuaDsPhongTraoCumKhoiDto, DsPhongTraoThiDuaCumKhoi>()
                .ForMember(d => d.Id, opt => opt.Ignore());

            CreateMap<DsPhongTraoThiDuaCumKhoi_TaiLieuDto, DsPhongTraoThiDuaCumKhoi_TaiLieu>();
            CreateMap<DsPhongTraoThiDuaCumKhoi_TaiLieu, DsPhongTraoThiDuaCumKhoi_TaiLieuDto>();
        }
    }
}
