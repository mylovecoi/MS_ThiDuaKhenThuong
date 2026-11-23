namespace QuanTriService.Dtos.DiaBan
{
    public class DiaBanDto
    {
        public Guid Id { get; set; }
        public string? TenDiaBan { get; set; }
        public string? CapDo { get; set; }
        public string? GhiChu { get; set; }
        public Guid? MaDonViQL { get; set; }
        public Guid? MaDiaBanQL { get; set; }
        public Guid? MaDonViKT { get; set; }
        public Guid? MaDonViQLNganh { get; set; }
        public string? PhanLoai { get; set; }
        public string? TrangThai { get; set; }
        public DateTime? NgayDung { get; set; }
        public string? LyDo { get; set; }
        public string? TenDiaBanQL { get; set; }
        public int? STTSapXep { get; set; }
        public List<DiaBanDto> Children { get; set; } = new List<DiaBanDto>();
    }
}
