using AutoMapper;
using PhongTraoThiDuaService.DataAccess.Entities;
using PhongTraoThiDuaService.Dtos.DanhSachPhongTrao;

namespace QuanTriService.Mappers
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<DsPhongTraoThiDua, DsPhongTraoDto>();
            CreateMap<DsPhongTraoDto, DsPhongTraoThiDua>();
            CreateMap<DsPhongTraoThiDua, ThemDsPhongTraoDto>();
            CreateMap<ThemDsPhongTraoDto, DsPhongTraoThiDua>();
            CreateMap<SuaDsPhongTraoDto, DsPhongTraoThiDua>()
                .ForMember(d => d.Id, opt => opt.Ignore());

            CreateMap<DsPhongTraoThiDua_TaiLieu, ThemTaiLieuDto>();
            CreateMap<ThemTaiLieuDto, DsPhongTraoThiDua_TaiLieu>();

        }
    }
}
