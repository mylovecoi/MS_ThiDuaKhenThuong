using Microsoft.AspNetCore.Mvc;
using QuanTriService.Services.DiaBan.Interfaces;
using QuanTriService.Services.DiaBan;
using QuanTriService.Services.DonVi.Interfaces;
using QuanTriService.Common;
using QuanTriService.DataAccess.Entities;
using QuanTriService.Dtos.DonVi;
using QuanTriService.Dtos.DiaBan;

namespace QuanTriService.Controllers
{
    [ApiController]
    [Route("api/danh-muc/don-vi")]
    public class DonViController(IDonViService donViService):Controller
    {
        private readonly IDonViService _donViService = donViService;

        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<DonViDto>>> GetPaged([FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _donViService.GetPagedAsync(search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<DonViDto> { IsSuccess = true, Message = "Lấy danh sách đơn vị thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }

        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<DonViDto>>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _donViService.GetAllAsync(cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<DonViDto>> { IsSuccess = true, Message = "Lấy danh sách đơn vị thành công.", Data = items });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<DonViDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _donViService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy đơn vị." });
            return Ok(new ApiResponse<DonViDto> { IsSuccess = true, Message = "Lấy thông tin đơn vị thành công.", Data = result });
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<DonViDto>>> Create([FromBody] ThemDonViRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _donViService.CreateAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<DonViDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<DonViDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResponse<DonViDto>>> Update([FromBody] SuaDonViRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _donViService.UpdateAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<DonViDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<DonViDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _donViService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
        [HttpGet("lay-don-vi")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<DonViDto>>>> GetDsDonVi(string? ChucNang = null,CancellationToken cancellationToken = default)
        {
            var items = await _donViService.GetDonViAsync(ChucNang,cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<DonViDto>> { IsSuccess = true, Message = "Lấy danh sách đơn vị thành công.", Data = items });
        }
    }
}
