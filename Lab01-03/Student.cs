namespace Lap1_3_THAIPHUNGNHI_24800600678
{
    public class Student : Person
    {
        public double DiemTB { get; set; }
        public string? SoDienThoai { get; set; }

        public Student(string maSo, string hoTen, string khoa, double diemTB, string? soDienThoai)
            : base(maSo, hoTen, khoa)
        {
            DiemTB = diemTB;
            SoDienThoai = soDienThoai;
        }

        public string XepLoaiHocLuc()
        {
            if (DiemTB >= 9.0) return "Xuất sắc";
            if (DiemTB >= 8.0) return "Giỏi";
            if (DiemTB >= 6.5) return "Khá";
            if (DiemTB >= 5.0) return "Trung bình";
            return "Yếu";
        }

        public override string ToString()
        {
            string sdtHienThi = string.IsNullOrWhiteSpace(SoDienThoai) ? "(Không có)" : SoDienThoai;
            return $"[SV] Mã số: {MaSo} | Họ tên: {HoTen} | Khoa: {Khoa} | Điểm TB: {DiemTB:0.00} | Xếp loại: {XepLoaiHocLuc()} | SĐT: {sdtHienThi}";
        }
    }
}