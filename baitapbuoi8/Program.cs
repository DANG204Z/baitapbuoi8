//Bài 1: Do-while in số
//Viết chương trình sử dụng do-while để in ra các số từ 1 đến 10

using System;

class Program
{
    static void Main()
    {
        int i = 1;
        do
        {
            Console.WriteLine(i);
            i++;
        } while (i <= 10);
    }
}
//Bài 2: Do-while nhập số dương
//Viết chương trình yêu cầu người dùng nhập vào một số nguyên. Nếu số nhập vào ≤ 0 thì yêu cầu nhập lại. Sử dụng do-while.
using System;

class Program
{
    static void Main()
    {
        int number;
        do
        {
            Console.Write("Nhập vào một số nguyên lớn hơn 0: ");
            number = int.Parse(Console.ReadLine());
            
            if (number <= 0)
            {
                Console.WriteLine("Số không hợp lệ. Vui lòng nhập lại!");
            }
        } while (number <= 0);

        Console.WriteLine($"Bạn đã nhập số dương thành công: {number}");
    }
}
//Bài 3: Foreach mảng
//Khai báo một mảng int[] numbers = { 5, 12, 8, 3, 19 };
//Sử dụng foreach để in ra tất cả các phần tử của mảng.
using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 5, 12, 8, 3, 19 };
        
        Console.WriteLine("Các phần tử trong mảng là:");
        foreach (int num in numbers)
        {
            Console.WriteLine(num);
        }
    }
}
//Bài 4: Do-while + break
//Viết chương trình in ra các số từ 1 đến 100. Khi gặp số chia hết cho 7 thì dùng break để dừng lại.
using System;

class Program
{
    static void Main()
    {
        int i = 1;
        do
        {
            // Nếu gặp số chia hết cho 7 thì dừng lại
            if (i % 7 == 0)
            {
                Console.WriteLine($"Gặp số {i} chia hết cho 7. Dừng vòng lặp!");
                break;
            }
            
            Console.WriteLine(i);
            i++;
        } while (i <= 100);
    }
}
//Bài 5: Foreach + continue
//Có mảng: int[] arr = { 2, 5, 8, 11, 14, 17, 20 };
//Sử dụng foreach để in ra chỉ các số chẵn. Dùng continue để bỏ qua số lẻ.
using System;

class Program
{
    static void Main()
    {
        int[] arr = { 2, 5, 8, 11, 14, 17, 20 };

        Console.WriteLine("Các số chẵn trong mảng là:");
        foreach (int num in arr)
        {
            // Nếu là số lẻ thì bỏ qua, đi tiếp tới phần tử sau
            if (num % 2 != 0)
            {
                continue;
            }
            Console.WriteLine(num);
        }
    }
}
//Bài 6: Tính tổng với continue
using System;

class Program
{
    static void Main()
    {
        Console.Write("Nhập một chuỗi các số nguyên (cách nhau bởi dấu cách): ");
        string input = Console.ReadLine();
        
        // Cắt chuỗi thành mảng các chuỗi con dựa vào khoảng trắng
        string[] elements = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int sum = 0;

        foreach (string item in elements)
        {
            int num = int.Parse(item);
            
            // Nếu là số âm thì bỏ qua
            if (num < 0)
            {
                continue;
            }
            
            sum += num;
        }

        Console.WriteLine($"Tổng các số dương là: {sum}");
    }
}
//Bài 7: Menu lặp lại với do-while
using System;

class Program
{
    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. In bảng cửu chương");
            Console.WriteLine("2. Tính tổng từ 1 đến n");
            Console.WriteLine("3. Thoát");
            Console.Write("Lựa chọn của bạn (1-3): ");
            
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Nhập bảng cửu chương muốn in (ví dụ: 2): ");
                    int n = int.Parse(Console.ReadLine());
                    for (int i = 1; i <= 10; i++)
                    {
                        Console.WriteLine($"{n} x {i} = {n * i}");
                    }
                    break;

                case 2:
                    Console.Write("Nhập số n: ");
                    int limit = int.Parse(Console.ReadLine());
                    int sum = 0;
                    for (int i = 1; i <= limit; i++)
                    {
                        sum += i;
                    }
                    Console.WriteLine($"Tổng từ 1 đến {limit} là: {sum}");
                    break;

                case 3:
                    Console.WriteLine("Đang thoát chương trình...");
                    // Dùng goto để nhảy thẳng ra ngoài nhãn MenuExit
                    goto MenuExit; 

                default:
                    Console.WriteLine("Lựa chọn không hợp lệ, vui lòng nhập lại.");
                    break;
            }

        } while (choice != 3);

        MenuExit:
        Console.WriteLine("Cảm ơn bạn đã sử dụng chương trình!");
    }
}
//Bài 9: Tìm số nguyên tố (kết hợp do-while & break
using System;

class Program
{
    static void Main()
    {
        int count = 0; // Đếm số lượng số nguyên tố tìm thấy
        int number = 2; // Số bắt đầu kiểm tra

        Console.WriteLine("10 số nguyên tố đầu tiên là:");

        do
        {
            bool isPrime = true;
            
            // Kiểm tra xem 'number' có phải là số nguyên tố không
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0)
                {
                    isPrime = false;
                    break; // Không phải số nguyên tố, thoát vòng lặp for
                }
            }

            if (isPrime)
            {
                Console.Write(number + " ");
                count++;
            }

            // Nếu đã tìm đủ 10 số thì dùng break để thoát do-while
            if (count == 10)
            {
                break;
            }

            number++;
        } while (true); // Vòng lặp vô hạn, kiểm soát bằng break ở trên
        
        Console.WriteLine(); 
    }
}
//Bài 10: Foreach tìm và thoát
using System;

class Program
{
    static void Main()
    {
        string[] students = { "An", "Bình", "Cường", "Dương", "Em", "Phương", "Giang" };

        Console.Write("Nhập tên sinh viên cần tìm: ");
        string searchName = Console.ReadLine();

        bool found = false;
        int index = 0;

        foreach (string student in students)
        {
            // So sánh không phân biệt chữ hoa chữ thường
            if (student.Equals(searchName, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Tìm thấy tại vị trí (index): {index}");
                found = true;
                break; // Tìm thấy rồi thì thoát vòng lặp ngay lập tức
            }
            index++;
        }

        if (!found)
        {
            Console.WriteLine("Không tìm thấy sinh viên này.");
        }
    }
}