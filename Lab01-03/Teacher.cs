namespace Lap1_3_THAIPHUNGNHI_24800600678
{
    public class Teacher : Person
    {
        public string ChuyenMon { get; set; }

        public Teacher(string maSo, string hoTen, string khoa, string chuyenMon)
            : base(maSo, hoTen, khoa)
        {
            ChuyenMon = chuyenMon;
        }

        public override string ToString()
        {
            return $"[GV] Mã số: {MaSo} | Họ tên: {HoTen} | Khoa: {Khoa} | Chuyên môn: {ChuyenMon}";
        }
    }
}