using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLKhenThuongService.Common;
using QLKhenThuongService.Dtos.CumKhoi;
using QLKhenThuongService.Services.CumKhoi;
using QLKhenThuongService.Services.CumKhoi.Interfaces;

namespace QLKhenThuongService.Controllers.CumKhoi
{
    [Route("api/cum-khoi/phong-trao-cum-khoi")]
    [ApiController]
    public class DsPhongTraoThiDuaCumKhoiController(IDsPhongTraoThiDuaCumKhoiService dsPhongTraoThiDuaCumKhoiService) : ControllerBase
    {
        private readonly IDsPhongTraoThiDuaCumKhoiService _dsPhongTraoThiDuaCumKhoiService = dsPhongTraoThiDuaCumKhoiService;
        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<DsPhongTraoThiDuaCumKhoiDto>>> GetPaged([FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _dsPhongTraoThiDuaCumKhoiService.GetPagedAsync(search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<DsPhongTraoThiDuaCumKhoiDto> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }
        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<DsPhongTraoThiDuaCumKhoiDto>>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _dsPhongTraoThiDuaCumKhoiService.GetAllAsync(cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<DsPhongTraoThiDuaCumKhoiDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<DsPhongTraoThiDuaCumKhoiDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dsPhongTraoThiDuaCumKhoiService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy phong trào." });
            return Ok(new ApiResponse<DsPhongTraoThiDuaCumKhoiDto> { IsSuccess = true, Message = "Lấy thông tin phong trào thành công.", Data = result });
        }
        [HttpPost]
        public async Task<ActionResult<ApiResponse<DsPhongTraoThiDuaCumKhoiDto>>> ThemPhongTrao([FromBody] ThemDsPhongTraoCumKhoiDto request, CancellationToken cancellationToken = default)
        {
            var result = await _dsPhongTraoThiDuaCumKhoiService.SaveAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<DsPhongTraoThiDuaCumKhoiDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<DsPhongTraoThiDuaCumKhoiDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
        public async Task<ActionResult<ApiResponse<DsPhongTraoThiDuaCumKhoiDto>>> SuaPhongTrao([FromBody] SuaDsPhongTraoCumKhoiDto request, CancellationToken cancellationToken = default)
        {
            var result = await _dsPhongTraoThiDuaCumKhoiService.UpdateAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<DsPhongTraoThiDuaCumKhoiDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<DsPhongTraoThiDuaCumKhoiDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dsPhongTraoThiDuaCumKhoiService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
    }
}
