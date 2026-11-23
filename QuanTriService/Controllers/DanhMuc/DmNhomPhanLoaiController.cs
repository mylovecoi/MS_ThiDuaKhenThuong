
using Microsoft.AspNetCore.Mvc;
using QuanTriService.Common;
using QuanTriService.Dtos.DanhMuc;
using QuanTriService.Services.DanhMuc.Interfaces;


namespace QuanTriService.Controllers.DanhMuc
{
    [ApiController]
    [Route("api/danh-muc/nhom-phan-loai")]
    public class DmNhomPhanLoaiController(IDmNhomPhanLoaiService dmNhomPhanLoaiService) : ControllerBase
    {
        private readonly IDmNhomPhanLoaiService _dmNhomPhanLoaiService = dmNhomPhanLoaiService;

        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<NhomPhanLoaiDto>>> GetPaged([FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _dmNhomPhanLoaiService.GetPagedAsync(search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<NhomPhanLoaiDto> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }

        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<NhomPhanLoaiDto>>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _dmNhomPhanLoaiService.GetAllAsync(cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<NhomPhanLoaiDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<NhomPhanLoaiDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dmNhomPhanLoaiService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy danh mục." });
            return Ok(new ApiResponse<NhomPhanLoaiDto> { IsSuccess = true, Message = "Lấy thông tin danh mục thành công.", Data = result });
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<NhomPhanLoaiDto>>> UpSert([FromBody] NhomPhanLoaiDto request, CancellationToken cancellationToken = default)
        {
            var result = await _dmNhomPhanLoaiService.SaveAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<NhomPhanLoaiDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<NhomPhanLoaiDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dmNhomPhanLoaiService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
    }
}
