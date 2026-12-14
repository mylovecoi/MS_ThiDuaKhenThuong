namespace QLKhenThuongService.Dtos.CumKhoi
{
    public class QdPhanCumKhoiDto
    {
        public Guid? Id { get; set; }
        public string? SoQd { get; set; }
        public Guid? DonViBanHanhId { get; set; }
        public DateTime? NgayQd { get; set; }
        public DateTime? NgayApDung { get; set; }
        public string? NoiDung { get; set; }
        public bool TinhTrang { get; set; }
        public string? TenDonVi { get; internal set; }
    }
}
