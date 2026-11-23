using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanTriService.Common;
using QuanTriService.Dtos.DanhMuc;
using QuanTriService.Services.DanhMuc.Interfaces;
using QuanTriService.Services.DanhMuc;

namespace QuanTriService.Controllers.DanhMuc
{
    [ApiController]
    [Route("api/danh-muc/loai-hinh-khen-thuong")]
    public class DmLoaiHinhKhenThuongController(IDmLoaiHinhKhenThuongService dmLoaiHinhKhenThuongService) : ControllerBase
    {
        private readonly IDmLoaiHinhKhenThuongService _dmLoaiHinhKhenThuongService = dmLoaiHinhKhenThuongService;

        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<LoaiHinhKhenThuongDto>>> GetPaged([FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _dmLoaiHinhKhenThuongService.GetPagedAsync(search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<LoaiHinhKhenThuongDto> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }

        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<LoaiHinhKhenThuongDto>>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _dmLoaiHinhKhenThuongService.GetAllAsync(cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<LoaiHinhKhenThuongDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<LoaiHinhKhenThuongDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dmLoaiHinhKhenThuongService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy danh mục." });
            return Ok(new ApiResponse<LoaiHinhKhenThuongDto> { IsSuccess = true, Message = "Lấy thông tin danh mục thành công.", Data = result });
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<LoaiHinhKhenThuongDto>>> UpSert([FromBody] LoaiHinhKhenThuongDto request, CancellationToken cancellationToken = default)
        {
            var result = await _dmLoaiHinhKhenThuongService.SaveAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<LoaiHinhKhenThuongDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<LoaiHinhKhenThuongDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dmLoaiHinhKhenThuongService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
    }
}
