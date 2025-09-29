using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Hospital_Management_System.HR
{
    internal class Employee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string Age { get; set; }
        public string Phone_Number { get; set; }
        public string National_ID { get; set; }
        public string Position { get; set; }
        public string GPA { get; set; }
        public string Years_of_Experience { get; set; }
        public string salary { get; set; }
        public string bonus { get; set; }
        public string deduction { get; set; }

        //List of All employees in the system
        static List<employee> EmployeeList = new List<employee>();
        static string CenterText(string text)
        {
            int padding = (Console.WindowWidth - text.Length) / 2;
            return new string(' ', Math.Max(padding, 0)) + text;
        }
        static void Main(string[] args)
        {







            Console.ReadKey();

            Console.Clear();
            while (true)
            {
                void ShowMenu()
                {

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("                                 ====================================");
                    Console.WriteLine("                                 ║       1. Apply a New Job Form    ║");
                    Console.WriteLine("                                 ║       2. Remove employee         ║");
                    Console.WriteLine("                                 ║       3. Edit employee           ║");
                    Console.WriteLine("                                 ║       4. Show all employees      ║");
                    Console.WriteLine("                                 ║       5. Exit                    ║");
                    Console.WriteLine("                                 ====================================");

                    Console.ResetColor();
                }
                ShowMenu();
                Console.Write("Your choice : ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddEmployee();
                        break;
                    case "2":
                        //RemoveEmployee();
                        break;
                    case "3":
                        Editemployee();
                        break;
                    case "4":
                        ShowEmployees();
                        break;
                    case "5":
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine("Exiting program... BYE");
                        Console.ResetColor();
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice .. Please try again");
                        Console.ResetColor();
                        break;
                }
            }
        }

        static async Task AddEmployee()
        {
            //Object from employee

            List<String> Names = new List<string>();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("   ➤ Full Name: ");
            Console.ResetColor();
            string name = Console.ReadLine();

            // Validate name
            while (true)
            {
                if (name.Length > 7 && name.Contains(" ") && char.IsUpper(name[0]))
                {
                    break; // Exit loop if name is valid
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("❌ Invalid name.");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write("Please enter a valid name (at least 8 characters, contains space, starts with uppercase letter): ");
                    name = Console.ReadLine();
                }
            }

            Console.WriteLine("\n");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("   ➤ Date of Birth (dd/mm/yyyy): ");
            Console.ResetColor();
            string dobInput = Console.ReadLine();
            DateTime dob;
            while (!DateTime.TryParseExact(dobInput, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dob)
                   || dob > DateTime.Now)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(CenterText("❌ Invalid date. You must be at least 18 years old and enter the format dd/mm/yyyy."));
                Console.ResetColor();
                Console.Write(CenterText("➤ Please re-enter your Date of Birth (dd/mm/yyyy): "));

                dobInput = Console.ReadLine();
            }

            int Age = DateTime.Now.Year - dob.Year;
            if (dob > DateTime.Now.AddYears(-Age)) Age--;

            if (Age < 18)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You Must be 18 or Older.");
                Console.ResetColor();
                Console.WriteLine("Thanks ...");
                Console.ReadKey();
                return;
            }
            //-----------------------------------------------------------------

            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("   ➤ Gender (male/female): ");
            Console.ResetColor();
            string gender = Console.ReadLine().ToLower();
            while (gender != "male" && gender != "female")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✖ Invalid gender. Enter 'male' or 'female'.");
                Console.ResetColor();
                Console.Write("Please enter your gender (male/female): ");
                gender = Console.ReadLine().ToLower();
            }
            //-****************************************************-

            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("   ➤ Phone Number: ");
            Console.ResetColor();
            string phone = Console.ReadLine().Trim();
            while (true)
            {
                if ((phone.StartsWith("011") || phone.StartsWith("010") || phone.StartsWith("012") ||
                    phone.StartsWith("015")) && phone.Length == 11 && phone.All(char.IsDigit))
                {
                    // Check if the phone number is valid

                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("❌ Invalid Phone Number.");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write("Please enter a valid Phone Number: ");
                    Console.ForegroundColor = ConsoleColor.White;
                    phone = Console.ReadLine().Trim();
                }
            }
            //Input employee NationalID
            //---------------------------------------------------------------------------------
            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("   ➤ National ID: ");
            Console.ResetColor();
            string id = Console.ReadLine();

            while (id.Length != 14 || !long.TryParse(id, out _))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✖ Invalid National ID. Must be 14 digits.");
                Console.ResetColor();
                Console.Write("Please enter a valid National ID: ");
                id = Console.ReadLine();
            }

            // Matching National ID with entered data
            string year2 = dob.Year.ToString().Substring(2, 2);
            string month2 = dob.Month.ToString("D2");
            string day2 = dob.Day.ToString("D2");

            bool birthMatch =
                id.Substring(1, 2) == year2 &&
                id.Substring(3, 2) == month2 &&
                id.Substring(5, 2) == day2;

            int genderDigit = int.Parse(id[12].ToString());
            bool genderMatch = (gender == "male" && genderDigit % 2 == 1) || (gender == "female" && genderDigit % 2 == 0);

            while (!birthMatch || !genderMatch)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("✖ National ID does NOT match the entered data.");
                Console.Write("Please enter a valid National ID: ");
                id = Console.ReadLine();
                Console.ResetColor();

                // Re-check the new ID
                year2 = dob.Year.ToString().Substring(2, 2);
                month2 = dob.Month.ToString("D2");
                day2 = dob.Day.ToString("D2");

                birthMatch =
                    id.Substring(1, 2) == year2 &&
                    id.Substring(3, 2) == month2 &&
                    id.Substring(5, 2) == day2;

                genderDigit = int.Parse(id[12].ToString());
                genderMatch = (gender == "male" && genderDigit % 2 == 1) || (gender == "female" && genderDigit % 2 == 0);



            }
            //---------------------------------------------------------------------------------------------------------------------------------------------------------------
            string Position;
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("<< 7.Enter your Position: >> ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(" Doctor - Nurse - Administrator - Worker");
                Console.ResetColor();
                Position = Console.ReadLine();
                if (Position.ToLower() == "doctor" || Position.ToLower() == "nurse" || Position.ToLower() == "administrator" || Position.ToLower() == "worker")
                {
                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid Position");
                    Console.ResetColor();
                }
            }
            //Input employee GPA
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("<< 8.Enter your GPA:  >>");
                Console.ResetColor();
                string GPA = Console.ReadLine() ?? "";

                if (double.TryParse(GPA, out double gpa) && gpa > 0 && gpa <= 4)
                {

                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("GPA must be between 0 and 4");
                    Console.ResetColor();
                }
            }
            double Experince = 0;

            //Input Years of Experience
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("<< 9.Enter your Years of Experience: >>");
                Console.ResetColor();
                string Years_of_Experience = Console.ReadLine() ?? "";
                if (Years_of_Experience.All(char.IsDigit) && double.TryParse(Years_of_Experience, out Experince))
                {
                    if ((Age - Experince) > 10)
                    {
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Years of Experience must be greater than your age");
                        Console.ResetColor();
                    }
                }

                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Years of Experience must be digits");
                    Console.ResetColor();
                }
            }
            //------------------------------------------------------------------------------------

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("<< Expected Sallery is : >>");
            string Exsallery = Console.ReadLine();
            Console.ResetColor();
            //---------------------------------------------------------------------------------
            int nursechoice = 0;
            int adminchoice = 0;
            int workerechoice = 0;
            int sallery = 0;
            int Docsallery = 6000;



            if (Position.ToLower().Trim() == "doctor")
            {


                Console.ForegroundColor = ConsoleColor.Yellow;
                await Console.Out.WriteLineAsync("Culculating Your Sallery");
                Thread.Sleep(2000);
                Docsallery += (int)Experince * 1000;
                Console.WriteLine("Your  Sallery is : " + Docsallery);
                Console.ResetColor();
                Console.WriteLine("1 - Accept ||  2 - Refuse ");
                int doctorchoice = int.Parse(Console.ReadLine());
                if (doctorchoice == 1)
                {
                    Console.WriteLine("Wellcome To Our Team.");
                }
                else if (doctorchoice == 2)
                {

                    Console.WriteLine("Thanks You");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice, please enter 1 or 2.");
                    Console.ResetColor();
                }

            }


            else if (Position.ToLower().Trim() == "administrator")
            {
                sallery = 7000;
                Console.WriteLine("Your  Sallery is : " + sallery);
                Console.WriteLine("1 - Accept ||  2 - Refuse ");
                adminchoice = int.Parse(Console.ReadLine());
                if (adminchoice == 1)
                {
                    Console.WriteLine("Wellcome To Our Team.");
                }
                else if (adminchoice == 2)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    sallery += 2000;
                    Console.WriteLine("Your New Offer is : " + sallery);
                    Console.ResetColor();
                    if (sallery > 10000)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Your Sallery is too high, we can't accept it.");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice, please enter 1 or 2.");
                    Console.ResetColor();
                }
            }
            else if (Position.ToLower().Trim() == "nurse")
            {
                sallery = 0;

                while (sallery <= 6000)
                {
                    sallery = 5000;
                    Console.WriteLine("Your  Sallery is : " + sallery);
                    Console.WriteLine("1 - Accept ||  2 - Refuse ");
                    nursechoice = int.Parse(Console.ReadLine());
                    if (nursechoice == 1)
                    {
                        Console.WriteLine("Wellcome To Our Team.");

                        break;

                    }
                    else if (nursechoice == 2)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        sallery += 200;
                        Console.WriteLine("Your New Offer is : " + sallery);
                        Console.ResetColor();
                        if (sallery > 6000)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Your Sallery is too high, we can't accept it.");
                            Console.ResetColor();
                            break;
                        }
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice, please enter 1 or 2.");
                        Console.ResetColor();
                    }
                }
            }


            else if (Position.ToLower().Trim() == "worker")
            {
                sallery = 4000;
                Console.WriteLine("Your  Sallery is : " + sallery);
                Console.WriteLine("1 - Accept ||  2 - Refuse ");
                workerechoice = int.Parse(Console.ReadLine());
                if (workerechoice == 1)
                {
                    Console.WriteLine("Wellcome To Our Team.");


                }
                else if (workerechoice == 2)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Thanks You");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice, please enter 1 or 2.");
                    Console.ResetColor();
                }







                //// Input salary
                //while (true)
                //{
                //    Console.ForegroundColor = ConsoleColor.Yellow;
                //    Console.Write("<< 10.Enter your salary: >> ");
                //    Console.ResetColor();
                //    data.salary = Console.ReadLine() ?? "";
                //    if (data.salary.All(char.IsDigit))
                //    {
                //        salary = decimal.Parse(data.salary);
                //        break;
                //    }
                //    else
                //    {
                //        Console.ForegroundColor = ConsoleColor.Red;
                //        Console.WriteLine("Salary must be digits. Try again.");
                //        Console.ResetColor();
                //    }
                //}

                ////// Input bonus
                ////while (true)
                ////{
                //    Console.ForegroundColor = ConsoleColor.Yellow;
                //    Console.Write("<< 11.Enter the bonus amount: >> ");
                //    Console.ResetColor();
                //    data.bonus = Console.ReadLine() ?? "";
                //    if (data.bonus.All(char.IsDigit))
                //    {
                //        bonus = decimal.Parse(data.bonus);
                //        break;
                //    }
                //    else
                //    {
                //        Console.ForegroundColor = ConsoleColor.Red;
                //        Console.WriteLine("Bonus must be digits. Try again.");
                //        Console.ResetColor();
                //    }
                //}

                //// Input deduction
                //    while (true)
                //    {
                //        Console.ForegroundColor = ConsoleColor.Yellow;
                //        Console.Write("<< 12.Enter the deduction amount:  >> ");
                //        Console.ResetColor();
                //        data.deduction = Console.ReadLine() ?? "";
                //        if (data.deduction.All(char.IsDigit))
                //        {
                //            deduction = decimal.Parse(data.deduction);
                //            break;
                //        }
                //        else
                //        {
                //            Console.ForegroundColor = ConsoleColor.Red;
                //            Console.WriteLine("Deduction must be digits. Try again.");
                //            Console.ResetColor();
                //        }
                //    }
                //    // Total salary
                //    decimal totalSalary = salary + bonus - deduction;
                //    Console.ForegroundColor = ConsoleColor.Magenta;
                //    Console.WriteLine();
                //    Console.WriteLine("<<<<<<<<<<  The total salary is: " + totalSalary + " EGP  >>>>>>>>>>");
                //    Console.WriteLine();
                //    Console.WriteLine();
                //    Console.ResetColor();

                //    // saved data
                //    EmployeeList.Add(data);

                //    Console.ForegroundColor = ConsoleColor.DarkCyan;
                //    Console.WriteLine("                              >>>==============================<<<");
                //    Console.WriteLine($"                              >>> Welcome , {data.FirstName} {data.LastName}          <<<");
                //    Console.WriteLine("                              >>> Your data saved successfully <<<");
                //    Console.WriteLine("                              >>>==============================<<<");
                //    Console.ResetColor();
                //    Console.WriteLine();
                //}
                //static void RemoveEmployee()
                //{
                //    Console.Clear();
                //    Console.ForegroundColor = ConsoleColor.Green;
                //    Console.WriteLine("Enter your phone number: ");
                //    Console.ResetColor();
                //    string phone = Console.ReadLine();
                //    bool Foundemployee = false;

                //    for (int i = 0; i < EmployeeList.Count; i++)
                //    {
                //        if (EmployeeList[i].Phone_Number == phone)
                //        {
                //            EmployeeList.RemoveAt(i);
                //            Foundemployee = true;
                //            Console.ForegroundColor = ConsoleColor.Magenta;
                //            Console.WriteLine("                                *************************************");
                //            Console.WriteLine();
                //            Console.WriteLine("                                    employee deleted successfully");
                //            Console.WriteLine();
                //            Console.WriteLine("                                *************************************");
                //            Console.WriteLine();
                //            Console.ResetColor();
                //            break;
                //        }
                //    }
                //    // check is the employee found?
                //    if (!Foundemployee)
                //    {
                //        Console.ForegroundColor = ConsoleColor.Blue;
                //        Console.WriteLine("                                *************************************");
                //        Console.WriteLine();
                //        Console.WriteLine("                                       The employee not found ");
                //        Console.WriteLine();
                //        Console.WriteLine("                                *************************************");
                //        Console.WriteLine();
                //        Console.ResetColor();
                //    }
                //}

            }
            static void Editemployee()
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Enter your phone number to edit: ");
                Console.ResetColor();
                string Phone = Console.ReadLine();
                employee employeeToEdit = null;

                foreach (employee emp in EmployeeList)
                {
                    if (emp.Phone_Number == Phone)
                    {
                        employeeToEdit = emp;
                        break;
                    }
                }
                if (employeeToEdit != null)
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("Choose what you want to edit: ");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("                                 ====================================");
                    Console.WriteLine("                                 ║          1. FirstName             ║");
                    Console.WriteLine("                                 ║          2. LastName              ║");
                    Console.WriteLine("                                 ║          3. Gender                ║");
                    Console.WriteLine("                                 ║          4. Age                   ║");
                    Console.WriteLine("                                 ║          5. Phone Number          ║");
                    Console.WriteLine("                                 ║          6. National ID           ║");
                    Console.WriteLine("                                 ║          7. Position              ║");
                    Console.WriteLine("                                 ║          8. GPA                   ║");
                    Console.WriteLine("                                 ║          9. Years of Experience   ║");
                    Console.WriteLine("                                 ║          10. salary               ║");
                    Console.WriteLine("                                 ║          11. bonus                ║");
                    Console.WriteLine("                                 ║          12. deduction            ║");
                    Console.WriteLine("                                 ====================================");
                    Console.ResetColor();
                    string choice = Console.ReadLine();

                    decimal salary = 0;
                    decimal bonus = 0;
                    decimal deduction = 0;
                    decimal totalSalary = 0;

                    switch (choice)
                    {
                        case "1":
                            Console.Clear();
                            while (true)
                            {
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine("<< Enter new First Name:  >>");
                                Console.ResetColor();
                                employeeToEdit.FirstName = Console.ReadLine() ?? "";
                                if (employeeToEdit.FirstName.All(char.IsLetter))
                                {
                                    break;
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("First Name must contain letters, Try again.");
                                    Console.ResetColor();
                                }
                            }
                            break;
                        case "2":
                            Console.Clear();
                            while (true)
                            {
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.Write("<< Enter new Last Name:  >>");
                                Console.ResetColor();
                                employeeToEdit.LastName = Console.ReadLine() ?? "";
                                if (employeeToEdit.LastName.All(char.IsLetter))
                                {
                                    break;
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Last name must contain letters, Try again.");
                                    Console.ResetColor();
                                }
                            }
                            break;
                        case "3":
                            Console.Clear();
                            while (true)
                            {
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine("<< Enter new Gender:  >>");
                                Console.ResetColor();
                                employeeToEdit.Gender = Console.ReadLine() ?? "";
                                if (employeeToEdit.Gender.ToLower() == "male" || employeeToEdit.Gender.ToLower() == "female")
                                {
                                    break;
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Gender must be either Male or Female");
                                    Console.ResetColor();
                                }
                            }
                            break;
                        case "4":
                            Console.Clear();
                            while (true)
                            {
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine("<< Enter new Age:  >>");
                                Console.ResetColor();
                                employeeToEdit.Age = Console.ReadLine();
                                if (employeeToEdit.Age.All(char.IsDigit))
                                {
                                    break;
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Age must contain Digits, Try again.");
                                    Console.ResetColor();
                                }
                            }
                            break;
                        case "5":
                            Console.Clear();
                            while (true)
                            {
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine("<< Enter new Phone Number:  >>");
                                Console.ResetColor();
                                employeeToEdit.Phone_Number = Console.ReadLine() ?? "";
                                if (employeeToEdit.Phone_Number.All(char.IsDigit) && employeeToEdit.Phone_Number.Length == 11)
                                {
                                    break;
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Phone Number must contain 11 Digits, Try again.");
                                    Console.ResetColor();
                                }
                            }
                            break;
                        case "6":
                            Console.Clear();
                            while (true)
                            {
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine("<< Enter new National ID:  >>");
                                Console.ResetColor();
                                employeeToEdit.National_ID = Console.ReadLine() ?? "";
                                if (employeeToEdit.National_ID.All(char.IsDigit) && employeeToEdit.National_ID.Length == 14)
                                {
                                    break;
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("National ID must contain 14 Digits, Try again.");
                                    Console.ResetColor();
                                }
                            }
                            break;
                        case "7":
                            Console.Clear();
                            while (true)
                            {
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.Write("<< Enter new Position:  >> ");
                                Console.ResetColor();
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("Doctor - Nurse - Administrator - Worker");
                                Console.ResetColor();
                                employeeToEdit.Position = Console.ReadLine() ?? "";
                                if (employeeToEdit.Position.ToLower() == "doctor" || employeeToEdit.Position.ToLower() == "nurse" || employeeToEdit.Position.ToLower() == "administrator" || employeeToEdit.Position.ToLower() == "worker")
                                {
                                    break;
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Invalid Position");
                                    Console.ResetColor();
                                }
                            }
                            break;
                        case "8":
                            Console.Clear();
                            while (true)
                            {
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine("<< Enter new GPA:  >>");
                                Console.ResetColor();
                                string GPA = Console.ReadLine() ?? "";
                                if (double.TryParse(GPA, out double gpa) && gpa >= 1 && gpa <= 4)
                                {
                                    employeeToEdit.GPA = GPA;
                                    break;
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("GPA must be between 1 and 4");
                                    Console.ResetColor();
                                }
                            }
                            break;
                        case "9":
                            Console.Clear();
                            while (true)
                            {
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine("<< Enter new Years of Experience:  >>");
                                Console.ResetColor();
                                employeeToEdit.Years_of_Experience = Console.ReadLine() ?? "";
                                if (employeeToEdit.Years_of_Experience.All(char.IsDigit))
                                {
                                    break;
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Years of Experience must be digits");
                                    Console.ResetColor();
                                }
                            }
                            break;
                        case "10":
                            Console.Clear();
                            while (true)
                            {
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.Write("<< Enter new salary:  >> ");
                                Console.ResetColor();
                                employeeToEdit.salary = Console.ReadLine() ?? "";
                                if (employeeToEdit.salary.All(char.IsDigit))
                                {
                                    salary = decimal.Parse(employeeToEdit.salary);
                                    break;
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Salary must be digits. Try again.");
                                    Console.ResetColor();
                                }
                            }
                            totalSalary = salary + bonus - deduction;
                            Console.WriteLine("<<<<<<<<<<  The new total salary is: " + totalSalary + " EGP  >>>>>>>>>>");
                            break;
                        case "11":
                            Console.Clear();
                            while (true)
                            {
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.Write("<< Enter new bonus amount:  >> ");
                                Console.ResetColor();
                                employeeToEdit.bonus = Console.ReadLine() ?? "";
                                if (employeeToEdit.bonus.All(char.IsDigit))
                                {
                                    bonus = decimal.Parse(employeeToEdit.bonus);
                                    break;
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Bonus must be digits. Try again.");
                                    Console.ResetColor();
                                }
                            }
                            totalSalary = salary + bonus - deduction;
                            Console.WriteLine("<<<<<<<<<<  The total salary is: " + totalSalary + " EGP  >>>>>>>>>>");
                            break;
                        case "12":
                            Console.Clear();
                            while (true)
                            {
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.Write("<< Enter new deduction amount:  >> ");
                                Console.ResetColor();
                                employeeToEdit.deduction = Console.ReadLine() ?? "";
                                if (employeeToEdit.deduction.All(char.IsDigit))
                                {
                                    deduction = decimal.Parse(employeeToEdit.deduction);
                                    break;
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Deduction must be digits. Try again.");
                                    Console.ResetColor();
                                }
                            }
                            totalSalary = salary + bonus - deduction;
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("<<<<<<<<<<  The total salary is: " + totalSalary + " EGP  >>>>>>>>>>");
                            Console.ResetColor();
                            break;
                        default:
                            Console.WriteLine("Invalid option");
                            break;
                    }
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("                               ╔══════════════════════════════════════╗");
                    Console.WriteLine("                               ║  Employee data updated successfully  ║");
                    Console.WriteLine("                               ╚══════════════════════════════════════╝");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("                                *************************************");
                    Console.WriteLine("                                        employee not found");
                    Console.WriteLine("                                *************************************");
                    Console.ResetColor();
                }
            }

            static void ShowEmployees()
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine();
                Console.WriteLine("                        ********** Employee Details **********");
                Console.WriteLine();
                Console.ResetColor();
                foreach (employee employee in EmployeeList)
                {
                    Console.WriteLine($"" +
                        $"                           FirstName              ->>         {employee.FirstName}\n" +
                        $"                           LastName               ->>         {employee.LastName}\n" +
                        $"                           Gender                 ->>         {employee.Gender}\n" +
                        $"                           Age                    ->>         {employee.Age}\n" +
                        $"                           PhoneNumber            ->>         {employee.Phone_Number}\n" +
                        $"                           National ID            ->>         {employee.National_ID}\n" +
                        $"                           Position               ->>         {employee.Position}\n" +
                        $"                           GPA                    ->>         {employee.GPA}\n" +
                        $"                           Years of Experience    ->>         {employee.Years_of_Experience}\n" +
                        $"                           salary                 ->>         {employee.salary}\n" +
                        $"                           bonus                  ->>         {employee.bonus}\n" +
                        $"                           deduction              ->>         {employee.deduction}");
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("====================================================================");
                    Console.ResetColor();
                }
            }
            static void printlogo()
            {


                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.SetWindowSize(120, 40);
                string[] logo = new string[]
                {
"██╗░░██╗██╗░░░██╗███╗░░░███╗░█████╗░███╗░░██╗",
"██║░░██║██║░░░██║████╗░████║██╔══██╗████╗░██║",
"███████║██║░░░██║██╔████╔██║███████║██╔██╗██║",
"██╔══██║██║░░░██║██║╚██╔╝██║██╔══██║██║╚████║",
"██║░░██║╚██████╔╝██║░╚═╝░██║██║░░██║██║░╚███║",
"╚═╝░░╚═╝░╚═════╝░╚═╝░░░░░╚═╝╚═╝░░╚═╝╚═╝░░╚══╝",

"██████╗░███████╗░██████╗░█████╗░██╗░░░██╗██████╗░░█████╗░███████╗░██████╗",
"██╔══██╗██╔════╝██╔════╝██╔══██╗██║░░░██║██╔══██╗██╔══██╗██╔════╝██╔════╝",
"██████╔╝█████╗░░╚█████╗░██║░░██║██║░░░██║██████╔╝██║░░╚═╝█████╗░░╚█████╗░",
"██╔══██╗██╔══╝░░░╚═══██╗██║░░██║██║░░░██║██╔══██╗██║░░██╗██╔══╝░░░╚═══██╗",
"██║░░██║███████╗██████╔╝╚█████╔╝╚██████╔╝██║░░██║╚█████╔╝███████╗██████╔╝",
"╚═╝░░╚═╝╚══════╝╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚═╝░╚════╝░╚══════╝╚═════╝░",
                };
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n\n");
                foreach (string line in logo)
                {

                    Console.WriteLine(CenterText(line));
                    Thread.Sleep(100);
                }
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\n\n\n\n\tPress any key ...");
                Console.ResetColor();
            }

        }
    }
}
