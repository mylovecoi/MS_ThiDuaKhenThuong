using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanTriService.Common;
using QuanTriService.Dtos.DanhMuc;
using QuanTriService.Services.DanhMuc.Interfaces;
using QuanTriService.Services.DanhMuc;

namespace QuanTriService.Controllers.DanhMuc
{

    [ApiController]
    [Route("api/danh-muc/nguon-thu-chi-quy")]
    public class DmNguonThuChiQuyController(IDmNguonThuChiQuyService dmNguonThuChiQuyService) : ControllerBase
    {
        private readonly IDmNguonThuChiQuyService _dmNguonThuChiQuyService = dmNguonThuChiQuyService;

        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<NguonThuChiQuyDto>>> GetPaged([FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _dmNguonThuChiQuyService.GetPagedAsync(search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<NguonThuChiQuyDto> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }

        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<NguonThuChiQuyDto>>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _dmNguonThuChiQuyService.GetAllAsync(cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<NguonThuChiQuyDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<NguonThuChiQuyDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dmNguonThuChiQuyService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy danh mục." });
            return Ok(new ApiResponse<NguonThuChiQuyDto> { IsSuccess = true, Message = "Lấy thông tin danh mục thành công.", Data = result });
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<NguonThuChiQuyDto>>> UpSert([FromBody] NguonThuChiQuyDto request, CancellationToken cancellationToken = default)
        {
            var result = await _dmNguonThuChiQuyService.SaveAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<NguonThuChiQuyDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<NguonThuChiQuyDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dmNguonThuChiQuyService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
    }
}
