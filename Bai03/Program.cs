
using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

namespace Bai03
{
    internal class Program
    {
        static List<Person> danhSach = new List<Person>();

        static void Main(string[] args)
        {
            bool tiepTuc = true;

            while (tiepTuc)
            {
                Console.WriteLine("===== QUAN LY SINH VIEN VA GIANG VIEN =====");
                Console.WriteLine("1. Them sinh vien");
                Console.WriteLine("2. Them giao vien");
                Console.WriteLine("3. Xuat danh sach sinh vien");
                Console.WriteLine("4. Xuat danh sach giao vien");
                Console.WriteLine("5. So luong tung danh sach");
                Console.WriteLine("6. Xuat sinh vien thuoc khoa CNTT");
                Console.WriteLine("7. Xuat giao vien co chuyen mon Lap trinh");
                Console.WriteLine("8. Sinh vien diem cao nhat khoa CNTT");
                Console.WriteLine("9. Thong ke theo xep loai hoc luc");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon chuc nang: ");

                string? luaChon = Console.ReadLine();

                switch (luaChon)
                {
                    case "1": ThemSinhVien(); break;
                    case "2": ThemGiaoVien(); break;
                    case "3": XuatDanhSachSV(); break;
                    case "4": XuatDanhSachGV(); break;
                    case "5": SoLuongDanhSach(); break;
                    case "6": XuatSVTheoKhoa(); break;
                    case "7": XuatGVTheoChuyenMon(); break;
                    case "8": XuatSVDiemCaoNhat(); break;
                    case "9": ThongKeXepLoai(); break;
                    case "0": tiepTuc = false; break;
                    default: Console.WriteLine("Lua chon khong hop le!"); break;
                }

                if (tiepTuc)
                {
                    Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static string NhapChuoi(string thongBao)
        {
            string? giaTri;
            do
            {
                Console.Write(thongBao);
                giaTri = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(giaTri));

            return giaTri.Trim();
        }

        static void ThemSinhVien()
        {
            Console.WriteLine("\n--- THEM SINH VIEN ---");

            string maSo = NhapChuoi("Ma so: ");

            if (danhSach.Any(x => x.MaSo == maSo))
            {
                Console.WriteLine("Ma so da ton tai!");
                return;
            }

            string hoTen = NhapChuoi("Ho ten: ");
            string khoa = NhapChuoi("Khoa: ");

            double diemTB;

            while (true)
            {
                Console.Write("Diem trung binh: ");
                string? input = Console.ReadLine();

                if (double.TryParse(input?.Replace(',', '.'),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture, out diemTB)
                    && diemTB >= 0 && diemTB <= 10)
                    break;

                Console.WriteLine("Diem phai tu 0 den 10. Nhap lai!");
            }

            Console.Write("So dien thoai: ");
            string? soDienThoai = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(soDienThoai))
                soDienThoai = null;

            danhSach.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));

            Console.WriteLine("Them sinh vien thanh cong!");
        }

        static void ThemGiaoVien()
        {
            Console.WriteLine("\n--- THEM GIAO VIEN ---");

            string maSo = NhapChuoi("Ma so: ");

            if (danhSach.Any(x => x.MaSo == maSo))
            {
                Console.WriteLine("Ma so da ton tai!");
                return;
            }

            string hoTen = NhapChuoi("Ho ten: ");
            string khoa = NhapChuoi("Khoa: ");
            string chuyenMon = NhapChuoi("Chuyen mon: ");

            danhSach.Add(new Teacher(maSo, hoTen, khoa, chuyenMon));

            Console.WriteLine("Them giao vien thanh cong!");
        }

        static void XuatDanhSachSV()
        {
            Console.WriteLine("\n--- DANH SACH SINH VIEN ---");

            var ds = danhSach.OfType<Student>();

            foreach (var sv in ds)
                Console.WriteLine(sv);

            if (!ds.Any())
                Console.WriteLine("Danh sach rong!");
        }

        static void XuatDanhSachGV()
        {
            Console.WriteLine("\n--- DANH SACH GIAO VIEN ---");

            var ds = danhSach.OfType<Teacher>();

            foreach (var gv in ds)
                Console.WriteLine(gv);

            if (!ds.Any())
                Console.WriteLine("Danh sach rong!");
        }

        static void SoLuongDanhSach()
        {
            Console.WriteLine("\n--- SO LUONG DANH SACH ---");
            Console.WriteLine("Tong so sinh vien: " + danhSach.OfType<Student>().Count());
            Console.WriteLine("Tong so giao vien: " + danhSach.OfType<Teacher>().Count());
        }

        static void XuatSVTheoKhoa()
        {
            Console.WriteLine("\n--- SINH VIEN KHOA CNTT ---");

            var ds = danhSach.OfType<Student>()
                .Where(x => x.Khoa == "CNTT");

            foreach (var sv in ds)
                Console.WriteLine(sv);

            if (!ds.Any())
                Console.WriteLine("Khong co sinh vien!");
        }

        static void XuatGVTheoChuyenMon()
        {
            Console.WriteLine("\n--- GIAO VIEN CHUYEN MON LAP TRINH ---");

            var ds = danhSach.OfType<Teacher>()
                .Where(x => x.ChuyenMon.Contains("Lap trinh",
                    StringComparison.OrdinalIgnoreCase));

            foreach (var gv in ds)
                Console.WriteLine(gv);

            if (!ds.Any())
                Console.WriteLine("Khong co giao vien!");
        }

        static void XuatSVDiemCaoNhat()
        {
            Console.WriteLine("\n--- SINH VIEN DIEM CAO NHAT KHOA CNTT ---");

            var ds = danhSach.OfType<Student>()
                .Where(x => x.Khoa == "CNTT");

            var sv = ds.OrderByDescending(x => x.DiemTB).FirstOrDefault();

            if (sv != null)
                Console.WriteLine(sv);
            else
                Console.WriteLine("Khong co sinh vien khoa CNTT!");
        }

        static string XepLoai(double diemTB)
        {
            if (diemTB >= 9) return "Xuat sac";
            if (diemTB >= 8) return "Gioi";
            if (diemTB >= 6.5) return "Kha";
            if (diemTB >= 5) return "Trung binh";
            return "Yeu";
        }

        static void ThongKeXepLoai()
        {
            Console.WriteLine("\n--- THONG KE XEP LOAI HOC LUC ---");

            var ds = danhSach.OfType<Student>()
                .GroupBy(x => XepLoai(x.DiemTB));

            foreach (var nhom in ds)
                Console.WriteLine(nhom.Key + ": " + nhom.Count());
        }
    }
}
