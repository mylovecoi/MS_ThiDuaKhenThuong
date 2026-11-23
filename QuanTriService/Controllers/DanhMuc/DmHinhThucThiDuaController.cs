using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanTriService.Common;
using QuanTriService.Dtos.DanhMuc;
using QuanTriService.Services.DanhMuc.Interfaces;
using QuanTriService.Services.DanhMuc;

namespace QuanTriService.Controllers.DanhMuc
{

    [ApiController]
    [Route("api/danh-muc/hinh-thuc-thi-dua")]
    public class DmHinhThucThiDuaController(IDmHinhThucThiDuaService dmHinhThucThiDuaService) : ControllerBase
    {
        private readonly IDmHinhThucThiDuaService _dmHinhThucThiDuaService = dmHinhThucThiDuaService;

        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<HinhThucThiDuaDto>>> GetPaged([FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _dmHinhThucThiDuaService.GetPagedAsync(search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<HinhThucThiDuaDto> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }

        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<HinhThucThiDuaDto>>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _dmHinhThucThiDuaService.GetAllAsync(cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<HinhThucThiDuaDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<HinhThucThiDuaDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dmHinhThucThiDuaService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy danh mục." });
            return Ok(new ApiResponse<HinhThucThiDuaDto> { IsSuccess = true, Message = "Lấy thông tin danh mục thành công.", Data = result });
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<HinhThucThiDuaDto>>> UpSert([FromBody] HinhThucThiDuaDto request, CancellationToken cancellationToken = default)
        {
            var result = await _dmHinhThucThiDuaService.SaveAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<HinhThucThiDuaDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<HinhThucThiDuaDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dmHinhThucThiDuaService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
    }
}
