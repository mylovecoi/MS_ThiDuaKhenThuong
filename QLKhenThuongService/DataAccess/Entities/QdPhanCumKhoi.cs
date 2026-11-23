namespace QLKhenThuongService.DataAccess.Entities
{
    public class QdPhanCumKhoi:BaseEntity
    {
        public string? SoQd { get; set; }
        public Guid? DonViBanHanhId { get; set; }
        public DateTime? NgayQd { get; set; }
        public DateTime? NgayApDung { get; set; }
        public string? NoiDung { get; set; }
        public bool TinhTrang { get; set; } = true;

    }
}
