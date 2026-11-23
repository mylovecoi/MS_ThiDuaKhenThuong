
using Microsoft.AspNetCore.Mvc;
using QuanTriService.Common;
using QuanTriService.Dtos.DanhMuc;
using QuanTriService.Services.DanhMuc.Interfaces;

namespace QuanTriService.Controllers.DanhMuc
{
    [ApiController]
    [Route("api/danh-muc/hinh-thuc-khen-thuong")]
    public class DmHinhThucKhenThuongController(IDmHinhThucKhenThuongService dmHinhThucKhenThuongService) : ControllerBase
    {
        private readonly IDmHinhThucKhenThuongService _dmHinhThucKhenThuongService = dmHinhThucKhenThuongService;

        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<HinhThucKhenThuongDto>>> GetPaged([FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _dmHinhThucKhenThuongService.GetPagedAsync(search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<HinhThucKhenThuongDto> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }

        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<HinhThucKhenThuongDto>>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _dmHinhThucKhenThuongService.GetAllAsync(cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<HinhThucKhenThuongDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<HinhThucKhenThuongDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dmHinhThucKhenThuongService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy danh mục." });
            return Ok(new ApiResponse<HinhThucKhenThuongDto> { IsSuccess = true, Message = "Lấy thông tin danh mục thành công.", Data = result });
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<HinhThucKhenThuongDto>>> UpSert([FromBody] HinhThucKhenThuongDto request, CancellationToken cancellationToken = default)
        {
            var result = await _dmHinhThucKhenThuongService.SaveAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<HinhThucKhenThuongDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<HinhThucKhenThuongDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dmHinhThucKhenThuongService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
    }
}
