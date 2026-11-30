using Lap1_3_THAIPHUNGNHI_24800600678;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

List<Person> danhSach = new List<Person>();
bool tiepTuc = true;

while (tiepTuc)
{
    Console.WriteLine("\n===== QUAN LY SINH VIEN VA GIANG VIEN =====");
    Console.WriteLine("1. Them sinh vien");
    Console.WriteLine("2. Them giao vien");
    Console.WriteLine("3. Xuat danh sach sinh vien");
    Console.WriteLine("4. Xuat danh sach giao vien");
    Console.WriteLine("5. So luong tung danh sach (tong so sinh vien, tong so giao vien)");
    Console.WriteLine("6. Xuat danh sach sinh vien thuoc khoa \"CNTT\"");
    Console.WriteLine("7. Xuat danh sach giao vien co chuyen mon chua \"Lap trinh\"");
    Console.WriteLine("8. Xuat sinh vien co diem trung binh cao nhat va thuoc khoa \"CNTT\"");
    Console.WriteLine("9. Thong ke so luong theo tung xep loai hoc luc");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon chuc nang: ");

    string? luaChon = Console.ReadLine();

    switch (luaChon)
    {
        case "1":
            ThemSinhVien();
            break;
        case "2":
            ThemGiaoVien();
            break;
        case "3":
            XuatDanhSachSV(LayDanhSachSV());
            break;
        case "4":
            XuatDanhSachGV(LayDanhSachGV());
            break;
        case "5":
            ThongKeSoLuong();
            break;
        case "6":
            LocSinhVienCNTT();
            break;
        case "7":
            LocGiaoVienLapTrinh();
            break;
        case "8":
            SinhVienCNTTDiemCaoNhat();
            break;
        case "9":
            ThongKeXepLoaiHocLuc();
            break;
        case "0":
            tiepTuc = false;
            break;
        default:
            Console.WriteLine("=> Lua chon khong hop le!");
            break;
    }

    if (tiepTuc)
    {
        Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
        Console.ReadKey(true);
    }
}

IEnumerable<Student> LayDanhSachSV() => danhSach.OfType<Student>();
IEnumerable<Teacher> LayDanhSachGV() => danhSach.OfType<Teacher>();

bool IsMaSoTonTai(string maSo) =>
    danhSach.Any(p => p.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase));

string NhapMaSoKhongTrung()
{
    while (true)
    {
        Console.Write("Mã số: ");
        string maSo = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(maSo))
        {
            Console.WriteLine("=> Mã số không được để trống, vui lòng nhập lại.");
            continue;
        }

        if (IsMaSoTonTai(maSo))
        {
            Console.WriteLine("=> Mã số đã tồn tại trong hệ thống, vui lòng nhập mã khác.");
            continue;
        }

        return maSo;
    }
}

string NhapChuoiBatBuoc(string loiNhac)
{
    while (true)
    {
        Console.Write(loiNhac);
        string giaTri = (Console.ReadLine() ?? "").Trim();
        if (!string.IsNullOrWhiteSpace(giaTri))
        {
            return giaTri;
        }
        Console.WriteLine("=> Thông tin này không được để trống, vui lòng nhập lại.");
    }
}

double NhapDiemTB()
{
    while (true)
    {
        Console.Write("Điểm trung bình (0.0 - 10.0): ");
        string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

        if (double.TryParse(
                input,
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out double diem)
            && !double.IsNaN(diem)
            && !double.IsInfinity(diem)
            && diem >= 0.0
            && diem <= 10.0)
        {
            return diem;
        }

        Console.WriteLine("=> Điểm TB phải là số hợp lệ trong khoảng từ 0.0 đến 10.0. Vui lòng nhập lại.");
    }
}

void ThemSinhVien()
{
    Console.WriteLine("\n--- THEM SINH VIEN ---");
    string maSo = NhapMaSoKhongTrung();
    string hoTen = NhapChuoiBatBuoc("Họ tên: ");
    string khoa = NhapChuoiBatBuoc("Khoa: ");
    double diemTB = NhapDiemTB();

    Console.Write("Số điện thoại (có thể bỏ trống): ");
    string? sdtInput = Console.ReadLine();
    string? soDienThoai = string.IsNullOrWhiteSpace(sdtInput) ? null : sdtInput.Trim();

    danhSach.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));
    Console.WriteLine("=> Thêm sinh viên thành công!");
}

