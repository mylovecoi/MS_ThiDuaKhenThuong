using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanTriService.Common;
using QuanTriService.Dtos.NhomTaiKhoan;
using QuanTriService.Dtos.Permission;
using QuanTriService.Services.Permissions;

namespace QuanTriService.Controllers
{
    [Route("api/he-thong/permission")]
    [ApiController]
    public class PermissionController(IPermissionService permissionService) : ControllerBase
    {
        public readonly IPermissionService _permissionService = permissionService;

        [HttpGet]
        public async Task<ActionResult<PagedApiResponse<PermissionDto>>> GetPaged([FromQuery] string? search, [FromQuery] int pageSize = 5, [FromQuery] int pageCurrent = 1, CancellationToken cancellationToken = default)
        {
            var result = await _permissionService.GetPagedAsync(search, pageSize, pageCurrent, cancellationToken);
            return Ok(new PagedApiResponse<PermissionDto> { IsSuccess = true, Message = "Lấy danh sách permission thành công.", Data = result.Items, TotalCount = result.TotalCount, PageSize = pageSize, PageCurrent = pageCurrent });
        }

        [HttpGet("options")]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<PermissionDto>>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _permissionService.GetAllAsync(cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<PermissionDto>> { IsSuccess = true, Message = "Lấy danh sách permission thành công.", Data = items });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<PermissionDto>>> GetById(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _permissionService.GetByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new ApiResponse { IsSuccess = false, Message = "Không tìm thấy permission." });
            return Ok(new ApiResponse<PermissionDto> { IsSuccess = true, Message = "Lấy thông tin permission thành công.", Data = result });
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<PermissionDto>>> Create([FromBody] ThemPermissionRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _permissionService.CreateAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<PermissionDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<PermissionDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResponse<PermissionDto>>> Update([FromBody] SuaPermissionRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _permissionService.UpdateAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new ApiResponse<PermissionDto> { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse<PermissionDto> { IsSuccess = true, Message = result.Message, Data = result.Data });
        }
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _permissionService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound(new ApiResponse { IsSuccess = false, Message = result.Message });
            return Ok(new ApiResponse { IsSuccess = true, Message = result.Message });
        }
    }
}
