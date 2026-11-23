namespace PhongTraoThiDuaService.DataAccess
{
    public class BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime NgayTao { get; set; } = DateTime.UtcNow.AddHours(7);
        public DateTime NgayCapNhat { get; set; } = DateTime.UtcNow.AddHours(7);
    }
}
