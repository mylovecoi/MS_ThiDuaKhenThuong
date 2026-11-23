namespace ThiDuaKhenThuong.Shared.Auth
{
    public interface ICurrentUserService
    {
        Guid? UserId { get; }
        string? Username { get; }
        Guid? DonViId { get; }
        Guid? GroupPermissionId { get; }
        bool IsSSA { get; }
        bool IsSoNoiVu { get; }
        bool IsSsaOrSoNoiVu => IsSSA || IsSoNoiVu;
        bool IsAuthenticated { get; }
    }
}
