using Microsoft.AspNetCore.Mvc;
using QuanTriService.Common;
using QuanTriService.DataAccess.Entities;
using QuanTriService.Dtos.DiaBan;
using QuanTriService.Services.DiaBan.Interfaces;

namespace QuanTriService.Controllers
{
    [ApiController]
    [Route("api/danh-muc/dia-ban")]
    public class DiaBanController(IDiaBanService diaBanService) : Controller
    {
        private readonly IDiaBanService _diaBanService = diaBanService;
        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<DanhSachDiaBan>>> GetPaged([FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _diaBanService.GetPagedAsync(search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<DanhSachDiaBan> { IsSuccess = true, Message = "Lấy danh sách địa bàn thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }
        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<DanhSachDiaBan>>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _diaBanService.GetAllAsync(cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<DanhSachDiaBan>> { IsSuccess = true, Message = "Lấy danh sách địa bàn thành công.", Data = items });
        }
        [HttpGet("children/{parentId:guid}")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<DiaBanDto>>>> GetChildren(Guid parentId, CancellationToken cancellationToken = default)
        {
            var items = await _diaBanService.GetChildrenAsync(parentId, cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<DiaBanDto>> { IsSuccess = true, Message = "Lấy danh sách địa bàn con thành công.", Data = items });
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<DiaBanDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _diaBanService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy địa bàn." });
            return Ok(new ApiResponse<DiaBanDto> { IsSuccess = true, Message = "Lấy thông tin địa bàn thành công.", Data = result });
        }
        [HttpGet("next-sort-order")]
        public async Task<ActionResult<ApiResponse<int>>> GetNextSortOrder([FromQuery] Guid parentId, CancellationToken cancellationToken = default)
        {
            var next = await _diaBanService.GetNextSortOrderAsync(parentId, cancellationToken);
            return Ok(new ApiResponse<int> { IsSuccess = true, Message = "Lấy thứ tự sắp xếp tiếp theo thành công.", Data = next });
        }
        [HttpPost]
        public async Task<ActionResult<ApiResponse<DiaBanDto>>> Create([FromBody] ThemDiaBanRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _diaBanService.CreateAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<DiaBanDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<DiaBanDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResponse<DiaBanDto>>> Update([FromBody] SuaDiaBanRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _diaBanService.UpdateAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<DiaBanDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<DiaBanDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _diaBanService.DeleteCascadeAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
    }
}
