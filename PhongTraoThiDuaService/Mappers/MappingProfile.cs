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

            CreateMap<DsPhongTraoThiDua_TaiLieu, ThemTaiLieuDto>();
            CreateMap<ThemTaiLieuDto, DsPhongTraoThiDua_TaiLieu>();

        }
    }
}
