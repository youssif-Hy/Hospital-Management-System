using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Hospital_Management_System.Patients
{
    internal class Patient_Info
    {

        // Static list to store all patients
        public static List<Patient_Info> patientsList = new List<Patient_Info>();

        //------------------------------------------------------------------------------------------
        // Patient attributes
        public string name;
        public string id;
        public string age;
        public string gender;
        public string maritalStatus;
        public string phone;
        public string email;
        public string bloodType;
        public string chronicDiseases;
        public string smoking;
        public string admissionDate = "None";
        public string department = "None";
        public string room = "None";
        public string emergencyName;
        public string emergencyRelation;
        public string emergencyPhone;

        // Constructor
        public Patient_Info(string Patient_Name, string National_ID, string Patient_Age, string Gender, string Marital_Status,
            string Patient_PhoneNumber, string Patient_Email, string BloodType, string ChronicDiseases, string Patient_Smoking,
            string Admission_Date, string Department_Name, string room_number,
            string Emergency_Contact_Name, string Emergency_Relationship, string Emergency_Contact_Phone)
        {
            name = Patient_Name;
            id = National_ID;
            age = Patient_Age;
            gender = Gender;
            maritalStatus = Marital_Status;
            phone = Patient_PhoneNumber;
            email = Patient_Email;
            bloodType = BloodType;
            chronicDiseases = ChronicDiseases;
            smoking = Patient_Smoking;
            admissionDate = Admission_Date;
            department = Department_Name;
            room = room_number;
            emergencyName = Emergency_Contact_Name;
            emergencyRelation = Emergency_Relationship;
            emergencyPhone = Emergency_Contact_Phone;
        }

        // Method to print patient info
        public void PrintInfo()
        {
            Console.WriteLine("=================================");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"ID: {id}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Gender: {gender}");
            Console.WriteLine($"Marital Status: {maritalStatus}");
            Console.WriteLine($"Phone: {phone}");
            Console.WriteLine($"Email: {email}");
            Console.WriteLine($"Blood Type: {bloodType}");
            Console.WriteLine($"Chronic Diseases: {chronicDiseases}");
            Console.WriteLine($"Smoking: {smoking}");
            Console.WriteLine($"Admission Date: {admissionDate}");
            Console.WriteLine($"Department: {department}");
            Console.WriteLine($"Room Number: {room}");
            Console.WriteLine($"Emergency Contact Name: {emergencyName}");
            Console.WriteLine($"Emergency Relationship: {emergencyRelation}");
            Console.WriteLine($"Emergency Phone: {emergencyPhone}");
            Console.WriteLine("=================================\n");
        }
        // Method for handling the main menu
        static void ChooseOrderForThePatient()
        {
            bool b = false;
            do
            {
                Console.WriteLine("Please select the department you want : ");
                Console.Write("1. Patient Registration");
                Console.Write("2. Patient View and edit patient data");
                int selection = int.Parse(Console.ReadLine());
                if (selection == 1)
                {
                    omar();
                }
                else if (selection == 2)
                {
                    okasha();
                }
                else
                {
                    b = true;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice, please try again...");
                    Console.WriteLine("Press Enter Any Key to Continue...");
                    Console.ResetColor();
                    Console.ReadLine();
                }
            } while (b);
        }

        static void omar()
        {
            if (isadmin)
            {
                admin();
            }
            else
            {
                NormalUser();
            }
            // Method if admin want to edit some data for patient
            static void admin()
            {
                // Here is the code to be added by Mahmoud Akasha as he is responsible for the display and data editing section
            }
            // Method For Normal User
            static void NormalUser()
            {
                bool a = false;
                // Methods Basic Patient Data
                ShowPatientRegistrationArt();
                ShowSectionHeader("Basic Patient Data");
                GetValidName();
                GetNationalID();
                GetValidAge();
                GetValidGender(ref a);
                GetValidMaritalStatus(ref a);
                GetValidPhoneNumberOfPatient();
                GetValidEmailFromPatient();
                ShowLoading();
                // Methods Medical Patient Data
                ShowSectionHeader("Medical Patient Data");
                GetValidBloodType(ref a);
                GetValidchronicdiseases(ref a);
                SmokerOrNot(ref a);
                ShowLoading();
                Console.ForegroundColor = ConsoleColor.Red;
                // if Patient want to log in to the hospital
                Console.WriteLine("Do you want to log in to the hospital?");
                Console.ResetColor();
                Console.WriteLine("1. YES");
                Console.WriteLine("2. NO");
                int resp = int.Parse(Console.ReadLine());
                do
                {
                    if (resp == 1)
                    {
                        // Admission Information
                        ShowSectionHeader("Admission Information");
                        RegisterAdmissionInfo();
                        Department(ref a);
                        Room_Number();
                        ShowLoading();
                    }
                    else if (resp == 2)
                    {
                        break;
                    }
                    else
                    {
                        a = true;
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice, please try again...");
                        Console.WriteLine("Press Enter Any Key to Continue...");
                        Console.ResetColor();
                        Console.ReadLine();
                    }
                } while (a);
                // Methods Emergency Contact Data
                ShowSectionHeader("Emergency Contact Data");
                GetValidNameOfEmergency();
                GetValidPhoneNumberOfEmergency();
                GetValidRelationship();
                ShowLoading();
                // Methods To Display Patient Full Information
                ShowSectionHeader("Patient Full Information");
                DisplayFullInformation();
                ReturnToMainMenuOrExit();

            }
            // Method to Display Registration interface
            static void ShowPatientRegistrationArt()
            {
                string[] art = {

        "                          ██████╗   █████╗  ████████╗ ██╗ ███████╗ ███╗   ██╗ ████████╗                             ",
        "                          ██╔══██╗ ██╔══██╗ ╚══██╔══╝ ██║ ██╔════╝ ████╗  ██║ ╚══██╔══╝                             ",
        "                          ██████╔╝ ███████║    ██║    ██║ █████╗   ██╔██╗ ██║    ██║                                ",
        "                          ██╔═══╝  ██╔══██║    ██║    ██║ ██╔══╝   ██║╚██╗██║    ██║                                ",
        "                          ██║      ██║  ██║    ██║    ██║ ███████╗ ██║ ╚████║    ██║                                ",
        "                          ╚═╝      ╚═╝  ╚═╝    ╚═╝    ╚═╝ ╚══════╝ ╚═╝  ╚═══╝    ╚═╝                                ",
        "                                                                                                                    ",
        "                                                                                                                    ",
        " ██████╗   ███████╗  ██████╗    ██╗   ███████╗  ████████╗  ██████╗    █████╗   ████████╗  ██╗   ██████╗   ███╗   ██╗",
        " ██╔══██╗  ██╔════╝  ██╔════╝   ██║  ██╔════╝   ╚══██╔══╝  ██╔══██╗  ██╔══██╗  ╚══██╔══╝  ██║  ██╔═████╗  ████╗  ██║",
        " ██████╔╝  █████╗    ██║  ███╗  ██║  ╚█████╗       ██║     ██████╔╝  ███████║     ██║     ██║  ██║██╔██║  ██╔██╗ ██║",
        " ██╔══██╗  ██╔══╝    ██║   ██║  ██║   ╚═══██╗      ██║     ██╔══██╗  ██╔══██║     ██║     ██║  ████╔╝██║  ██║╚██╗██║",
        " ██║  ██║  ███████╗  ╚██████╔╝  ██║  ██████╔╝      ██║     ██║  ██║  ██║  ██║     ██║     ██║  ╚██████╔╝  ██║ ╚████║",
        " ╚═╝  ╚═╝  ╚══════╝   ╚═════╝   ╚═╝  ╚═════╝       ╚═╝     ╚═╝  ╚═╝  ╚═╝  ╚═╝     ╚═      ╚═╝   ╚═════╝   ╚═╝  ╚═══╝"
    };
                Console.Clear();
                int screenWidth = Console.WindowWidth;
                int screenHeight = Console.WindowHeight;
                int artWidth = art[0].Length;
                int artHeight = art.Length;
                int leftPadding = Math.Max((screenWidth - artWidth) / 2, 0);
                int topPadding = Math.Max((screenHeight - artHeight) / 2, 0);
                if (topPadding >= Console.WindowHeight) topPadding = Console.WindowHeight - 1;
                if (leftPadding >= Console.WindowWidth) leftPadding = Console.WindowWidth - 1;
                Console.SetCursorPosition(0, topPadding);
                Console.ForegroundColor = ConsoleColor.DarkRed;
                foreach (var line in art)
                {
                    int safeLeftPadding = Math.Max(0, Math.Min(leftPadding, Console.WindowWidth - line.Length));
                    Console.SetCursorPosition(safeLeftPadding, Console.CursorTop);
                    Thread.Sleep(200);
                    Console.WriteLine(line);
                }
                Console.WriteLine();
                Console.WriteLine();
                string message = "Press Any Key To Continue.... ";
                int msgLeftPadding = Math.Max((screenWidth - message.Length) / 2, 0);
                int msgTopPadding = Console.CursorTop;
                if (msgTopPadding >= Console.WindowHeight) msgTopPadding = Console.WindowHeight - 1;
                Console.ForegroundColor = ConsoleColor.White;
                Console.SetCursorPosition(msgLeftPadding, msgTopPadding);
                Console.Write(message);
                Console.ResetColor();
                Console.ReadKey();
                Console.Clear();
            }
            // Methods  for collecting basic data from the Patient .
            // Patient's name
            static string GetValidName()
            {
                while (true)
                {
                    Console.Write("Patient's Full Name: ");
                    Patient_Name = Console.ReadLine();
                    Regex regex = new Regex("^[a-zA-Z ]+$");
                    if (regex.IsMatch(Patient_Name) && Patient_Name.Trim() != "")
                    {
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(" Invalid name! Please enter letters only (no numbers or symbols).");
                        Console.ResetColor();
                    }
                }

                return Patient_Name;
            }

            // Patient's National ID
            static void GetNationalID()
            {
                while (true)
                {
                    Console.Write("Patient's National ID: ");
                    National_ID = Console.ReadLine();
                    Regex regex = new Regex(@"^\d{14}$");
                    if (regex.IsMatch(National_ID))
                    {
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(" Invalid National ID! It must contain exactly 14 digits.");
                        Console.ResetColor();
                    }
                }
            }
            // Patient's Age
            static string GetValidAge()
            {
                int Age_num;
                while (true)
                {
                    Console.Write("Patient's Age: ");
                    Patient_Age = Console.ReadLine();
                    if (int.TryParse(Patient_Age, out Age_num) && Age_num >= 1 && Age_num <= 120)
                    {
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid Age! Please enter exactly Valid Age...");
                        Console.ResetColor();
                    }
                }

                return Patient_Age;
            }
            // Patient's Gender
            static void GetValidGender(ref bool a)
            {
                do
                {
                    a = false;
                    Console.WriteLine("Patient's Gender: ");
                    Console.WriteLine("1. Male ");
                    Console.WriteLine("2. Female");
                    int choice = int.Parse(Console.ReadLine());
                    if (choice == 1)
                    {
                        Gender = "Male";
                    }
                    else if (choice == 2)
                    {
                        Gender = "Female";
                    }
                    else
                    {
                        a = true;
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice, please try again...");
                        Console.WriteLine("Press Enter Any Key to Continue...");
                        Console.ResetColor();
                        Console.ReadLine();
                    }
                } while (a);
            }
            // Patient's Marital Status
            static void GetValidMaritalStatus(ref bool a)
            {
                do
                {
                    a = false;
                    Console.WriteLine("Patient's Marital Status:");
                    Console.WriteLine("1. Single");
                    Console.WriteLine("2. Married");
                    Console.WriteLine("3. Divorced");
                    Console.WriteLine("4. Widowed");
                    int choice = int.Parse(Console.ReadLine());
                    switch (choice)
                    {
                        case 1:
                            Marital_Status = "Single";
                            break;
                        case 2:
                            Marital_Status = "Married";
                            break;
                        case 3:
                            Marital_Status = "Divorced";
                            break;
                        case 4:
                            Marital_Status = "Widowed";
                            break;
                        default:
                            a = true;
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid choice, please try again...");
                            Console.WriteLine("Press Enter Any Key to Continue...");
                            Console.ResetColor();
                            Console.ReadLine();
                            break;
                    }
                } while (a);
            }
            // Patient's Phone Number
            static string GetValidPhoneNumberOfPatient()
            {
                while (true)
                {
                    Console.Write("Phone Number: ");
                    Patient_PhoneNumber = Console.ReadLine();
                    Regex regex = new Regex(@"^(010|011|012|015)\d{8}$");
                    if (regex.IsMatch(Patient_PhoneNumber))
                    {
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid phone number! Please enter exactly 11 digits.");
                        Console.ResetColor();
                    }
                }
                return Patient_PhoneNumber;
            }
            // Patient's Email Address
            static void GetValidEmailFromPatient()
            {
                while (true)
                {
                    Console.Write("Patient's Email Address: ");
                    Patient_Email = Console.ReadLine();
                    Regex regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                    if (regex.IsMatch(Patient_Email))
                    {
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(
                            "Invalid email format! Please enter a valid email address like example@gmail.com.");
                        Console.ResetColor();
                    }
                }
            }
            // Methods  for collecting Medical data from the Patient .
            // Patient's Blood Type
            static void GetValidBloodType(ref bool a)
            {
                do
                {
                    a = false;
                    Console.WriteLine("Patient's Blood Type:");
                    Console.WriteLine("1. A+");
                    Console.WriteLine("2. A-");
                    Console.WriteLine("3. B+");
                    Console.WriteLine("4. B-");
                    Console.WriteLine("5. AB+");
                    Console.WriteLine("6. AB-");
                    Console.WriteLine("7. O+");
                    Console.WriteLine("8. O-");
                    int choice = int.Parse(Console.ReadLine());
                    switch (choice)
                    {
                        case 1:
                            BloodType = "A+";
                            break;
                        case 2:
                            BloodType = "A-";
                            break;
                        case 3:
                            BloodType = "B+";
                            break;
                        case 4:
                            BloodType = "B-";
                            break;
                        case 5:
                            BloodType = "AB+";
                            break;
                        case 6:
                            BloodType = "AB-";
                            break;
                        case 7:
                            BloodType = "O+";
                            break;
                        case 8:
                            BloodType = "O-";
                            break;
                        default:
                            a = true;
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid choice, please try again...");
                            Console.WriteLine("Press Enter Any Key to Continue...");
                            Console.ResetColor();
                            Console.ReadLine();
                            break;
                    }
                } while (a);
            }
            // Patient's chronic diseases 
            static void GetValidchronicdiseases(ref bool a)
            {
                do
                {
                    a = false;
                    Console.WriteLine("Does the patient suffer from chronic diseases?");
                    Console.WriteLine("1. Yes");
                    Console.WriteLine("2. No");
                    int choice = int.Parse(Console.ReadLine());
                    if (choice == 1)
                    {
                        while (true)
                        {
                            Console.Write("Specify: ");
                            ChronicDiseases = Console.ReadLine();
                            Regex regex = new Regex("^[a-zA-Z ]+$");
                            if (regex.IsMatch(ChronicDiseases) && ChronicDiseases.Trim() != "")
                            {
                                break;
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine(
                                    " Invalid ChronicDiseases! Please enter letters only (no numbers or symbols).");
                                Console.ResetColor();
                            }
                        }
                    }
                    else if (choice == 2)
                    {
                        ChronicDiseases = "The patient does not suffer from any chronic diseases.";
                    }
                    else
                    {
                        a = true;
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice, please try again...");
                        Console.WriteLine("Press Enter Any Key to Continue...");
                        Console.ResetColor();
                        Console.ReadLine();
                    }
                } while (a);
            }
            // Is the Patient smoking?
            static void SmokerOrNot(ref bool a)
            {
                do
                {
                    a = false;
                    Console.WriteLine("Is the Patient smoking?");
                    Console.WriteLine("1. Yes");
                    Console.WriteLine("2. No");
                    int smoke = int.Parse(Console.ReadLine());
                    if (smoke == 1)
                    {
                        Patient_Smoking = "Yes";
                    }
                    else if (smoke == 2)
                    {
                        Patient_Smoking = "No";
                    }
                    else
                    {
                        a = true;
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice, please try again...");
                        Console.WriteLine("Press Enter Any Key to Continue...");
                        Console.ResetColor();
                        Console.ReadLine();
                        break;
                    }
                } while (a);
            }
            // Register Admission Information
            static void RegisterAdmissionInfo()
            {
                DateTime valiAdDate;
                while (true)
                {
                    Console.WriteLine("Enter Admission Date (dd/MM/yyyy): ");
                    Admission_Date = Console.ReadLine();
                    if (DateTime.TryParseExact(Admission_Date, "dd/MM/yyyy", CultureInfo.InvariantCulture,
                            DateTimeStyles.None, out valiAdDate))
                    {
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(" Invalid Date Format! Please enter the date in format dd/MM/yyyy");
                        Console.ResetColor();
                    }
                }
            }
            // Department Name
            static void Department(ref bool a)
            {
                do
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Enter Department Number : ");
                    Console.ResetColor();
                    Console.WriteLine("1. Emergency Department (ER)");
                    Console.WriteLine("2. Cardiology Department");
                    Console.WriteLine("3. Neurology Department");
                    Console.WriteLine("4. Orthopedics Department");
                    Console.WriteLine("5. Pediatrics Department");
                    Console.WriteLine("6. Oncology Department");
                    Console.WriteLine("7. Surgery Department");
                    Console.WriteLine("8. Intensive Care Unit (ICU) Department");
                    Console.WriteLine("9. Radiology Department");
                    Console.Write("10. Obstetrics & Gynecology (OB/GYN) Department");
                    int dep_choice = int.Parse(Console.ReadLine());
                    switch (dep_choice)
                    {
                        case 1:
                            Department_Name = "Emergency Department (ER)";
                            break;
                        case 2:
                            Department_Name = "Cardiology Department ";
                            break;
                        case 3:
                            Department_Name = "Neurology Department ";
                            break;
                        case 4:
                            Department_Name = "Orthopedics Department ";
                            break;
                        case 5:
                            Department_Name = "Pediatrics Department ";
                            break;
                        case 6:
                            Department_Name = "Oncology Department";
                            break;
                        case 7:
                            Department_Name = "Surgery Department";
                            break;
                        case 8:
                            Department_Name = "Intensive Care Unit (ICU) ";
                            break;
                        case 9:
                            Department_Name = "Radiology Department";
                            break;
                        case 10:
                            Department_Name = "Obstetrics & Gynecology (OB/GYN) ";
                            break;
                        default:
                            a = true;
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid choice, please try again...");
                            Console.WriteLine("Press Enter Any Key to Continue...");
                            Console.ResetColor();
                            Console.ReadLine();
                            break;
                    }
                } while (a);
            }
            // Room Number
            static string Room_Number()
            {
                while (true)
                {
                    Console.WriteLine("Enter Room Number: ");
                    room_number = Console.ReadLine();
                    Regex regex = new Regex(@"^(\d{2}|\d{3})$");
                    if (regex.IsMatch(room_number))
                    {
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid Room Please enter exactly Valid Room...");
                        Console.ResetColor();
                    }
                }
                return room_number;
            }
            // Emergency Contact Name
            static string GetValidNameOfEmergency()
            {
                while (true)
                {
                    Console.Write("Emergency Contact Name: ");
                    Emergency_Contact_Name = Console.ReadLine();
                    Regex regex = new Regex("^[a-zA-Z ]+$");
                    if (regex.IsMatch(Emergency_Contact_Name) && Emergency_Contact_Name.Trim() != "")
                    {
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(" Invalid name! Please enter letters only (no numbers or symbols).");
                        Console.ResetColor();
                    }
                }
                return Emergency_Contact_Name;
            }
            // Emergency Contact Phone
            static string GetValidPhoneNumberOfEmergency()
            {
                while (true)
                {
                    Console.Write("Emergency Contact Phone: ");
                    Emergency_Contact_Phone = Console.ReadLine();
                    Regex regex = new Regex(@"^(010|011|012|015)\d{8}$");
                    if (regex.IsMatch(Emergency_Contact_Phone))
                    {
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid phone number! Please enter exactly 11 digits.");
                        Console.ResetColor();
                    }
                }
                return Emergency_Contact_Phone;
            }
            // Relationship 
            static string GetValidRelationship()
            {
                while (true)
                {
                    Console.Write("Relationship: ");
                    Emergency_Relationship = Console.ReadLine();
                    Regex regex = new Regex("^[a-zA-Z ]+$");
                    if (regex.IsMatch(Emergency_Relationship) && Emergency_Relationship.Trim() != "")
                    {
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(" Invalid Relationship ! Please enter letters only (no numbers or symbols).");
                        Console.ResetColor();
                    }
                }
                return Emergency_Relationship;
            }
            // Display Full Information 
            static void DisplayFullInformation()
            {
                // Create Arandom Number for ID
                int randomNumber = rnd.Next(1000, 9999999);
                string start = "PT-";
                string ID = start + randomNumber.ToString();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Basic Patient Data");
                Console.ResetColor();
                Console.WriteLine($"Patient ID: {ID}");
                Console.WriteLine($"Patient's Full Name: {Patient_Name}");
                Console.WriteLine($"Patient's National ID: {National_ID}");
                Console.WriteLine($"Patient's Age: {Patient_Age}");
                Console.WriteLine($"Patient's Gender: {Gender}");
                Console.WriteLine($"Patient's Marital Status: {Marital_Status}");
                Console.WriteLine($"Patient's Phone Number: {Patient_PhoneNumber}");
                Console.WriteLine($"Patient's Email Address: {Patient_Email}");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Medical Patient Data");
                Console.ResetColor();
                Console.WriteLine($"Patient's Blood Type: {BloodType}");
                Console.WriteLine($"Chronic Diseases: {ChronicDiseases}");
                Console.WriteLine($"the Patient smoking: {Patient_Smoking}");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Admission Information");
                Console.ResetColor();
                Console.WriteLine($"Admission Date : {Admission_Date}");
                Console.WriteLine($"Department Name : {Department_Name}");
                Console.WriteLine($"Room Number : {room_number}");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Emergency Contact Data");
                Console.ResetColor();
                Console.WriteLine($"Emergency Contact Name: {Emergency_Contact_Name}");
                Console.WriteLine($"Emergency Contact Phone: {Emergency_Contact_Phone}");
                Console.WriteLine($"Relationship: {Emergency_Relationship}");
                Console.ResetColor();
            }
            // Method For Return To Main Menu Or Exit
            static void ReturnToMainMenuOrExit()
            {
                Console.WriteLine("Do you want to return to the main menu again?");
                Console.WriteLine("1. yes");
                Console.WriteLine("2. no");
                int respond = int.Parse(Console.ReadLine());
                if (respond == 1)
                {
                    huda();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nPress Enter to Exit...");
                    Console.ResetColor();
                    Console.ReadLine();
                }
            }
            // Method For Show Section Header 
            static void ShowSectionHeader(string sectionTitle)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                string line = new string('═', 60);
                int screenWidth = Console.WindowWidth;
                string title = $" {sectionTitle}  ";
                int leftPadding = Math.Max((screenWidth - title.Length) / 2, 0);
                int linePadding = Math.Max((screenWidth - line.Length) / 2, 0);
                Console.SetCursorPosition(linePadding, Console.CursorTop);
                Console.WriteLine(line);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.SetCursorPosition(leftPadding, Console.CursorTop);
                Console.WriteLine(title);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.SetCursorPosition(linePadding, Console.CursorTop);
                Console.WriteLine(line);
                Console.ResetColor();
                Console.WriteLine();
            }
            // Loading effect
            static void ShowLoading()
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n Please wait for the next section.\n");
                Console.Write("Loding");
                for (int i = 0; i < 6; i++)
                {
                    Console.Write(".");
                    Thread.Sleep(600);
                }
                Console.WriteLine("\nDone Loading!");
                Thread.Sleep(1500);
                Console.ResetColor();
                Console.Clear();
            }
        }
    }
}

