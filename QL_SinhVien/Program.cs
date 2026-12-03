
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;

namespace Bai02_QLSinhVien
{
    internal class Program
    {
        static List<Student> danhSach = new List<Student>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            bool tiepTuc = true;

            while (tiepTuc)
            {
                Console.WriteLine("\n===== QUAN LY SINH VIEN =====");
                Console.WriteLine("1. Them sinh vien");
                Console.WriteLine("2. Xuat danh sach sinh vien");
                Console.WriteLine("3. Tim kiem theo ho ten (gan dung)");
                Console.WriteLine("4. Loc theo khoa");
                Console.WriteLine("5. Sap xep theo diem trung binh (giam dan)");
                Console.WriteLine("6. Thong ke theo khoa");
                Console.WriteLine("0. Thoat");

                Console.Write("Chon chuc nang: ");
                string? luaChon = Console.ReadLine();

                switch (luaChon)
                {
                    case "1": ThemSinhVien(); break;
                    case "2": XuatDanhSach(danhSach); break;
                    case "3": TimKiemTheoHoTen(); break;
                    case "4": LocTheoKhoa(); break;
                    case "5": SapXepTheoDiemTB(); break;
                    case "6": ThongKeTheoKhoa(); break;
                    case "0": tiepTuc = false; break;
                    default: Console.WriteLine("Lua chon khong hop le!"); break;
                }

                if (tiepTuc)
                {
                    Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
                    Console.ReadKey();
                }
            }
        }

        static void ThemSinhVien()
        {
            Console.WriteLine("\n--- THEM SINH VIEN ---");

            Console.Write("Ma so: ");
            string maSo = Console.ReadLine() ?? "";

            Console.Write("Ho ten: ");
            string hoTen = Console.ReadLine() ?? "";

            Console.Write("Khoa: ");
            string khoa = Console.ReadLine() ?? "";

            double diemTB = NhapSoThuc("Diem trung binh (0-10): ", 0, 10);

            Console.Write("So dien thoai (co the bo trong): ");
            string? sdt = Console.ReadLine();

            string? soDienThoai = string.IsNullOrWhiteSpace(sdt) ? null : sdt;

            danhSach.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));

            Console.WriteLine("=> Them thanh cong!");
        }

        static void XuatDanhSach(IEnumerable<Student> ds)
        {
            Console.WriteLine("\n--- DANH SACH SINH VIEN ---");

            if (!ds.Any())
            {
                Console.WriteLine("(Khong co du lieu)");
                return;
            }

            foreach (var sv in ds)
            {
                Console.WriteLine(sv);
            }
        }

        static void TimKiemTheoHoTen()
        {
            Console.Write("\nNhap ho ten can tim: ");
            string tuKhoa = Console.ReadLine() ?? "";

            var ketQua = danhSach.Where(x =>
                x.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase));

            XuatDanhSach(ketQua);
        }

        static void LocTheoKhoa()
        {
            Console.Write("\nNhap khoa can loc: ");
            string tuKhoa = Console.ReadLine() ?? "";

            var ketQua = danhSach.Where(x =>
                x.Khoa.Equals(tuKhoa, StringComparison.OrdinalIgnoreCase));

            XuatDanhSach(ketQua);
        }

        static void SapXepTheoDiemTB()
        {
            Console.WriteLine("\n--- SAP XEP DIEM TRUNG BINH GIAM DAN ---");

            var ketQua = danhSach.OrderByDescending(x => x.DiemTB);

            XuatDanhSach(ketQua);
        }

        static void ThongKeTheoKhoa()
        {
            Console.WriteLine("\n--- THONG KE THEO KHOA ---");

            if (!danhSach.Any())
            {
                Console.WriteLine("(Khong co du lieu)");
                return;
            }

            var thongKe = danhSach
                .GroupBy(x => x.Khoa)
                .Select(g => new
                {
                    Khoa = g.Key,
                    SoLuong = g.Count(),
                    DiemTrungBinh = g.Average(x => x.DiemTB)
                })
                .OrderByDescending(x => x.SoLuong);

            foreach (var nhom in thongKe)
            {
                Console.WriteLine(
                    $"Khoa: {nhom.Khoa,-15} | So luong: {nhom.SoLuong,3} | Diem TB: {nhom.DiemTrungBinh:0.00}");
            }
        }

        static double NhapSoThuc(string thongBao, double min, double max)
        {
            double giaTri;

            while (true)
            {
                Console.Write(thongBao);

                string input = (Console.ReadLine() ?? "").Replace(',', '.');

                if (double.TryParse(input, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out giaTri)
                    && giaTri >= min && giaTri <= max)
                {
                    return giaTri;
                }

                Console.WriteLine("=> Gia tri khong hop le, nhap lai!");
            }
        }
    }
}
