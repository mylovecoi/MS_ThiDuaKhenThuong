using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLKhenThuongService.Common;
using QLKhenThuongService.Dtos.KhenThuong;
using QLKhenThuongService.Services.KhenThuong.Interfaces;

namespace QLKhenThuongService.Controllers.CumKhoi
{
    [Route("api/cum-khoi/ho-so-de-nghi-khen-thuong")]
    [ApiController]
    public class HoSoDeNghiKhenThuongCumKhoiController
        (
        IDsHoSoKhenThuongService hoSoKhenThuongService,
        IDsHoSoKtCaNhanService hoSoKtCaNhanService,
        IDsHoSoKtTapTheService hoSoKtTapTheService,
        IDsHoSoKtTaiLieuService hoSoKtTaiLieuService
        ) : ControllerBase
    {
        private readonly IDsHoSoKhenThuongService _hoSoKhenThuongService = hoSoKhenThuongService;
        private readonly IDsHoSoKtCaNhanService _hoSoKtCaNhanService = hoSoKtCaNhanService;
        private readonly IDsHoSoKtTapTheService _hoSoKtTapTheService = hoSoKtTapTheService;
        private readonly IDsHoSoKtTaiLieuService _hoSoKtTaiLieuService = hoSoKtTaiLieuService;

        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<DsHoSoKhenThuongDto>>> GetPaged([FromQuery] Guid MaDonVi, [FromQuery] Guid LoaiHinhKtId, [FromQuery] string Nam, [FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default, [FromQuery] bool isCumKhoi = true, [FromQuery] Guid? maCumKhoi = null)
        {
            var result = await _hoSoKhenThuongService.GetPagedAsync(MaDonVi, LoaiHinhKtId, Nam, search, pageSize, pageCurrent, cancellationToken, isCumKhoi, maCumKhoi);
            return Ok(new PagedApiResponse<DsHoSoKhenThuongDto> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }
        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<DsHoSoKhenThuongDto>>>> GetAll([FromQuery] Guid MaDonVi, [FromQuery] Guid LoaiHinhKtId, [FromQuery] string Nam, CancellationToken cancellationToken = default, [FromQuery] bool isCumKhoi = true, [FromQuery] Guid? maCumKhoi = null)
        {
            var items = await _hoSoKhenThuongService.GetAllAsync(MaDonVi, LoaiHinhKtId, Nam, cancellationToken,isCumKhoi,maCumKhoi);
            return Ok(new ApiResponse<IReadOnlyList<DsHoSoKhenThuongDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<DsHoSoKhenThuongDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKhenThuongService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy." });
            return Ok(new ApiResponse<DsHoSoKhenThuongDto> { IsSuccess = true, Message = "Lấy thông tin thành công.", Data = result });
        }
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKhenThuongService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
        [HttpPost]
        public async Task<ActionResult<ApiResponse<DsHoSoKhenThuongDto>>> Them([FromBody] CreateHoSoKhenThuongDto request, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKhenThuongService.CreateAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<DsHoSoKhenThuongDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<DsHoSoKhenThuongDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
        [HttpPut]
        public async Task<ActionResult<ApiResponse<DsHoSoKhenThuongDto>>> ThayDoi([FromBody] UpdateHoSoKhenThuongDto request, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKhenThuongService.UpdateAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<DsHoSoKhenThuongDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<DsHoSoKhenThuongDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
        [HttpGet("ca-nhan")]
        public async Task<ActionResult<PagedApiResponse<DsHoSoKhenThuong_CaNhanDto>>> GetCaNhanPaged([FromQuery] Guid HoSoKtId, [FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKtCaNhanService.GetPagedAsync(HoSoKtId, search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<DsHoSoKhenThuong_CaNhanDto> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }
        [HttpGet("ca-nhan/options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<DsHoSoKhenThuong_CaNhanDto>>>> GetCaNhanAll([FromQuery] Guid HoSoKtId, CancellationToken cancellationToken = default)
        {
            var items = await _hoSoKtCaNhanService.GetAllAsync(HoSoKtId, cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<DsHoSoKhenThuong_CaNhanDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }
        [HttpGet("ca-nhan/{id:guid}")]
        public async Task<ActionResult<ApiResponse<DsHoSoKhenThuong_CaNhanDto>>> GetCaNhanById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKtCaNhanService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy." });
            return Ok(new ApiResponse<DsHoSoKhenThuong_CaNhanDto> { IsSuccess = true, Message = "Lấy thông tin thành công.", Data = result });
        }
        [HttpPost("ca-nhan")]
        public async Task<ActionResult<ApiResponse<DsHoSoKhenThuong_CaNhanDto>>> SaveCaNhan([FromBody] DsHoSoKhenThuong_CaNhanDto request, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKtCaNhanService.SaveAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<DsHoSoKhenThuong_CaNhanDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<DsHoSoKhenThuong_CaNhanDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
        [HttpDelete("ca-nhan/{id:guid}")]
        public async Task<ActionResult<ApiResponse>> DelCaNhan(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKtCaNhanService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }

        [HttpGet("tap-the")]
        public async Task<ActionResult<PagedApiResponse<DsHoSoKhenThuong_TapTheDto>>> GetTapThePaged([FromQuery] Guid HoSoKtId, [FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKtTapTheService.GetPagedAsync(HoSoKtId, search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<DsHoSoKhenThuong_TapTheDto> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }
        [HttpGet("tap-the/options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<DsHoSoKhenThuong_TapTheDto>>>> GetTapTheAll([FromQuery] Guid HoSoKtId, CancellationToken cancellationToken = default)
        {
            var items = await _hoSoKtTapTheService.GetAllAsync(HoSoKtId, cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<DsHoSoKhenThuong_TapTheDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }
        [HttpGet("tap-the/{id:guid}")]
        public async Task<ActionResult<ApiResponse<DsHoSoKhenThuong_TapTheDto>>> GetTapTheById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKtTapTheService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy." });
            return Ok(new ApiResponse<DsHoSoKhenThuong_TapTheDto> { IsSuccess = true, Message = "Lấy thông tin thành công.", Data = result });
        }
        [HttpPost("tap-the")]
        public async Task<ActionResult<ApiResponse<DsHoSoKhenThuong_TapTheDto>>> SaveTapThe([FromBody] DsHoSoKhenThuong_TapTheDto request, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKtTapTheService.SaveAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<DsHoSoKhenThuong_TapTheDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<DsHoSoKhenThuong_TapTheDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
        [HttpDelete("tap-the/{id:guid}")]
        public async Task<ActionResult<ApiResponse>> DelTapThe(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKtTapTheService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }

        [HttpGet("tai-lieu")]
        public async Task<ActionResult<PagedApiResponse<DsHoSoKhenThuong_TaiLieuDto>>> GetTaiLieuPaged([FromQuery] Guid HoSoKtId, [FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKtTaiLieuService.GetPagedAsync(HoSoKtId, search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<DsHoSoKhenThuong_TaiLieuDto> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }
        [HttpGet("tai-lieu/options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<DsHoSoKhenThuong_TaiLieuDto>>>> GetTaiLieuAll([FromQuery] Guid HoSoKtId, CancellationToken cancellationToken = default)
        {
            var items = await _hoSoKtTaiLieuService.GetAllAsync(HoSoKtId, cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<DsHoSoKhenThuong_TaiLieuDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }
        [HttpGet("tai-lieu/{id:guid}")]
        public async Task<ActionResult<ApiResponse<DsHoSoKhenThuong_TaiLieuDto>>> GetTaiLieuById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKtTaiLieuService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy." });
            return Ok(new ApiResponse<DsHoSoKhenThuong_TaiLieuDto> { IsSuccess = true, Message = "Lấy thông tin thành công.", Data = result });
        }
        [HttpPost("tai-lieu")]
        public async Task<ActionResult<ApiResponse<DsHoSoKhenThuong_TaiLieuDto>>> ThemTaiLieu([FromBody] DsHoSoKhenThuong_TaiLieuDto request, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKtTaiLieuService.ThemTaiLieuAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<DsHoSoKhenThuong_TaiLieuDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<DsHoSoKhenThuong_TaiLieuDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
        [HttpPatch("tai-lieu")]
        public async Task<ActionResult<ApiResponse<DsHoSoKhenThuong_TaiLieuDto>>> SuaTaiLieu([FromBody] DsHoSoKhenThuong_TaiLieuDto request, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKtTaiLieuService.SuaTaiLieuAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<DsHoSoKhenThuong_TaiLieuDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<DsHoSoKhenThuong_TaiLieuDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
        [HttpDelete("tai-lieu/{id:guid}")]
        public async Task<ActionResult<ApiResponse>> DelTaiLieu(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKtTaiLieuService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }

        [HttpPost("chuyen-ho-so")]
        public async Task<ActionResult<ApiResponse>> ChuyenHoSo(ChuyenHoSoDto request, CancellationToken cancellationToken = default)
        {
            var result = await _hoSoKhenThuongService.ChuyenHoSoAsync(request, cancellationToken);
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }

        [HttpGet("lay-ly-do")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<LyDoDto>>>> LayLyDo(LyDoDto request, CancellationToken cancellationToken = default)
        {
            var items = await _hoSoKhenThuongService.LayLyDoAsync(request, cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<LyDoDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }
    }
}
