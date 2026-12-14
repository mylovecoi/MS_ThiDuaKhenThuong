using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QLKhenThuongService.Common;
using QLKhenThuongService.Dtos.KhenThuong;
using QLKhenThuongService.Services.KhenThuong.Interfaces;

namespace QLKhenThuongService.Controllers.CumKhoi
{
    [Route("api/cum-khoi/xet-duyet-ho-so")]
    [ApiController]
    public class XdHoSoDeNghiKhenThuongCumKhoiController
                (
        IXdHoSoDeNghiKhenThuongService xdHoSoDeNghiKhenThuongService,
        IDsHoSoKtCaNhanService hoSoKtCaNhanService,
        IDsHoSoKtTapTheService hoSoKtTapTheService,
        IDsHoSoKtTaiLieuService hoSoKtTaiLieuService
        )
        : ControllerBase
    {
        private readonly IXdHoSoDeNghiKhenThuongService _xdHoSoDeNghiKhenThuongService = xdHoSoDeNghiKhenThuongService;
        private readonly IDsHoSoKtCaNhanService _hoSoKtCaNhanService = hoSoKtCaNhanService;
        private readonly IDsHoSoKtTapTheService _hoSoKtTapTheService = hoSoKtTapTheService;
        private readonly IDsHoSoKtTaiLieuService _hoSoKtTaiLieuService = hoSoKtTaiLieuService;

        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<DsHoSoKhenThuongDto>>> GetPaged([FromQuery] Guid MaDonVi, [FromQuery] Guid LoaiHinhKtId, [FromQuery] string Nam, [FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default, [FromQuery] bool isCumKhoi = true, [FromQuery] Guid? maCumKhoi = null)
        {
            var result = await _xdHoSoDeNghiKhenThuongService.GetPagedAsync(MaDonVi, LoaiHinhKtId, Nam, search, pageSize, pageCurrent, cancellationToken,isCumKhoi,maCumKhoi);
            return Ok(new PagedApiResponse<DsHoSoKhenThuongDto> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }
        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<DsHoSoKhenThuongDto>>>> GetAll([FromQuery] Guid MaDonVi, [FromQuery] Guid LoaiHinhKtId, [FromQuery] string Nam, CancellationToken cancellationToken = default, [FromQuery] bool isCumKhoi = true, [FromQuery] Guid? maCumKhoi = null)
        {
            var items = await _xdHoSoDeNghiKhenThuongService.GetAllAsync(MaDonVi, LoaiHinhKtId, Nam, cancellationToken, isCumKhoi, maCumKhoi);
            return Ok(new ApiResponse<IReadOnlyList<DsHoSoKhenThuongDto>> { IsSuccess = true, Message = "Lấy danh sách thành công.", Data = items });
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<DsHoSoKhenThuongDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _xdHoSoDeNghiKhenThuongService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy." });
            return Ok(new ApiResponse<DsHoSoKhenThuongDto> { IsSuccess = true, Message = "Lấy thông tin thành công.", Data = result });
        }
        [HttpPost("tra-lai-ho-so")]
        public async Task<ActionResult<ApiResponse>> TraLaiHoSo(TraLaiDto request, CancellationToken cancellationToken = default)
        {
            var result = await _xdHoSoDeNghiKhenThuongService.TraHoSoAsync(request.Id, request.LyDo, cancellationToken);
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
    }
}
