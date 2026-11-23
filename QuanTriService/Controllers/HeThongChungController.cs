
using Microsoft.AspNetCore.Mvc;
using QuanTriService.Common;
using QuanTriService.Services.System.Interfaces;
using QuanTriService.Dtos.System;

namespace QuanTriService.Controllers
{
    [ApiController]
    [Route("api/system/cau-hinh-he-thong")]
    public class HeThongChungController(IHeThongChungService heThongChungService) : ControllerBase
    {
        private readonly IHeThongChungService _heThongChungService = heThongChungService;

        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<HeThongChungDto>>> GetPaged([FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _heThongChungService.GetPagedAsync(search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<HeThongChungDto> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }

        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<HeThongChungDto>>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _heThongChungService.GetAllAsync(cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<HeThongChungDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<HeThongChungDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _heThongChungService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy danh mục." });
            return Ok(new ApiResponse<HeThongChungDto> { IsSuccess = true, Message = "Lấy thông tin danh mục thành công.", Data = result });
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<HeThongChungDto>>> UpSert([FromBody] HeThongChungDto request, CancellationToken cancellationToken = default)
        {
            var result = await _heThongChungService.SaveAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<HeThongChungDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<HeThongChungDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _heThongChungService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
    }
}
