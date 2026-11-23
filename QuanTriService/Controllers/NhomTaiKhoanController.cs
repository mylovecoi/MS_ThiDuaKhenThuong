using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanTriService.Common;
using QuanTriService.Dtos.DonVi;
using QuanTriService.Dtos.NhomTaiKhoan;
using QuanTriService.Dtos.NhomTaiKhoan_PhanQuyen;
using QuanTriService.Dtos.TaiKhoan;
using QuanTriService.Services.DsNhomTaiKhoan.Interfaces;

namespace QuanTriService.Controllers
{
    [Route("api/danh-muc/nhom-chuc-nang")]
    [ApiController]
    public class NhomTaiKhoanController(INhomTaiKhoanService nhomTaiKhoanService) : ControllerBase
    {
        private readonly INhomTaiKhoanService _nhomTaiKhoanService = nhomTaiKhoanService;
        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<NhomTaiKhoanDto>>> GetPaged([FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _nhomTaiKhoanService.GetPagedAsync(search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<NhomTaiKhoanDto> { IsSuccess = true, Message = "Lấy danh sách tài khoản thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }

        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<NhomTaiKhoanDto>>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _nhomTaiKhoanService.GetAllAsync(cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<NhomTaiKhoanDto>> { IsSuccess = true, Message = "Lấy danh sách tài khoản thành công.", Data = items });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<NhomTaiKhoanDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _nhomTaiKhoanService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy tài khoản." });
            return Ok(new ApiResponse<NhomTaiKhoanDto> { IsSuccess = true, Message = "Lấy thông tin tài khoản thành công.", Data = result });
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<NhomTaiKhoanDto>>> Create([FromBody] ThemNhomTaiKhoanRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _nhomTaiKhoanService.CreateAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<NhomTaiKhoanDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<NhomTaiKhoanDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResponse<NhomTaiKhoanDto>>> Update([FromBody] SuaNhomTaiKhoanRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _nhomTaiKhoanService.UpdateAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<NhomTaiKhoanDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<NhomTaiKhoanDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _nhomTaiKhoanService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }

        [HttpPost("phan-quyen")]
        public async Task<ActionResult<ApiResponse<NhomTaiKhoanPhanQuyenDto>>> PhanQuyen([FromBody] UpsertNhomTaiKhoanPhanQuyenRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _nhomTaiKhoanService.PhanQuyenAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<NhomTaiKhoanPhanQuyenDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<NhomTaiKhoanPhanQuyenDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
    }
}

