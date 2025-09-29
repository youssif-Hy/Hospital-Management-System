using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Hospital_Management_System.Blood_Bamk
{
    internal class BloodBankSCE
    {
        // Static list to store blood form data
        static List<string> Donatorsname = new List<string>();
        static List<int> DonatorAge = new List<int>();
        static List<string> ID = new List<string>();
        static List<string> gove = new List<string>();
        static List<string> Gender = new List<string>();
        static List<string> phonenum = new List<string>();
        static List<string> bloodtype = new List<string>();
        //---------------------------------------------------------------------------------------
        void maincreen()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;
            Console.Clear();

            string[] bloodBankArt = 
            {
                "██████╗░██╗░░░░░░█████╗░░█████╗░██████╗    ██████╗░░█████╗░███╗░░██╗██╗  ██╗ ",
                "██╔══██╗██║░░░░░██╔══██╗██╔══██╗██╔══██╗   ██╔══██╗██╔══██╗████╗░██║██║ ██╔ ",
                "██████╦╝██║░░░░░██║░░██║██║░░██║██║  ██║   ██████╦╝███████║██╔██╗██║██║██╔╝  ",
                "██╔══██╗██║░░░░░██║░░██║██║░░██║██║  ██║   ██╔══██╗██╔══██║██║╚████║█████╗   ",
                "██████╦╝███████╗╚█████╔╝╚█████╔╝██████╔╝   ██████╦╝██║░░██║██║░╚███║██╔═██╗  ",
                "╚═════╝░╚══════╝░╚════╝░░╚════╝░╚═════╝    ╚═════╝░╚═╝░░╚═╝╚═╝░░╚══╝██║  ██╗  "

            };
            Console.WriteLine("\n\n\n\n\n\n");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            foreach (var line in bloodBankArt)
            {
                Thread.Sleep(300);
                Console.WriteLine("\t\t\t" + line);
            }

            Console.WriteLine("\n\n\n");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\t\n\n\n\n\tPress Any Key To Continue ");
            Console.ResetColor();

            Console.ReadKey();
            Console.Clear();
            menu();
        }
        // --------------------------- menu ---------------------------
        void menu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;

            string title = "WELCOME TO OUR BLOOD BANK";
            string sub = "Saving lives, one donation at a time 🩸";

            Console.WriteLine(new string(' ', Console.WindowWidth));
            Console.WriteLine(CenterText("╔═══════════════════════════════════════════╗"));
            Console.WriteLine(CenterText("║                                           ║"));
            Console.WriteLine(CenterText($"║   {title}   ║"));
            Console.WriteLine(CenterText("║                                           ║"));
            Console.WriteLine(CenterText("╚═══════════════════════════════════════════╝"));
            Console.WriteLine(new string(' ', Console.WindowWidth));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\n" + CenterText(sub) + "\n");
            Console.ResetColor();

            Console.WriteLine(" \n\tChoose from the list...");
            Console.WriteLine(" \n\t 1 - Blood Donation Guide");
            Console.WriteLine(" \n\t 2 - New Donation");
            Console.WriteLine(" \n\t 3 - Request Blood");
            Console.Write("\n\n\t Enter your choice: ");

            string input = Console.ReadLine();
            if (int.TryParse(input, out int BChoice))
            {
                switch (BChoice)
                {
                    case 1:
                        ShowDonationGuide();
                        break;
                    case 2:
                        Console.Clear();
                        Donation();
                        Console.WriteLine("\n\tPress any key to return to menu...");
                        Console.ReadKey();
                        menu();
                        break;
                    case 3:
                        Console.Clear();
                        RequestBlood();
                        Console.WriteLine("\n\tPress any key to return to menu...");
                        Console.ReadKey();
                        menu();
                        break;
                    default:
                        Console.WriteLine("\n\t⚠ Invalid choice! Press any key to try again...");
                        Console.ReadKey();
                        menu();
                        break;
                }
            }
            else
            {
                Console.WriteLine("\n\t⚠ Please enter a valid number! Press any key to try again...");
                Console.ReadKey();
                menu();
            }
        }
        // --------------------------- ShowDonationGuide ---------------------------
        void ShowDonationGuide()
        {
            Console.Clear();

            // العنوان
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(CenterText("╔══════════════════════════════════════════════╗"));
            Console.WriteLine(CenterText("║         *** Blood Donation Guide ***         ║"));
            Console.WriteLine(CenterText("╚══════════════════════════════════════════════╝"));
            Console.ResetColor();
            Console.WriteLine();

            // الشروط
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(CenterText(">> 1. Eligibility Requirements <<"));
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n- Age must be between 18 and 60 years.");
            Console.WriteLine("- Weight must be at least 50 kg.");
            Console.WriteLine("- Must be free of infectious diseases (Hepatitis, HIV, Malaria).");
            Console.WriteLine("- No major surgery in the past 6 months.");
            Console.WriteLine("- No medication intake that affects donation in the past 7 days.");
            Console.WriteLine("- Light meal before donation is recommended.");
            Console.WriteLine("- Minimum 3 months gap between donations.\n");
            Console.ResetColor();

            // الفوائد
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(CenterText(">> 2. Benefits of Blood Donation <<"));
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n- Stimulates blood circulation.");
            Console.WriteLine("- Reduces excess iron levels.");
            Console.WriteLine("- Free health check (Blood Pressure, Hemoglobin, Virus tests).\n");
            Console.ResetColor();

            // الجدول
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(CenterText(">> 3. Blood Type Compatibility Table <<\n"));
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkRed;

            Console.WriteLine("\t+-----------+--------------------------+----------------------------+");
            Console.WriteLine("\t| Blood Type | Can Donate To           | Can Receive From           |");
            Console.WriteLine("\t+-----------+--------------------------+----------------------------+");
            Console.WriteLine("\t| O-         | All Types               | O-                         |");
            Console.WriteLine("\t| O+         | O+, A+, B+, AB+         | O+, O-                     |");
            Console.WriteLine("\t| A-         | A-, A+, AB-, AB+        | A-, O-                     |");
            Console.WriteLine("\t| A+         | A+, AB+                 | A+, A-, O+, O-             |");
            Console.WriteLine("\t| B-         | B-, B+, AB-, AB+        | B-, O-                     |");
            Console.WriteLine("\t| B+         | B+, AB+                 | B+, B-, O+, O-             |");
            Console.WriteLine("\t| AB-        | AB-, AB+                | AB-, A-, B-, O-            |");
            Console.WriteLine("\t| AB+        | AB+ Only                | All Types                  |");
            Console.WriteLine("\t+-----------+--------------------------+----------------------------+\n");
            Console.ResetColor();

            // ملاحظات
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(CenterText(">> 4. Important Notes <<"));
            Console.ResetColor();
            Console.WriteLine("\n- O- is the universal donor.");
            Console.WriteLine("- AB+ is the universal recipient.");
            Console.WriteLine("- Always donate at certified centers with sterile equipment.\n");

            // العودة
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(CenterText("Press any key to return to the Blood Bank menu..."));
            Console.ResetColor();
            Console.ReadKey();
            menu();
        }

        void Donation()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(CenterText("╔══════════════════════════════════════════════╗"));
            Console.WriteLine(CenterText("║             *** Blood Donation ***           ║"));
            Console.WriteLine(CenterText("╚══════════════════════════════════════════════╝"));
            Console.ResetColor();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            string title = ">> 2. Benefits of Blood Donation <<";
            Console.WriteLine(CenterText(title));
            Console.ResetColor();

            // الفوائد نفسها
            Console.ForegroundColor = ConsoleColor.Green;
            string[] benefits = {
     "- Stimulates blood circulation.",
     "- Reduces excess iron levels.",
     "- Free health check (Blood Pressure, Hemoglobin, Virus tests)."
 };
            Console.WriteLine("\n");
            foreach (string benefit in benefits)
            {
                TypeLineSlow(CenterText(benefit), 30); // تأثير كتابة فقط
                Console.WriteLine("\n");
                Thread.Sleep(30); // وقت بسيط بين كل فائدة
            }

            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n");
            Console.WriteLine("For More Info Visit Donation Guide ");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n");
            Console.Write(CenterText("\n\n\tAre you sure you want to donate (yes/no)? "));
            string DonateORno = Console.ReadLine().ToLower();

            if (DonateORno.Trim() == "yes" || DonateORno == "y")
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(CenterText("╔══════════════════════════════════════════════╗"));
                Console.WriteLine(CenterText("║             *** Donation Form ***            ║"));
                Console.WriteLine(CenterText("╚══════════════════════════════════════════════╝"));
                Console.ResetColor();
                Console.WriteLine();

                //------------------------------------------------------------------------------------------------------------------------------
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Full Name: ");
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
                //----------------------------------------------------------------------------------------------------------------------------------
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Date of Birth (dd/mm/yyyy): ");
                Console.ResetColor();
                string dobInput = Console.ReadLine();
                DateTime dob;
                while (!DateTime.TryParseExact(dobInput, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dob)
                       || dob > DateTime.Now)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(CenterText("❌ Invalid date. You must be at least 18 years old and enter the format dd/mm/yyyy."));
                    Console.ResetColor();
                    TypeLineSlow(CenterText("➤ Please re-enter your Date of Birth (dd/mm/yyyy): "));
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
                    menu();
                    return;
                }
                //-------------------------------------------------------------------------------------------------------------------------------------
                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Gender (male/female): ");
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
                //---------------------------------------------------------------------------------------------------------

                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Enter governorate name (e.g., Cairo): ");
                Console.ResetColor();
                string gov = Console.ReadLine().Trim().ToLower();
                while (true)
                {
                    if (gov == "cairo" || gov == "alexandria" || gov == "portsaid" || gov == "suez" || gov == "damietta" || gov == "dakahlia" || gov == "sharqia" || gov == "qalyubia"
                        || gov == "kafr el-sheikh" || gov == "gharbia" || gov == "monufia" || gov == "beheira" || gov == "ismailia" || gov == "giza" || gov == "beni suef" || gov == "faiyum"
                        || gov == "minya" || gov == "asyut" || gov == "sohag" || gov == "qena" || gov == "aswan" || gov == "luxor" || gov == "red sea" || gov == "new valley" ||
                       gov == "matrouh" || gov == "north sinai" || gov == "south sinai" || gov == "outside egypt")
                    {
                        gove.Add(gov);
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("❌ Invalid governorate Name.");
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("Please enter a valid governorate: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        gov = Console.ReadLine().Trim().ToLower();
                    }
                }
                //-----------------------------------------------------------------------------------------------------------------------------------
                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ National ID: ");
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

                string govCode = id.Substring(7, 2);
                bool govMatch = false;

                if ((gov == "cairo" && govCode == "01") ||
                    (gov == "alexandria" && govCode == "02") ||
                    (gov == "portsaid" && govCode == "03") ||
                    (gov == "suez" && govCode == "04") ||
                    (gov == "damietta" && govCode == "11") ||
                    (gov == "dakahlia" && govCode == "12") ||
                    (gov == "sharqia" && govCode == "13") ||
                    (gov == "qalyubia" && govCode == "14") ||
                    (gov == "kafr el-sheikh" && govCode == "15") ||
                    (gov == "gharbia" && govCode == "16") ||
                    (gov == "monufia" && govCode == "17") ||
                    (gov == "beheira" && govCode == "18") ||
                    (gov == "ismailia" && govCode == "19") ||
                    (gov == "giza" && govCode == "21") ||
                    (gov == "beni suef" && govCode == "22") ||
                    (gov == "faiyum" && govCode == "23") ||
                    (gov == "minya" && govCode == "24") ||
                    (gov == "asyut" && govCode == "25") ||
                    (gov == "sohag" && govCode == "26") ||
                    (gov == "qena" && govCode == "27") ||
                    (gov == "aswan" && govCode == "28") ||
                    (gov == "luxor" && govCode == "29") ||
                    (gov == "red sea" && govCode == "31") ||
                    (gov == "new valley" && govCode == "32") ||
                    (gov == "matrouh" && govCode == "33") ||
                    (gov == "north sinai" && govCode == "34") ||
                    (gov == "south sinai" && govCode == "35") ||
                    (gov == "outside egypt" && govCode == "88"))
                {
                    govMatch = true;
                }

                // Validate National ID matches entered data
                while (!birthMatch || !genderMatch || !govMatch)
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

                    govCode = id.Substring(7, 2);
                    govMatch = false;

                    if ((gov == "cairo" && govCode == "01") ||
                        (gov == "alexandria" && govCode == "02") ||
                        (gov == "portsaid" && govCode == "03") ||
                        (gov == "suez" && govCode == "04") ||
                        (gov == "damietta" && govCode == "11") ||
                        (gov == "dakahlia" && govCode == "12") ||
                        (gov == "sharqia" && govCode == "13") ||
                        (gov == "qalyubia" && govCode == "14") ||
                        (gov == "kafr el-sheikh" && govCode == "15") ||
                        (gov == "gharbia" && govCode == "16") ||
                        (gov == "monufia" && govCode == "17") ||
                        (gov == "beheira" && govCode == "18") ||
                        (gov == "ismailia" && govCode == "19") ||
                        (gov == "giza" && govCode == "21") ||
                        (gov == "beni suef" && govCode == "22") ||
                        (gov == "faiyum" && govCode == "23") ||
                        (gov == "minya" && govCode == "24") ||
                        (gov == "asyut" && govCode == "25") ||
                        (gov == "sohag" && govCode == "26") ||
                        (gov == "qena" && govCode == "27") ||
                        (gov == "aswan" && govCode == "28") ||
                        (gov == "luxor" && govCode == "29") ||
                        (gov == "red sea" && govCode == "31") ||
                        (gov == "new valley" && govCode == "32") ||
                        (gov == "matrouh" && govCode == "33") ||
                        (gov == "north sinai" && govCode == "34") ||
                        (gov == "south sinai" && govCode == "35") ||
                        (gov == "outside egypt" && govCode == "88"))
                    {
                        govMatch = true;
                    }
                }
                //-----------------------------------------------------------------------------------------------------------------------------

                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Phone Number: ");
                Console.ResetColor();
                string phone = Console.ReadLine().Trim();
                while (true)
                {
                    if ((phone.StartsWith("011") || phone.StartsWith("010") || phone.StartsWith("012") ||
                        phone.StartsWith("015")) && phone.Length == 11)
                    {
                        phonenum.Add(phone);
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

                //-----------------------------------------------------------------------
                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Enter Your Blood Type: ");
                Console.ResetColor();
                string blood = Console.ReadLine().Trim().ToUpper();
                while (true)
                {
                    if (blood == "O-" || blood == "O+" || blood == "A-" || blood == "A+" || blood == "AB-" || blood == "AB+" ||
                        blood == "B-" || blood == "B+")
                    {
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("❌ Invalid blood Type.");
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("Please enter a valid blood Type: ");
                        Console.ForegroundColor = ConsoleColor.White;
                        blood = Console.ReadLine().Trim().ToUpper();
                    }
                }

                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Cyan;
                TypeLineSlow(CenterText("✅ General Health Questions"));
                Console.ResetColor();
                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Have you donated blood before? ");
                Console.ResetColor();
                string before = Console.ReadLine().Trim().ToLower();
                if (before == "yes" || before == "y")
                {
                    Console.WriteLine("\n");
                    Console.ForegroundColor = ConsoleColor.Green;
                    TypeLineSlow("   ➤ How many months ago was the last donation? ");
                    Console.ResetColor();
                    if (int.TryParse(Console.ReadLine(), out int lastdonateAns))
                    {
                        if (lastdonateAns < 3)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            TypeLineSlow("  ❌ You Can't donate");
                            Console.ResetColor();
                            Console.WriteLine("Press any key to return to menu...");
                            Console.ReadKey();
                            menu();
                            return;
                        }
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid input. Assuming no recent donation.");
                        Console.ResetColor();
                    }
                }

                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Do you feel well and healthy today? ");
                Console.ResetColor();
                string feelWell = Console.ReadLine().Trim().ToLower();
                if (feelWell == "no" || feelWell == "n")
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    TypeLineSlow("  ❌ You must feel well to donate.");
                    Console.ResetColor();
                    Console.WriteLine("Press any key to return to menu...");
                    Console.ReadKey();
                    menu();
                    return;
                }
                //-----------------------------------------------------------------------------

                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Are you currently taking any medications? ");
                Console.ResetColor();
                string takingMeds = Console.ReadLine().Trim().ToLower();
                if (takingMeds == "yes" || takingMeds == "y")
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n");
                    TypeLineSlow("  ⚠️ Please inform the medical team about your medication.");
                    Console.ResetColor();
                }
                //--------------------------------------------------------------------------

                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Do you weigh more than 50 kg (110 pounds)? ");
                Console.ResetColor();
                string weightAnswer = Console.ReadLine().Trim().ToLower();
                if (weightAnswer == "no" || weightAnswer == "n")
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("\n");
                    TypeLineSlow("  ❌ Minimum weight requirement not met.");
                    Console.ResetColor();
                    Console.WriteLine("Press any key to return to menu...");
                    Console.ReadKey();
                    menu();
                    return;
                }
                //-------------------------------------------------------------------------------
                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Cyan;
                TypeLineSlow(CenterText("🤧 Recent Illness/Symptoms "));
                Console.ResetColor();
                Console.WriteLine("\n");

                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Have you had fever, flu, or cough recently? ");
                Console.ResetColor();
                Console.WriteLine("\n");

                string hadFlu = Console.ReadLine().Trim().ToLower();
                if (hadFlu == "yes" || hadFlu == "y")
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("\n");
                    TypeLineSlow("  ❌ Please wait until you're fully recovered.");
                    Console.ResetColor();
                    Console.WriteLine("Press any key to return to menu...");
                    Console.ReadKey();
                    menu();
                    return;
                }
                //----------------------------------------------------------
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Any recent fatigue or weight loss? ");
                Console.ResetColor();
                string fatigue = Console.ReadLine().Trim().ToLower();
                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Do you have sore throat or shortness of breath? ");
                Console.ResetColor();
                string breathIssues = Console.ReadLine().Trim().ToLower();
                Console.WriteLine("\n");

                if (breathIssues == "yes" || breathIssues == "y")
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("\n");
                    TypeLineSlow("  ❌ Please recover fully before donating.");
                    Console.ResetColor();
                    Console.WriteLine("Press any key to return to menu...");
                    Console.ReadKey();
                    menu();
                    return;
                }

                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Cyan;
                TypeLineSlow(CenterText("🩺 Medical History"));
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Do you have any heart or blood pressure issues? ");
                Console.ResetColor();
                Console.WriteLine("\n");
                string heartIssues = Console.ReadLine().Trim().ToLower();
                //--------------------------------------------------------------------------------------------
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n");
                TypeLineSlow("   ➤ Have you ever had hepatitis or HIV? ");
                Console.ResetColor();
                string hepatitis = Console.ReadLine().Trim().ToLower();
                if (hepatitis == "yes" || hepatitis == "y")
                {
                    Console.WriteLine("\n");
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    TypeLineSlow("  ❌ Sorry, you are not eligible to donate.");
                    Console.ResetColor();
                    Console.WriteLine("Press any key to return to menu...");
                    Console.ReadKey();
                    menu();
                    return;
                }
                //---------------------------------------------------------------------------

                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Any chronic diseases or bleeding disorders? ");
                Console.ResetColor();
                string chronic = Console.ReadLine().Trim().ToLower();

                Console.ForegroundColor = ConsoleColor.Cyan;
                //---------------------------------------------------------------------------
                Console.WriteLine("\n");
                TypeLineSlow(CenterText("💊 Medications/Vaccines"));
                Console.ResetColor();
                Console.WriteLine("\n");
                //----------------------------------------------------------------------------------------------                

                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Taking antibiotics or blood thinners now? ");
                Console.ResetColor();
                Console.WriteLine("\n");
                string medsNow = Console.ReadLine().Trim().ToLower();
                if (medsNow == "yes" || medsNow == "y")
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    TypeLineSlow("  ⚠️ Some medications may prevent donation. Please consult staff.");
                    Console.ResetColor();
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n");

                TypeLineSlow("   ➤ Had any vaccines in the last 2 weeks? ");
                Console.ResetColor();
                string recentVaccine = Console.ReadLine().Trim().ToLower();
                if (recentVaccine == "yes" || recentVaccine == "y")
                {
                    Console.WriteLine("\n");

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    TypeLineSlow("  ⚠️ Please wait 2 weeks after vaccination before donating.");
                    Console.ResetColor();
                }
                //---------------------------------------------------------------------------------------------------------------

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n");

                TypeLineSlow("   ➤ Had any surgery recently? ");
                Console.ResetColor();
                string surgery = Console.ReadLine().Trim().ToLower();
                //----------------------------------------------------------------------------------------------------------------

                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Cyan;
                TypeLineSlow(CenterText("🌍 Travel & Lifestyle"));
                Console.ResetColor();
                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Traveled to malaria areas in last 12 months? ");
                Console.ResetColor();
                string malariaTravel = Console.ReadLine().Trim().ToLower();
                if (malariaTravel == "yes" || malariaTravel == "y")
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n");

                    TypeLineSlow("  ⚠️ Travel to malaria areas may delay your eligibility.");
                    Console.ResetColor();
                    Console.WriteLine("\n");
                }

                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow("   ➤ Had tattoos, piercings, or acupuncture recently? ");
                Console.ResetColor();
                string tattoos = Console.ReadLine().Trim().ToLower();
                Console.WriteLine("\n");

                Console.ForegroundColor = ConsoleColor.Green;

                if (gender == "female")
                {
                    Console.WriteLine("\n");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    TypeLineSlow(CenterText("👩 Female Donor (if applicable)"));
                    Console.ResetColor();
                    Console.WriteLine("\n");
                    Console.ForegroundColor = ConsoleColor.Green;
                    TypeLineSlow("   ➤ Are you pregnant or recently gave birth? ");
                    Console.ResetColor();
                    string pregnancy = Console.ReadLine().Trim().ToLower();
                    Console.WriteLine("\n");
                    Console.ForegroundColor = ConsoleColor.Green;
                    TypeLineSlow("   ➤ Are you breastfeeding? ");
                    Console.ResetColor();
                    string breastfeeding = Console.ReadLine().Trim().ToLower();
                }

                // Add donor information to lists
                Donatorsname.Add(name);
                Gender.Add(gender);
                DonatorAge.Add(Age);
                bloodtype.Add(blood);
                ID.Add(id);

                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                TypeLineSlow(CenterText("✅ Thank you for completing the donation form!"));
                Console.WriteLine("\n");
                TypeLineSlow(CenterText("Your information has been recorded."));
                Console.ResetColor();

                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Blue;
                TypeLineSlow(CenterText("[ Press ENTER to return to menu ]"));
                Console.ResetColor();
                Console.ReadLine();
                menu();
            }
            else if (DonateORno.Trim() == "no" || DonateORno.Trim() == "n")
            {
                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Do You Want to Make another Operation? (yes/no)");
                Console.ResetColor();
                string Make = Console.ReadLine().ToLower();
                if (Make.Trim() == "yes")
                {
                    Console.Clear();
                    menu();
                }
                else if (Make.Trim() == "no")
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Thank you");
                    Console.ResetColor();
                    return;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice");
                    Console.ResetColor();
                    Console.WriteLine("Press Any Key For main menu");
                    Console.ReadKey();
                    Console.Clear();
                    menu();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid choice");
                Console.ResetColor();
                Console.WriteLine("Press Any Key For main menu");
                Console.ReadKey();
                Console.Clear();
                menu();
            }
        }


        // --------------------------- Request Blood ---------------------------
        void RequestBlood()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(CenterText("╔══════════════════════════════════════════════╗"));
            Console.WriteLine(CenterText("║             *** Blood Request ***            ║"));
            Console.WriteLine(CenterText("╚══════════════════════════════════════════════╝"));
            Console.ResetColor();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            TypeLineSlow("   ➤ Your Blood Type (e.g., O+, AB-): ");
            Console.ResetColor();
            string requesterBloodType = Console.ReadLine().Trim().ToUpper();

            while (true)
            {
                if (requesterBloodType == "O-" || requesterBloodType == "O+" ||
                    requesterBloodType == "A-" || requesterBloodType == "A+" ||
                    requesterBloodType == "B-" || requesterBloodType == "B+" ||
                    requesterBloodType == "AB-" || requesterBloodType == "AB+")
                {
                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("❌ Invalid blood type. Please enter a valid blood type (e.g., O+, AB-)");
                    Console.ResetColor();
                    Console.Write("Your Blood Type: ");
                    requesterBloodType = Console.ReadLine().Trim().ToUpper();
                }
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nYou can receive blood from these types:");
            Console.ResetColor();

            List<string> compatibleTypes = GetCompatibleBloodTypes(requesterBloodType);
            foreach (string type in compatibleTypes)
            {
                Console.WriteLine($"- {type}");
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            TypeLineSlow("\n   ➤ Preferred Governorate (e.g., Cairo, Alexandria): ");
            Console.ResetColor();
            string requestedGov = Console.ReadLine().Trim().ToLower();

            while (true)
            {
                if (gove.Contains(requestedGov) ||
                    requestedGov == "cairo" || requestedGov == "alexandria" ||
                    requestedGov == "portsaid" || requestedGov == "suez" ||
                    requestedGov == "damietta" || requestedGov == "dakahlia" ||
                    requestedGov == "sharqia" || requestedGov == "qalyubia" ||
                    requestedGov == "kafr el-sheikh" || requestedGov == "gharbia" ||
                    requestedGov == "monufia" || requestedGov == "beheira" ||
                    requestedGov == "ismailia" || requestedGov == "giza" ||
                    requestedGov == "beni suef" || requestedGov == "faiyum" ||
                    requestedGov == "minya" || requestedGov == "asyut" ||
                    requestedGov == "sohag" || requestedGov == "qena" ||
                    requestedGov == "aswan" || requestedGov == "luxor" ||
                    requestedGov == "red sea" || requestedGov == "new valley" ||
                    requestedGov == "matrouh" || requestedGov == "north sinai" ||
                    requestedGov == "south sinai" || requestedGov == "outside egypt")
                {
                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("❌ Invalid governorate. Please enter a valid governorate");
                    Console.ResetColor();
                    Console.Write("Governorate: ");
                    requestedGov = Console.ReadLine().Trim().ToLower();
                }
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nSearching for available blood...");
            Thread.Sleep(1500);

            bool bloodFound = false;
            const decimal bloodBagPrice = 300.00m;

            Console.WriteLine("\nAvailable Blood Donations:");
            Console.WriteLine("--------------------------");

            for (int i = 0; i < Donatorsname.Count; i++)
            {
                if (compatibleTypes.Contains(bloodtype[i]) &&
                    (gove[i].ToLower() == requestedGov.ToLower() || requestedGov == "any"))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"✔ Donor: {Donatorsname[i]}");
                    Console.WriteLine($"  Blood Type: {bloodtype[i]}");
                    Console.WriteLine($"  Governorate: {CultureInfo.CurrentCulture.TextInfo.ToTitleCase(gove[i])}");
                    Console.WriteLine($"  Age: {DonatorAge[i]}");
                    Console.WriteLine($"  Gender: {Gender[i]}");
                    Console.WriteLine($"  Price: ${bloodBagPrice}");
                    Console.WriteLine("--------------------------");
                    bloodFound = true;
                }
            }

            if (!bloodFound)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ No matching blood donations found in the requested governorate.");
                Console.WriteLine("We will notify you when matching blood becomes available.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\nWould you like to proceed with a request? (yes/no)");
                Console.ResetColor();
                string proceed = Console.ReadLine().ToLower();

                if (proceed == "yes" || proceed == "y")
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\nPlease contact our blood bank to complete your request.");
                    Console.WriteLine($"Price per blood bag: ${bloodBagPrice}");
                    Console.WriteLine("Thank you for using our service!");
                }
            }

            Console.ResetColor();
            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
            menu();
        }

        // Helper method to get compatible blood types
        List<string> GetCompatibleBloodTypes(string recipientType)
        {
            var compatibleTypes = new List<string>();

            switch (recipientType)
            {
                case "O-":
                    compatibleTypes.Add("O-");
                    break;
                case "O+":
                    compatibleTypes.AddRange(new[] { "O-", "O+" });
                    break;
                case "A-":
                    compatibleTypes.AddRange(new[] { "O-", "A-" });
                    break;
                case "A+":
                    compatibleTypes.AddRange(new[] { "O-", "O+", "A-", "A+" });
                    break;
                case "B-":
                    compatibleTypes.AddRange(new[] { "O-", "B-" });
                    break;
                case "B+":
                    compatibleTypes.AddRange(new[] { "O-", "O+", "B-", "B+" });
                    break;
                case "AB-":
                    compatibleTypes.AddRange(new[] { "O-", "A-", "B-", "AB-" });
                    break;
                case "AB+":
                    compatibleTypes.AddRange(new[] { "O-", "O+", "A-", "A+", "B-", "B+", "AB-", "AB+" });
                    break;
            }

            return compatibleTypes;
        }
    }
}
