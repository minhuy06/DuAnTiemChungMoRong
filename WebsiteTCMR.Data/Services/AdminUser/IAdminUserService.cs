using WebsiteTCMR.Data.Services.Common;
using WebsiteTCMR.Shared.DTOs.AdminUser;

namespace WebsiteTCMR.Data.Services.AdminUser;

public interface IAdminUserService
{
    Task<List<UserListItemDto>> GetUsersAsync(string? keyword, string? maVaiTro, string? trangThai);
    Task<List<RoleOptionDto>> GetRolesAsync(bool staffRolesOnly = false);
    Task<List<RoomOptionDto>> GetActiveRoomsAsync();

    Task<ServiceResult<string>> CreateStaffAsync(CreateStaffUserDto dto);
    Task<ServiceResult<UpdateStaffUserDto>> GetStaffForEditAsync(string maTk);
    Task<ServiceResult<object>> UpdateStaffAsync(UpdateStaffUserDto dto, string currentAdminMaTk);

    Task<ServiceResult<UpdateParentUserDto>> GetParentForEditAsync(string maTk);
    Task<ServiceResult<object>> UpdateParentAsync(UpdateParentUserDto dto);

    Task<ServiceResult<object>> ToggleLockAsync(string targetMaTk, string currentAdminMaTk);
    Task<ServiceResult<object>> ResetPasswordAsync(string targetMaTk, string newPassword);
}
