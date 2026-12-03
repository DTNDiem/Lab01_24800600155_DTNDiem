using System;
using System.Collections.Generic;
using System.Text;

namespace Bai03
{
    internal class Teacher : Person
    {
        public string ChuyenMon { get; set; }

        public Teacher(string maSo, string hoTen, string khoa, string chuyenMon)
            : base(maSo, hoTen, khoa)
        {
            ChuyenMon = chuyenMon;
        }

        public override string ToString()
        {
            return $"{MaSo} - {HoTen} - {Khoa} - {ChuyenMon}";
        }
    }
}