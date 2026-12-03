
using System;

class Program
{
    static void Main(string[] args)
    {
        // Khai bao 3 bien so nguyen

        int a, b, c;

        // Nhap va kiem tra gia tri a so nguyen

        Console.Write("Nhap so nguyen a: ");
        while (!int.TryParse(Console.ReadLine(), out a))
        {
            Console.Write("Gia tri phai la so nguyen. Nhap lai a: ");
        }

        // Nhap va kiem tra gia tri b SN

        Console.Write("Nhap so nguyen b: ");
        while (!int.TryParse(Console.ReadLine(), out b))
        {
            Console.Write("Gia tri phai la so nguyen. Nhap lai b: ");
        }

        // Nhap va kiem tra gia tri c SN

        Console.Write("Nhap so nguyen c: ");
        while (!int.TryParse(Console.ReadLine(), out c))
        {
            Console.Write("Gia tri phai la so nguyen. Nhap lai c: ");
        }

        // Tong 3 so
        int tong = a + b + c;

        // Trung binh cong 3 so
        double trungBinh = tong / 3.0;

        // Tim gia tri lon nhat
        int max = a;

        if (b > max)
        {
            max = b;
        }

        if (c > max)
        {
            max = c;
        }

        // Tim gia tri nho nhat
        int min = a;

        if (b < min)
        {
            min = b;
        }

        if (c < min)
        {
            min = c;
        }

        // Xuat 
        Console.WriteLine("Tong 3 so la: " + tong);
        Console.WriteLine("Trung binh cong 3 so la: " + trungBinh);
        Console.WriteLine("Gia tri lon nhat la: " + max);
        Console.WriteLine("Gia tri nho nhat la: " + min);

       
        Console.ReadKey();
    }
}
