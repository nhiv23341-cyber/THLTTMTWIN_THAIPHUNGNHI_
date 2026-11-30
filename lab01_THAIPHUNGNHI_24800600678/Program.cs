
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Chương trình nhập 03 số nguyên");

// Khai báo biến
int a = 0, b = 0, c = 0;


Console.Write("Nhập số a: ");
a = int.Parse(Console.ReadLine());


Console.Write("Nhập số b: ");
b = int.Parse(Console.ReadLine());


Console.Write("Nhập số c: ");
c = int.Parse(Console.ReadLine());

// Tính tổng
int tong = a + b + c;

// Tính trung bình cộng
double tbc = tong / 3.0;

// Tìm số lớn nhất
int max = a;

if (b > max)
{
    max = b;
}

if (c > max)
{
    max = c;
}

Console.WriteLine("Tổng 03 số là: " + tong);
Console.WriteLine("Trung bình cộng 03 số là: " + tbc);
Console.WriteLine("Số lớn nhất là: " + max);

Console.ReadLine();
