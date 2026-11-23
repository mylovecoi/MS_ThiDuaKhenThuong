
using Microsoft.AspNetCore.Mvc;
using QuanTriService.Services.DanhMuc.Interfaces;
using QuanTriService.Common;
using QuanTriService.Dtos.TaiKhoan;
using QuanTriService.Dtos.DanhMuc;

namespace QuanTriService.Controllers.DanhMuc
{
    [ApiController]
    [Route("api/danh-muc/detai-sangkien")]
    public class DmDeTaiSangKienController(IDmDeTaiSangKienService dmDeTaiSangKienService) : ControllerBase
    {
        private readonly IDmDeTaiSangKienService _dmDeTaiSangKienService = dmDeTaiSangKienService;

        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<TaiKhoanDto>>> GetPaged([FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _dmDeTaiSangKienService.GetPagedAsync(search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<DeTaiSangKienDto> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }

        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<DeTaiSangKienDto>>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _dmDeTaiSangKienService.GetAllAsync(cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<DeTaiSangKienDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<DeTaiSangKienDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dmDeTaiSangKienService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy danh mục." });
            return Ok(new ApiResponse<DeTaiSangKienDto> { IsSuccess = true, Message = "Lấy thông tin danh mục thành công.", Data = result });
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<DeTaiSangKienDto>>> UpSert([FromBody] DeTaiSangKienDto request, CancellationToken cancellationToken = default)
        {
            var result = await _dmDeTaiSangKienService.SaveAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<DeTaiSangKienDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<DeTaiSangKienDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dmDeTaiSangKienService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
    }
}
