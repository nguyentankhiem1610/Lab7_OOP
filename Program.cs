/*  Trong một danh bạ điện thoại, có lưu trữ các thông tin: Tên danh bạ, số điện thoại,
 *  địa chỉ email, notes.
 *  1. Hãy xây dựng lớp Contact với mô tả trên
 *  Để quản lý danh bạ, ngta sử dụng một cấu trúc LinkedList để lưu trữ. 
 *  2. Hãy xây dựng lớp PhoneList với dữ liệu danh sách trên
 *  3. Hãy xây dựng các phương thức cần thiết cho Contact và PhoneList.
 *  4. Bổ dung phương thức Find theo tên danh bạ cho PhoneList.
 *  5.Bổ sung phương thức CheckDuplicate để loại bỏ danh bạ có thông tin trùng lặp (theo số điện thoại)
 *  Để lưu trữ ra file, ngta sử dụng kĩ thuật binarySerializer với DataContact. 
 *  Hãy triển khai quá trình serializer/ deserializer dữ liệu ra file và sau đó, đọc ngược lại 
 *  và tiếp tục bổ sung thêm Contact mới và tiếp tục cập nhật ra file.
*/

using System;
using System.Text;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

namespace OOP7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            
            string filePath = "contacts.txt"; 
            
            PhoneList phoneList = new PhoneList();

            

            if (File.Exists(filePath))
            {   
                phoneList.LoadFromFile(filePath);
                Console.WriteLine("Danh bạ đã được tải từ file:");
                phoneList.DisplayAll();
            }
            else
            {
                Console.WriteLine("Danh bạ trống, bắt đầu thêm mới.");

                phoneList.AddContact(new Contact("Sky", "0123456789", "sky@gmail.com", "Bạn thân"));
                phoneList.AddContact(new Contact("Khiêm", "0987654321", "khiem@gmail.com", "Đồng nghiệp"));
                phoneList.AddContact(new Contact("Sky2", "0123456789", "dup@gmail.com", "Trùng số"));
                phoneList.DisplayAll();
            }
            

            phoneList.CheckDuplicate();

            Console.WriteLine("Danh bạ hiện tại:");
            phoneList.DisplayAll();

            Contact found = phoneList.Find("Khiêm");
            if (found != null)
                Console.WriteLine("\nTìm thấy: " + found);
            else
                Console.WriteLine("Không tìm thấy");


            phoneList.SaveToFile(filePath);
            Console.WriteLine("\nĐã lưu danh bạ ra file.");

            Console.ReadKey();
        }
    }
}