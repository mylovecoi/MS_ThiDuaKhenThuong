using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanTriService.Services.DiaBan.Interfaces;
using QuanTriService.Services.DiaBan;
using QuanTriService.Services.TaiKhoan.Interfaces;
using QuanTriService.Common;
using QuanTriService.Dtos.DonVi;
using QuanTriService.Dtos.TaiKhoan;
using QuanTriService.Dtos.DiaBan;

namespace QuanTriService.Controllers
{

    [ApiController]
    [Route("api/he-thong/tai-khoan")]
    public class TaiKhoanController(ITaiKhoanService taiKhoanService) : ControllerBase
    {
        private readonly ITaiKhoanService _taiKhoanService = taiKhoanService;

        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<TaiKhoanDto>>> GetPaged([FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _taiKhoanService.GetPagedAsync(search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<TaiKhoanDto> { IsSuccess = true, Message = "Lấy danh sách tài khoản thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }

        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<TaiKhoanDto>>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _taiKhoanService.GetAllAsync(cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<TaiKhoanDto>> { IsSuccess = true, Message = "Lấy danh sách tài khoản thành công.", Data = items });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<TaiKhoanDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _taiKhoanService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy tài khoản." });
            return Ok(new ApiResponse<TaiKhoanDto> { IsSuccess = true, Message = "Lấy thông tin tài khoản thành công.", Data = result });
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<TaiKhoanDto>>> Create([FromBody] ThemTaiKhoanRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _taiKhoanService.CreateAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<TaiKhoanDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<TaiKhoanDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResponse<TaiKhoanDto>>> Update([FromBody] SuaTaiKhoanRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _taiKhoanService.UpdateAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<TaiKhoanDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<TaiKhoanDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _taiKhoanService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }

        [HttpGet("IsTiepNhan")]
        public async Task<ActionResult<ApiResponse>> IsTiepNhan(Guid MaDonVi, CancellationToken cancellationToken = default)
        {
            var result = await _taiKhoanService.IsTiepNhan(MaDonVi, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
    }
}
