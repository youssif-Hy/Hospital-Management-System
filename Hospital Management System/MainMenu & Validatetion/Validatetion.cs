using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Management_System.UI___Validatetion
{
    internal class Validatetion
    {
        // دالة للتحقق من صحة وقت بدء العمل للأطباء
        static string ValiDateWorkStartTimeForDoctors(string workStartTime, int xaxis, int yaxis, int xaxis1, int yaxis1)
        {
            string title = "Invalid work start time, Please enter a valid work start time (e.g., 08:00), try again. ";
            while (true)
            {
                // التحقق من صحة وقت بدء العمل
                if (DateTime.TryParse(workStartTime, out DateTime startTime))
                {
                    spas(title, xaxis1, yaxis1);
                    return startTime.ToString("hh:mm");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.SetCursorPosition(xaxis1, yaxis1);
                    Console.Write(title);
                    spas(workStartTime, xaxis, yaxis);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.SetCursorPosition(xaxis, yaxis);
                    workStartTime = Console.ReadLine();
                }
            }
        }
        // دالة للتحقق من صحة وقت انتهاء العمل للأطباء
        static string ValiDateWorkEndTimeForDoctors(string workEndTime, int xaxis, int yaxis, int xaxis1, int yaxis1)
        {
            string title = "Invalid work end time, Please enter a valid work end time (e.g., 05:00 ), try again. ";
            while (true)
            {
                // التحقق من صحة وقت انتهاء العمل
                if (DateTime.TryParse(workEndTime, out DateTime endTime))
                {
                    spas(title, xaxis1, yaxis1);
                    return endTime.ToString("hh:mm");
                }
                // إذا كان الإدخال غير صالح، اطلب من المستخدم إدخال وقت انتهاء العمل مرة أخرى
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.SetCursorPosition(xaxis1, yaxis1);
                    Console.Write(title);
                    spas(workEndTime, xaxis, yaxis);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.SetCursorPosition(xaxis, yaxis);
                    workEndTime = Console.ReadLine();
                }
            }
        }
        // التحقق من صحة الاسم للأطباء
        static string ValiDateNameForDoctors(string name, int xaxis, int yaxis, int xaxis1, int yaxis1)
        {
            string title = "invalid name, Please enter a valid name (at least 8 characters,first and last name must be more than 3 characters) ,try again. ";
            while (true)
            {
                if (name.Length > 7 && name.Contains(' '))
                {
                    string[] nameParts = name.Split(' ');
                    if (nameParts[0].Length > 3 && nameParts[0].All(char.IsLetter) && nameParts[1].Length > 3 && nameParts[1].All(char.IsLetter))
                    {
                        spas(title, xaxis1, yaxis1);
                        return name;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.SetCursorPosition(xaxis1, yaxis1);
                        Console.Write(title);
                        spas(name, xaxis, yaxis);
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.SetCursorPosition(xaxis, yaxis);
                        name = Console.ReadLine();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.SetCursorPosition(xaxis1, yaxis1);
                    Console.Write(title);
                    spas(name, xaxis, yaxis);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.SetCursorPosition(xaxis, yaxis);
                    name = Console.ReadLine();
                }
            }
        }
        // التحقق من صحة البريد الإلكتروني للأطباء
        static string ValidateEmailForDoctors(string email, int xaxis, int yaxis, int xaxis1, int yaxis1)
        {
            string title = "Invalid email, Please enter a valid email (must contain '@' and a valid domain), try again. ";
            bool isValid = false;
            while (!isValid)
            {
                if (email.Contains("@gmail.com") || email.Contains("@outlook.com") || email.Contains("@hotmial.com") || email.Contains("@gmail.com") || email.Contains("@live.com") || email.Contains("@yahoo.com") || email.Contains("@icloud.com"))
                {
                    spas(title, xaxis1, yaxis1);
                    isValid = true;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.SetCursorPosition(xaxis1, yaxis1);
                    Console.Write(title);
                    spas(email, xaxis, yaxis);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.SetCursorPosition(xaxis, yaxis);
                    email = Console.ReadLine();
                }
            }
            return email;
        }
        // التحقق من صحة رقم الهاتف للأطباء
        static string ValiDatephoneNumberForDoctors(string phoneNumber, int xaxis, int yaxis, int xaxis1, int yaxis1)
        {
            string title = "Invalid phone number, Please enter a valid phone number (11 digits, starts with 010, 011, 012, or 015), try again. ";
            while (true)
            {
                if (phoneNumber.Length == 11 && phoneNumber.All(char.IsDigit) && (phoneNumber.StartsWith("010") || phoneNumber.StartsWith("011") || phoneNumber.StartsWith("012") || phoneNumber.StartsWith("015")))
                {
                    spas(title, xaxis1, yaxis1);
                    return phoneNumber;
                }
                else
                {
                    spas(title, xaxis1, yaxis1);
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    writeSlow(title, 20, xaxis1, yaxis1);
                    spas(phoneNumber, xaxis, yaxis);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.SetCursorPosition(xaxis, yaxis);
                    phoneNumber = Console.ReadLine();
                }
            }
        }
        // التحقق من صحة مستوى المهنة للأطباء
        static string ValiDateCareerLevelForDoctors(string careerLevel, int xaxis, int yaxis, int xaxis1, int yaxis1)
        {
            string title = "Invalid career level, Please enter a valid career level (Intern Doctor, Resident Doctor, Specialist-in-Training, Registrar, Specialist, Consultant, Head of Department, Hospital Director), try again. ";
            while (true)
            {
                if (careerLevel == "Intern Doctor" || careerLevel == "Resident Doctor" || careerLevel == "Specialist-in-Training" || careerLevel == "Registrar" || careerLevel == "Specialist" || careerLevel == "Consultant" || careerLevel == "Head of Department" || careerLevel == "Hospital Director")
                {
                    spas(title, xaxis1, yaxis1);
                    return careerLevel;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    writeSlow(title, 20, xaxis1, yaxis1);
                    Console.ForegroundColor = ConsoleColor.White;
                    spas(careerLevel, xaxis, yaxis);
                    Console.SetCursorPosition(xaxis, yaxis);
                    careerLevel = Console.ReadLine();
                }
            }
        }
        // التحقق من صحة سنة التخرج للأطباء
        static int ValiDateGraduationYearForDoctors(string graduationYear, int xaxis, int yaxis, int xaxis1, int yaxis1)
        {
            string title = "Invalid graduation year, Please enter a valid graduation year (between 1950 and current year), try again. ";
            int year;
            while (true)
            {
                if (int.TryParse(graduationYear, out year) && year >= 1950 && year <= DateTime.Now.Year)
                {
                    spas(title, xaxis1, yaxis1);
                    return year;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    writeSlow(title, 20, xaxis1, yaxis1);
                    spas(graduationYear, xaxis, yaxis);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.SetCursorPosition(xaxis, yaxis);
                    graduationYear = Console.ReadLine();
                }
            }
        }
        // دالة للتحقق من صحة الإدخال
        static int ValidateInput(string input, int xaxis, int yaxis, int xaxis1, int yaxis1)
        {
            int value;
            string title = "Invalid input ,try again plese enter valid input";
            while (true)
            {
                if (!int.TryParse(input, out value))
                {
                    spas(title, xaxis1, yaxis1);
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    writeSlow(title, 20, xaxis1, yaxis1);
                    spas(input, xaxis, yaxis);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.SetCursorPosition(xaxis, yaxis);
                    input = Console.ReadLine();
                }
                else
                {
                    spas(title, xaxis1, yaxis1);
                    return value;
                }

            }
        }
    }
}
