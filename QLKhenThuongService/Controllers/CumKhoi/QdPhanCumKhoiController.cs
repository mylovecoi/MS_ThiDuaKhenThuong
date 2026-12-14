using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLKhenThuongService.Common;
using QLKhenThuongService.Dtos.CumKhoi;
using QLKhenThuongService.Dtos.KhenThuong;
using QLKhenThuongService.Services.CumKhoi.Interfaces;
using QLKhenThuongService.Services.KhenThuong;

namespace QLKhenThuongService.Controllers.CumKhoi
{
    [Route("api/cum-khoi/quyet-dinh-phan-cum-khoi")]
    [ApiController]
    public class QdPhanCumKhoiController
        (
        IQdPhanCumKhoiService qdPhanCumKhoiService
        ) : ControllerBase
    {
        private readonly IQdPhanCumKhoiService _qdPhanCumKhoiService = qdPhanCumKhoiService;

        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<DsHoSoKhenThuongDto>>> GetPaged( [FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _qdPhanCumKhoiService.GetPagedAsync( search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<QdPhanCumKhoiDto> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }
        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<QdPhanCumKhoiDto>>>> GetAll( CancellationToken cancellationToken = default)
        {
            var items = await _qdPhanCumKhoiService.GetAllAsync( cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<QdPhanCumKhoiDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<QdPhanCumKhoiDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _qdPhanCumKhoiService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy." });
            return Ok(new ApiResponse<QdPhanCumKhoiDto> { IsSuccess = true, Message = "Lấy thông tin thành công.", Data = result });
        }
        [HttpPost]
        public async Task<ActionResult<ApiResponse<QdPhanCumKhoiDto>>> Save([FromBody] QdPhanCumKhoiDto request, CancellationToken cancellationToken = default)
        {
            var result = await _qdPhanCumKhoiService.SaveAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<QdPhanCumKhoiDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<QdPhanCumKhoiDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _qdPhanCumKhoiService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
    }
}
