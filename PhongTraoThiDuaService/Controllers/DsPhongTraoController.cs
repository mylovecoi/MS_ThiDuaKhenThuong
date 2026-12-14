using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PhongTraoThiDuaService.Common;
using PhongTraoThiDuaService.DataAccess.Entities;
using PhongTraoThiDuaService.Dtos.DanhSachPhongTrao;
using PhongTraoThiDuaService.Services.DanhSachPhongTrao.Interfaces;

namespace PhongTraoThiDuaService.Controllers
{
    [Route("api/phong-trao-thi-dua")]
    [ApiController]
    public class DsPhongTraoController(IDsPhongTraoService dsPhongTraoService) : ControllerBase
    {
        private readonly IDsPhongTraoService _dsPhongTraoService = dsPhongTraoService;
        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<DsPhongTraoDto>>> GetPaged([FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _dsPhongTraoService.GetPagedAsync(search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<DsPhongTraoDto> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }

        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<DsPhongTraoDto>>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _dsPhongTraoService.GetAllAsync(cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<DsPhongTraoDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<DsPhongTraoDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dsPhongTraoService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy phong trào." });
            return Ok(new ApiResponse<DsPhongTraoDto> { IsSuccess = true, Message = "Lấy thông tin phong trào thành công.", Data = result });
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<DsPhongTraoDto>>> ThemPhongTrao([FromBody] ThemDsPhongTraoDto request, CancellationToken cancellationToken = default)
        {
            var result = await _dsPhongTraoService.SaveAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<DsPhongTraoDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<DsPhongTraoDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
        public async Task<ActionResult<ApiResponse<DsPhongTraoDto>>>SuaPhongTrao([FromBody] SuaDsPhongTraoDto request, CancellationToken cancellationToken = default)
        {
            var result = await _dsPhongTraoService.UpdateAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<DsPhongTraoDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<DsPhongTraoDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dsPhongTraoService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }

        [HttpPost("them-tai-lieu")]
        public async Task<ActionResult<ApiResponse<ThemTaiLieuDto>>> ThemTaiLieu([FromBody] ThemTaiLieuDto request, CancellationToken cancellationToken = default)
        {
            var result = await _dsPhongTraoService.ThemTaiLieuAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<ThemTaiLieuDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<ThemTaiLieuDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }

        [HttpDelete("xoa-tai-lieu/{id:guid}")]
        public async Task<ActionResult<ApiResponse>> XoaTaiLieu(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dsPhongTraoService.XoaTaiLieuAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
    }
}