void ThemGiaoVien()
{
    Console.WriteLine("\n--- THEM GIAO VIEN ---");
    string maSo = NhapMaSoKhongTrung();
    string hoTen = NhapChuoiBatBuoc("Họ tên: ");
    string khoa = NhapChuoiBatBuoc("Khoa: ");
    string chuyenMon = NhapChuoiBatBuoc("Chuyên môn: ");

    danhSach.Add(new Teacher(maSo, hoTen, khoa, chuyenMon));
    Console.WriteLine("=> Thêm giảng viên thành công!");
}

void XuatDanhSachSV(IEnumerable<Student> dsSV)
{
    Console.WriteLine("\n--- DANH SACH SINH VIEN ---");
    List<Student> list = dsSV.ToList();
    if (list.Count == 0)
    {
        Console.WriteLine("(Không có sinh viên nào)");
        return;
    }

    foreach (Student sv in list)
    {
        Console.WriteLine(sv);
    }
}

void XuatDanhSachGV(IEnumerable<Teacher> dsGV)
{
    Console.WriteLine("\n--- DANH SACH GIANG VIEN ---");
    List<Teacher> list = dsGV.ToList();
    if (list.Count == 0)
    {
        Console.WriteLine("(Không có giảng viên nào)");
        return;
    }

    foreach (Teacher gv in list)
    {
        Console.WriteLine(gv);
    }
}

void ThongKeSoLuong()
{
    int soLuongSV = LayDanhSachSV().Count();
    int soLuongGV = LayDanhSachGV().Count();

    Console.WriteLine("\n--- SO LUONG TUNG DANH SACH ---");
    Console.WriteLine($"Tổng số sinh viên: {soLuongSV}");
    Console.WriteLine($"Tổng số giảng viên: {soLuongGV}");
}

void LocSinhVienCNTT()
{
    Console.WriteLine("\n--- DANH SACH SINH VIEN KHOA \"CNTT\" ---");
    var dsCNTT = LayDanhSachSV()
        .Where(sv => sv.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase));

    XuatDanhSachSV(dsCNTT);
}

void LocGiaoVienLapTrinh()
{
    Console.WriteLine("\n--- DANH SACH GIANG VIEN CHUYEN MON CHUA \"Lap trinh\" ---");
    var dsGV = LayDanhSachGV()
        .Where(gv => gv.ChuyenMon.Contains("Lap trinh", StringComparison.OrdinalIgnoreCase));

    XuatDanhSachGV(dsGV);
}

void SinhVienCNTTDiemCaoNhat()
{
    Console.WriteLine("\n--- SINH VIEN KHOA \"CNTT\" CO DIEM TB CAO NHAT ---");
    var dsCNTT = LayDanhSachSV()
        .Where(sv => sv.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase))
        .ToList();

    if (dsCNTT.Count == 0)
    {
        Console.WriteLine("(Không có sinh viên thuộc khoa \"CNTT\")");
        return;
    }

    double maxDiem = dsCNTT.Max(sv => sv.DiemTB);
    var topSV = dsCNTT.Where(sv => sv.DiemTB == maxDiem);

    foreach (Student sv in topSV)
    {
        Console.WriteLine(sv);
    }
}

void ThongKeXepLoaiHocLuc()
{
    Console.WriteLine("\n--- THONG KE SO LUONG THEO XEP LOAI HOC LUC ---");
    var dsSV = LayDanhSachSV().ToList();

    if (dsSV.Count == 0)
    {
        Console.WriteLine("(Không có dữ liệu sinh viên để thống kê)");
        return;
    }

    string[] thuTuXepLoai = { "Xuất sắc", "Giỏi", "Khá", "Trung bình", "Yếu" };
    var demTheoLoai = dsSV
        .GroupBy(sv => sv.XepLoaiHocLuc())
        .ToDictionary(g => g.Key, g => g.Count());

    foreach (string loai in thuTuXepLoai)
    {
        int soLuong = demTheoLoai.TryGetValue(loai, out int cnt) ? cnt : 0;
        Console.WriteLine($"{loai,-12}: {soLuong} sinh viên");
    }
}