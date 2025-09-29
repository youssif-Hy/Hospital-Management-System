//using System;
//using System.Collections.Generic;
//using System.Data.SqlClient;
//using System.Globalization;
//using System.Linq;
//using System.Runtime.InteropServices;
//using System.Text;
//using System.Threading;
//using System.Threading.Tasks;

//namespace Hospital_Management_System.Doctors
//{
//    internal class DoctorsSCE
//    {
//        public static bool isadmin = true;
//        static void Main()
//        {
//            DateTime.Today.ToString("");
//            Console.OutputEncoding = System.Text.Encoding.UTF8; // تعيين الترميز إلى UTF-8 لدعم الأحرف العربية
//            //------------------------------------------------------------ -
//            if (isadmin)
//            {
//                MainDOctorForAdmin(); // العودة إلى قائمة المسؤول
//            }
//            else
//            {
//                MainDOctor(); // العودة إلى القائمة الرئيسية
//            }
//            //-------------------------------------------------------------
//        }
//        public static string connectionString = "Host=aws-0-us-west-1.pooler.supabase.com;Port=6543;Username=postgres.cdppqxshskihiujapmtd;Password=My@dont-101'sOrg;Database=postgres;SSL Mode=Require;Trust Server Certificate=true";
//        // دالة لقراء الأطباء حسب التخصصات المختلفة
//        public static void ReadDoctors(string departmentValue, bool choice)
//        {
//            using (var conn = new NpgsqlConnection(connectionString))
//            {
//                conn.Open();
//                string QUERY;
//                try
//                {
//                    bool DepartExists = false;
//                    string checkQuery = @"SELECT 1 FROM ""Doctors"" WHERE ""Department"" = @department LIMIT 1;";
//                    using (var checkCmd = new NpgsqlCommand(checkQuery, conn))
//                    {
//                        checkCmd.Parameters.AddWithValue("@department", departmentValue);
//                        using (var reader = checkCmd.ExecuteReader())
//                        {
//                            ReaderTracker.Register(reader);
//                            DepartExists = reader.HasRows;
//                            if (DepartExists)
//                            {
//                                Console.ForegroundColor = ConsoleColor.Cyan;
//                                Console.WriteLine("✅ Department found ");
//                                Console.ResetColor(); Thread.Sleep(2000);
//                            }
//                            reader.Close();
//                            ReaderTracker.Unregister();
//                        }
//                    }
//                    if (!DepartExists)
//                    {
//                        Console.ForegroundColor = ConsoleColor.Red;
//                        Console.WriteLine("❌ Department not found"); Console.ResetColor(); return;
//                    }
//                    switch (choice)
//                    {
//                        case true:
//                            QUERY = $@"
//					SELECT 
//                      ""Doctors"".""Career_Rank"",
//					  ""Doctors"".""Doctor_ID"",
//					  ""Doctors"".""Doctor_Name"",
//					  ""Doctors"".""Doctor_Gender"",
//					  ""Doctors"".""Doctor_Age"",
//					  ""Doctors"".""Department"",
//					  ""Doctors"".""Career_Level"",
//					  ""Specialties"".""VisitPrice"",
//					  ""Doctors"".""Doctor_Phone"",
//					  ""Doctors"".""Doctor_Email"",
//					  ""Doctors"".""Doctor_Salary"",
//					  ""Doctors"".""Shift_Start"",
//					  ""Doctors"".""Shift_End""
//					FROM 
//					  ""Doctors""
//					LEFT JOIN ""Specialties""
//					  ON ""Doctors"".""Department"" = ""Specialties"".""Specialty""
//					WHERE 
//					  ""Doctors"".""Department"" ILIKE @Department || '%'
//					ORDER BY LEFT(""Career_Rank"", 1)";
//                            using (NpgsqlCommand command = new(QUERY, conn))
//                            {
//                                List<string[]> rows = new List<string[]>();
//                                string[] headers;
//                                command.Parameters.AddWithValue("@Department", departmentValue);
//                                using (var reader = command.ExecuteReader())
//                                {
//                                    ReaderTracker.Register(reader);
//                                    int fieldCount = reader.FieldCount;
//                                    headers = new string[fieldCount];
//                                    for (int i = 0; i < fieldCount; i++)
//                                    {
//                                        headers[i] = reader.GetName(i);
//                                    }
//                                    while (reader.Read())
//                                    {
//                                        string[] row = new string[fieldCount];
//                                        for (int i = 0; i < fieldCount; i++)
//                                        {
//                                            row[i] = reader[i]?.ToString() ?? "";
//                                        }
//                                        rows.Add(row);
//                                    }
//                                    reader.Close();
//                                    ReaderTracker.Unregister();
//                                }
//                                PrintFancyTable(rows, headers, 11, 12);
//                                Console.WriteLine($"📊 Rows returned: {rows.Count}");
//                            }
//                            break;
//                        case false:
//                            QUERY = $@"
//					SELECT 
//					  ""Doctors"".""Doctor_ID"",
//					  ""Doctors"".""Doctor_Name"",
//					  ""Doctors"".""Doctor_Gender"",
//					  ""Doctors"".""Doctor_Age"",
//					  ""Doctors"".""Department"",
//					  ""Doctors"".""Career_Level"",
//					  ""Specialties"".""VisitPrice"",
//					  ""Doctors"".""Doctor_Email"",
//					  ""Doctors"".""Shift_Start"",
//					  ""Doctors"".""Shift_End""
//					FROM 
//					  ""Doctors""
//					LEFT JOIN 
//					  ""Specialties"" ON ""Doctors"".""Department"" = ""Specialties"".""Specialty""
//					WHERE 
//					  ""Doctors"".""Department"" ILIKE @Department || '%'
//					ORDER BY LEFT(""Career_Rank"", 1)";
//                            using (NpgsqlCommand command = new(QUERY, conn))
//                            {
//                                List<string[]> rows = new List<string[]>();
//                                string[] headers;
//                                command.Parameters.AddWithValue("@Department", departmentValue);
//                                using (var reader = command.ExecuteReader())
//                                {
//                                    ReaderTracker.Register(reader);
//                                    int fieldCount = reader.FieldCount;
//                                    headers = new string[fieldCount];
//                                    for (int i = 0; i < fieldCount; i++)
//                                    {
//                                        headers[i] = reader.GetName(i);
//                                    }
//                                    while (reader.Read())
//                                    {
//                                        string[] row = new string[fieldCount];
//                                        for (int i = 0; i < fieldCount; i++)
//                                        {
//                                            row[i] = reader[i]?.ToString() ?? "";
//                                        }
//                                        rows.Add(row);
//                                    }
//                                    reader.Close();
//                                    ReaderTracker.Unregister();
//                                }
//                                PrintFancyTable(rows, headers, 8, 9);
//                            }
//                            break;
//                    }
//                    conn.Close();
//                }
//                catch (Exception ex)
//                {
//                    Console.ResetColor();
//                    Console.ForegroundColor = ConsoleColor.Red;
//                    Console.WriteLine("An error occurred while connecting to the database: " + ex.Message);
//                    Console.ResetColor();
//                }
//                conn.Close();
//            }
//        }
//        // دالة لعرض قائمة الأطباء حسب التخصصات المختلفة
//        static void PrintFancyTable(List<string[]> rows, string[] headers, int shiftStartIndex, int shiftEndIndex)
//        {
//            var modifiedHeaders = headers
//                .Where((_, idx) => idx != shiftEndIndex && idx != shiftStartIndex)
//                .ToList();
//            modifiedHeaders.Insert(shiftStartIndex, "Shift");

//            int columnCount = modifiedHeaders.Count;
//            int[] widths = new int[columnCount];
//            var mergedRows = new List<string[]>();
//            foreach (var row in rows)
//            {
//                var newRow = row
//                    .Where((_, idx) => idx != shiftEndIndex && idx != shiftStartIndex)
//                    .ToList();
//                newRow.Insert(shiftStartIndex, $"{row[shiftStartIndex]} → {row[shiftEndIndex]}");
//                mergedRows.Add(newRow.ToArray());
//            }

//            for (int i = 0; i < columnCount; i++)
//            {
//                widths[i] = modifiedHeaders[i].Length;
//                foreach (var row in mergedRows)
//                {
//                    if (i < row.Length && row[i].Length > widths[i])
//                        widths[i] = row[i].Length;
//                }
//            }
//            string top = "╔" + string.Join("╦", widths.Select(w => new string('═', w + 2))) + "╗";
//            string mid = "╠" + string.Join("╬", widths.Select(w => new string('═', w + 2))) + "╣";
//            string bottom = "╚" + string.Join("╩", widths.Select(w => new string('═', w + 2))) + "╝";

//            Console.WriteLine(top);
//            Console.Write("║");
//            for (int i = 0; i < columnCount; i++)
//                Console.Write(" " + modifiedHeaders[i].PadRight(widths[i]) + " ║");
//            Console.WriteLine();
//            Console.WriteLine(mid);

//            TimeSpan currentTime = DateTime.Now.TimeOfDay;
//            bool isNow = false;
//            for (int rowIndex = 0; rowIndex < rows.Count; rowIndex++)
//            {
//                string startStr = rows[rowIndex][shiftStartIndex];
//                string endStr = rows[rowIndex][shiftEndIndex];
//                if (TimeSpan.TryParse(startStr, out TimeSpan start) && TimeSpan.TryParse(endStr, out TimeSpan end))
//                {
//                    isNow = start <= end
//                       ? currentTime >= start && currentTime < end
//                       : currentTime >= start || currentTime < end;
//                }
//                Console.Write("║");
//                for (int i = 0; i < columnCount; i++)
//                {
//                    Console.ForegroundColor = isNow ? ConsoleColor.Green : ConsoleColor.Red;
//                    Console.Write(" " + mergedRows[rowIndex][i].PadRight(widths[i]));
//                    Console.ForegroundColor = ConsoleColor.White;
//                    Console.Write(" ║");
//                }
//                Console.ResetColor();
//                Console.WriteLine();
//            }

//            Console.WriteLine(bottom);
//        }
//        // دالة لإدخال طبيب جديد في قاعدة البيانات
//        public static void InsertDoctor(string Rank, string doctorName, string Id, string Age, string gender, int docPhone, string email, string Department, string CareerLevel, int Salary, string ShiftStart, string ShiftEnd)
//        {
//            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
//            {
//                connection.Open();
//                try
//                {
//                    int done;
//                    string query = @"
//					INSERT INTO ""Doctors"" 
//						( ""Career_Rank"" ,""Doctor_Name"", ""Doctor_ID"", ""Doctor_Gender"", ""Doctor_Age"", ""Doctor_Phone"", 
//						""Doctor_Email"", ""Career_Level"", ""Department"", ""Doctor_Salary"", 
//						""Shift_Start"", ""Shift_End"") 
//					VALUES 
//						(@Rank,@Doctor_Name, @Doctor_ID, @Doctor_Gender, @Doctor_Age, @Doctor_Phone, 
//						@Doctor_Email, @Career_Level, @Department, @Doctor_Salary, @Shift_Start, @Shift_End);";
//                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
//                    {
//                        command.Parameters.AddWithValue("@Rank", Rank);
//                        command.Parameters.AddWithValue("@Doctor_Name", doctorName);
//                        command.Parameters.AddWithValue("@Department", Department);
//                        command.Parameters.AddWithValue("@Career_Level", CareerLevel);
//                        command.Parameters.AddWithValue("@Doctor_Gender", gender);
//                        command.Parameters.AddWithValue("@Doctor_Age", Age);
//                        command.Parameters.AddWithValue("@Doctor_Phone", docPhone);
//                        command.Parameters.AddWithValue("@Doctor_Email", email);
//                        command.Parameters.AddWithValue("@Doctor_Salary", Salary);
//                        command.Parameters.AddWithValue("@Doctor_ID", Id);
//                        command.Parameters.AddWithValue("@Shift_Start", ShiftStart);
//                        command.Parameters.AddWithValue("@Shift_End", ShiftEnd);
//                        done = command.ExecuteNonQuery();
//                    }
//                    if (done > 0)
//                    {
//                        Console.WriteLine(" ✅  Doctor inserted successfully  ✅");
//                        Thread.Sleep(2000);
//                        Console.Clear();
//                    }
//                }
//                catch (Exception ex)
//                {
//                    Console.ResetColor();
//                    Console.ForegroundColor = ConsoleColor.Red;
//                    Console.WriteLine("An error occurred while inserting the doctor: " + ex.Message);
//                    Console.ResetColor(); Thread.Sleep(4000); Console.Clear();
//                }
//                connection.Close();
//            }

//        }

//        public static void InsertPatient()
//        {           // الخطوة 1: تعريف القاموس وقراءة القيم من المستخدم
//            var patientData = new Dictionary<string, object>();
//            var columnDefinitions = new Dictionary<string, Type>
//            {
//                { "Patient_Code", typeof(string) },
//                { "National_ID", typeof(string) },
//                { "Patient_Name", typeof(string) },
//                { "Patient_Age", typeof(int) },
//                { "Gender", typeof(string) },
//                { "Marital_Status", typeof(string) },
//                { "Patient_PhoneNumber", typeof(string) },
//                { "Patient_Email", typeof(string) },
//                { "BloodType", typeof(string) },
//                { "ChronicDiseases", typeof(string) },
//                { "Patient_Smoking", typeof(bool) },
//                { "Admission_Date", typeof(DateTime) },
//                { "Department_Name", typeof(string) },
//                { "Room_Number", typeof(int) },
//                { "Emergency_Contact_Name", typeof(string) },
//                { "Emergency_Contact_Phone", typeof(string) },
//                { "Emergency_Relationship", typeof(string) }
//            };

//            foreach (var entry in columnDefinitions)
//            {
//                string column = entry.Key;
//                Type type = entry.Value;
//                object value;

//                while (true)
//                {
//                    Console.Write($"أدخل قيمة {column}: ");
//                    string input = Console.ReadLine();

//                    if (type == typeof(int))
//                    {
//                        if (int.TryParse(input, out int parsed)) { value = parsed; break; }
//                        Console.WriteLine("⚠️ من فضلك أدخل عددًا صحيحًا.");
//                    }
//                    else if (type == typeof(bool))
//                    {
//                        if (input.Trim().ToLower() == "yes" || input.Trim().ToLower() == "y" || input.Trim().ToLower() == "true" || input.Trim().ToLower() == "1")
//                        {
//                            value = true; break;
//                        }
//                        else if (input.Trim().ToLower() == "no" || input.Trim().ToLower() == "n" || input.Trim().ToLower() == "false" || input.Trim().ToLower() == "0")
//                        {
//                            value = false; break;
//                        }
//                        else Console.WriteLine("⚠️ أدخل نعم/لا أو 1/0.");
//                    }
//                    else if (type == typeof(DateTime))
//                    {
//                        if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
//                        {
//                            value = date; break;
//                        }
//                        Console.WriteLine("⚠️ من فضلك أدخل التاريخ بصيغة yyyy-MM-dd (مثال: 2025-06-29).");
//                    }
//                    else
//                    {
//                        if (!string.IsNullOrWhiteSpace(input)) { value = input.Trim(); break; }
//                        Console.WriteLine("⚠️ لا يمكن ترك هذا الحقل فارغًا.");
//                    }
//                }

//                patientData[column] = value;
//            }


//            string columns = string.Join(", ", patientData.Keys);
//            string parameters = string.Join(", ", patientData.Keys).Insert(0, "@").Replace(", ", ", @");

//            string sql = $"INSERT INTO Patients ({columns}) VALUES ({parameters});";

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();
//                SqlCommand cmd = new SqlCommand(sql, conn);

//                foreach (var par in patientData)
//                {
//                    string parameterName = "@" + par.Key;
//                    cmd.Parameters.AddWithValue(parameterName, par.Value);
//                }

//                try
//                {
//                    int rows = cmd.ExecuteNonQuery();
//                    Console.WriteLine($"✅ The {rows} rows Inserted Successfully.");
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine("❌ An error occurred during insertion: " + ex.Message);
//                }
//                conn.Close();
//            }

//        }
//        // الواجهة الرئيسية لقائمة الأطباء
//        private static void MainDOctor()
//        {
//            // عرض قائمة الأطباء
//            Console.Clear();
//            WelcomeScreenForDoctorsSec();
//            Console.WriteLine("\n");
//            Console.SetCursorPosition(18, Console.CursorTop + 1);
//            Console.ForegroundColor = ConsoleColor.DarkGreen;
//            Console.WriteLine("Welcome to the Doctor section of the Hospital Management System (HMS)!\n");
//            Console.ForegroundColor = ConsoleColor.White;
//            Console.WriteLine("1. Show Doctors");
//            Console.WriteLine("2. Search Doctor");
//            Console.WriteLine("3. Return to Main Menu");
//            Console.ForegroundColor = ConsoleColor.DarkGray;
//            Console.Write("Please select an option (1-3):");
//            Console.ForegroundColor = ConsoleColor.White;
//            int option;
//            // التحقق من صحة الإدخال
//            string errorMessage = "Invalid option.prease any key to continue....";
//            while (true)
//            {
//                Console.SetCursorPosition(30, 16);
//                option = ValidateInput(Console.ReadLine(), 30, 16, 0, 17);
//                if (option > 3 || option < 0)
//                {
//                    Console.ForegroundColor = ConsoleColor.DarkRed;
//                    writeSlow(errorMessage, 20, 0, 17);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    spas(option.ToString(), 30, 16);
//                }
//                else
//                {
//                    spas(errorMessage, 0, 17);
//                    break;
//                }
//            }
//            // تنفيذ الخيار المحدد
//            switch (option)
//            {
//                case 1:
//                    // عرض قائمة الأطباء حسب التخصصات المختلفة
//                    Console.Clear();
//                    GetSpecialization(0, 12);
//                    int choice;
//                    string errorMessage1 = "Invalid option.prease any key to continue....";
//                    while (true)
//                    {
//                        Console.SetCursorPosition(38, 12);
//                        choice = ValidateInput(Console.ReadLine(), 38, 12, 0, 13);
//                        if (choice > 23 || choice < 0)
//                        {
//                            Console.ForegroundColor = ConsoleColor.DarkRed;
//                            writeSlow(errorMessage1, 20, 0, 13);
//                            Console.ForegroundColor = ConsoleColor.White;
//                            spas(choice.ToString(), 38, 12);
//                        }
//                        else
//                        {
//                            spas(errorMessage1, 0, 13);
//                            break;
//                        }
//                    }
//                    ShowDoctors(choice);
//                    break;
//                case 2:
//                    // البحث عن طبيب
//                    Console.Clear();
//                    GetSpecialization(0, 12);
//                    string errorMessage2 = "Invalid option.prease any key to continue....";
//                    int specializationChoice2;
//                    while (true)
//                    {
//                        Console.SetCursorPosition(38, 12);
//                        specializationChoice2 = ValidateInput(Console.ReadLine(), 38, 12, 0, 13);
//                        if (specializationChoice2 > 23 || specializationChoice2 < 0)
//                        {
//                            Console.ForegroundColor = ConsoleColor.DarkRed;
//                            writeSlow(errorMessage2, 20, 0, 13);
//                            Console.ForegroundColor = ConsoleColor.White;
//                            spas(specializationChoice2.ToString(), 38, 12);
//                        }
//                        else
//                        {
//                            spas(errorMessage2, 0, 13);
//                            break;
//                        }
//                    }
//                    SearchDoctor(specializationChoice2);
//                    break;
//                case 3:
//                    // العودة إلى القائمة الرئيسية
//                    Console.Clear();
//                    writeSlow("Returning to Main Menu...", 20, 0, 0);
//                    Console.ForegroundColor = ConsoleColor.DarkGray;
//                    writeSlow("Press any key to continue...", 20, 0, 1);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    Console.ReadKey();
//                    Console.Clear();
//                    //Show_MainMenu();
//                    break;
//            }
//        }
//        static void MainDOctorForAdmin()
//        {
//            // الواجهة الرئيسية لقائمة الأطباء
//            Console.Clear();
//            WelcomeScreenForDoctorsSec();
//            Console.WriteLine("\n");
//            Console.SetCursorPosition(18, Console.CursorTop + 1);
//            Console.ForegroundColor = ConsoleColor.DarkGreen;
//            Console.WriteLine("Welcome Admin to the Doctor section of the Hospital Management System (HMS)!\n");
//            Console.ForegroundColor = ConsoleColor.White;
//            Console.WriteLine("1. Show Doctors");
//            Console.WriteLine("2. Add Doctor");
//            Console.WriteLine("3. Search Doctor");
//            Console.WriteLine("4. Update Doctor");
//            Console.WriteLine("5. Delete Doctor");
//            Console.WriteLine("6. Return to Main Menu");
//            Console.ForegroundColor = ConsoleColor.DarkGray;
//            Console.Write("Please select an option (1-6): ");
//            Console.ForegroundColor = ConsoleColor.White;
//            int option;
//            // التحقق من صحة الإدخال
//            while (true)
//            {
//                Console.SetCursorPosition(30, 19);
//                string errorMessage = "Invalid option.prease any key to continue....";
//                option = ValidateInput(Console.ReadLine(), 30, 19, 0, 20);
//                if (option > 6 || option < 0)
//                {
//                    Console.ForegroundColor = ConsoleColor.DarkRed;
//                    writeSlow(errorMessage, 20, 0, 20);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    spas(option.ToString(), 30, 19);
//                }
//                else
//                {
//                    spas(errorMessage, 0, 20);
//                    break;
//                }
//            }
//            // تنفيذ الخيار المحدد
//            switch (option)
//            {
//                case 1:
//                    // عرض قائمة الأطباء حسب التخصصات المختلفة
//                    Console.Clear();
//                    Console.ForegroundColor = ConsoleColor.DarkGray;
//                    Console.WriteLine("choose a specialization to view doctors in that field.\n");
//                    Console.ForegroundColor = ConsoleColor.White;
//                    GetSpecialization(0, 14);
//                    int choice;
//                    while (true)
//                    {
//                        string errorMessage = "Invalid option.prease any key to continue....";
//                        Console.SetCursorPosition(38, 14);
//                        choice = ValidateInput(Console.ReadLine(), 38, 14, 0, 15);
//                        if (choice > 23 || choice < 0)
//                        {
//                            Console.ForegroundColor = ConsoleColor.DarkRed;
//                            writeSlow(errorMessage, 20, 0, 15);
//                            Console.ForegroundColor = ConsoleColor.White;
//                            spas(choice.ToString(), 38, 14);
//                        }
//                        else
//                        {
//                            spas(errorMessage, 0, 15);
//                            break;
//                        }
//                    }
//                    Console.Clear();
//                    ShowDoctors(choice);
//                    if (isadmin)
//                    {
//                        Console.ForegroundColor = ConsoleColor.DarkGray;
//                        writeSlow("Press any key to continue...", 20, 0, 1);
//                        Console.ForegroundColor = ConsoleColor.White;
//                        Console.ReadKey();
//                        Console.Clear();
//                        MainDOctorForAdmin(); // العودة إلى قائمة المسؤول
//                    }
//                    else
//                    {
//                        Console.ForegroundColor = ConsoleColor.DarkGray;
//                        writeSlow("Press any key to return to the main menu...", 20, 0, 1);
//                        Console.ForegroundColor = ConsoleColor.White;
//                        Console.ReadKey();
//                        Console.Clear();
//                        MainDOctor(); // العودة إلى القائمة الرئيسية للأطباء
//                    }
//                    break;
//                case 2:
//                    // إضافة طبيب جديد
//                    Console.Clear();
//                    GetSpecialization(0, 12);
//                    int specializationChoice = 0;
//                    while (true)
//                    {
//                        string errorMessage = "Invalid option.prease any key to continue....";
//                        Console.SetCursorPosition(38, 12);
//                        specializationChoice = ValidateInput(Console.ReadLine(), 38, 12, 0, 13);
//                        if (specializationChoice > 23 || specializationChoice < 0)
//                        {
//                            Console.ForegroundColor = ConsoleColor.DarkRed;
//                            writeSlow(errorMessage, 20, 0, 13);
//                            Console.ForegroundColor = ConsoleColor.White;
//                            spas(specializationChoice.ToString(), 38, 12);
//                        }
//                        else
//                        {
//                            spas(errorMessage, 0, 13);
//                            break;
//                        }
//                    }
//                    AddDoctorList(specialization(specializationChoice));
//                    Console.Clear();
//                    Console.ForegroundColor = ConsoleColor.DarkGray;
//                    writeSlow("Press any key to continue...", 20, 0, 1);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    Console.ReadKey();
//                    MainDOctorForAdmin(); // العودة إلى قائمة المسؤول
//                    break;
//                case 3:
//                    // البحث عن طبيب
//                    Console.Clear();
//                    GetSpecialization(0, 12);
//                    int specializationChoice2 = 0;
//                    while (true)
//                    {
//                        Console.SetCursorPosition(38, 12);
//                        string errorMessage = "Invalid option.prease any key to continue....";
//                        specializationChoice2 = ValidateInput(Console.ReadLine(), 38, 12, 0, 13);
//                        if (specializationChoice2 > 23 || specializationChoice2 < 0)
//                        {
//                            Console.ForegroundColor = ConsoleColor.DarkRed;
//                            writeSlow(errorMessage, 20, 0, 13);
//                            Console.ForegroundColor = ConsoleColor.White;
//                            spas(specializationChoice2.ToString(), 38, 12);
//                        }
//                        else
//                        {
//                            spas(errorMessage, 0, 12);
//                            break;
//                        }
//                    }
//                    SearchDoctor(specializationChoice2);
//                    break;
//                case 4:
//                    // تحديث بيانات طبيب
//                    Console.Clear();
//                    Console.ForegroundColor = ConsoleColor.DarkGreen;
//                    Console.WriteLine(CenterText("To update a doctor's information, please select the specialization of the doctor you want to update."));
//                    Console.ForegroundColor = ConsoleColor.White;
//                    GetSpecialization(0, 13);
//                    int specializationChoice3 = 0;
//                    while (true)
//                    {
//                        string errorMessage = "Invalid option.prease any key to continue....";
//                        Console.SetCursorPosition(38, 13);
//                        specializationChoice3 = ValidateInput(Console.ReadLine(), 38, 13, 0, 14);
//                        if (specializationChoice3 > 23 || specializationChoice3 < 0)
//                        {
//                            Console.ForegroundColor = ConsoleColor.DarkRed;
//                            writeSlow(errorMessage, 20, 0, 14);
//                            Console.ForegroundColor = ConsoleColor.White;
//                            spas(specializationChoice3.ToString(), 38, 13);
//                        }
//                        else
//                        {
//                            spas(errorMessage, 0, 14);
//                            break;
//                        }
//                    }
//                    UpdateDoctor(specializationChoice3);
//                    break;
//                case 5:
//                    // حذف طبيب
//                    Console.Clear();
//                    DeleteDoctor1();
//                    break;
//                case 6:
//                    // العودة إلى القائمة الرئيسية
//                    Console.Clear();
//                    writeSlow("Returning to Main Menu...", 20, 0, 1);
//                    Console.ReadKey();
//                    // سوف يتم اضافة دالة العودة إلى القائمة الرئيسية هنا
//                    //--------------------------------------------------
//                    //Show_MainMenu();
//                    //--------------------------------------------------
//                    Console.Clear();
//                    break;
//            }

//        }
//        // دالة لحذف طبيب حسب التخصص
//        static void DeleteDoctor1()
//        {
//            Console.Clear();
//            Console.ForegroundColor = ConsoleColor.White;
//            writeSlow("Enter id for Delete the Doctor : \n\n", 20, 0, 0);
//            Console.ForegroundColor = ConsoleColor.DarkGray;
//            writeSlow("Enter * to Return to Main Menu", 20, 0, 2);
//            Console.ForegroundColor = ConsoleColor.White;
//            Console.SetCursorPosition(32, 0);
//            string id = ValiDateIDForDoctor(Console.ReadLine(), 32, 0, 0, 3);
//            DeleteDoctor(id);
//        }
//        private static string ValiDateIDForDoctor(string id, int xaxis, int yaxis, int xaxis1, int yaxis1)
//        {
//            string title = "Invalid id , pless try again";
//            while (true)
//            {
//                if (((id.StartsWith("DR") && (char.IsDigit(id[2]) && char.IsDigit(id[3]) && char.IsDigit(id[4]) && char.IsDigit(id[5]) && char.IsDigit(id[6]))) || id == "*"))
//                {
//                    if (id == "*")
//                    {
//                        spas(title, xaxis1, yaxis1);
//                        MainDOctorForAdmin();
//                    }
//                    spas(title, xaxis1, yaxis1);
//                    return id;

//                }
//                else
//                {
//                    Console.ForegroundColor = ConsoleColor.DarkRed;
//                    Console.SetCursorPosition(xaxis1, yaxis1);
//                    writeSlow(title, 20, xaxis1, yaxis1);
//                    spas(id, xaxis, yaxis);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    Console.SetCursorPosition(xaxis, yaxis);
//                    id = Console.ReadLine();
//                }
//            }
//        }
//        public static void UpdateDoctorInfo(string newvalue, string DocCode, int choice, [Optional] string newRank, [Optional] string newStart, [Optional] string newEnd)
//        {
//            try
//            {
//                if (string.IsNullOrEmpty(newvalue))
//                {
//                    Console.ResetColor(); Console.ForegroundColor = ConsoleColor.Red;
//                    Console.WriteLine("Doctor code or ID cannot be empty."); Console.ResetColor(); Thread.Sleep(2000);
//                    return;
//                }
//                using (NpgsqlConnection connection = new(connectionString))
//                {
//                    string query;
//                    bool doctorExists = false;
//                    connection.Open();
//                    string checkQuery = @"SELECT 1 FROM ""Doctors"" WHERE ""Doctor_ID"" = @docId LIMIT 1;";
//                    using (var checkCmd = new NpgsqlCommand(checkQuery, connection))
//                    {
//                        checkCmd.Parameters.AddWithValue("@docId", DocCode);
//                        using (var reader = checkCmd.ExecuteReader())
//                        {
//                            ReaderTracker.Register(reader);
//                            doctorExists = reader.HasRows;
//                            if (doctorExists)
//                            {
//                                Console.ForegroundColor = ConsoleColor.Cyan;
//                                Console.WriteLine("✅ Doctor found with the provided ID.");
//                                Console.ResetColor(); Thread.Sleep(2000);
//                            }
//                            reader.Close();
//                            ReaderTracker.Unregister();
//                        }
//                    }
//                    using (NpgsqlCommand command = new())
//                    {

//                        command.Connection = connection;

//                        switch (choice)
//                        {
//                            case 1:
//                                query = @"UPDATE ""Doctors"" SET TRIM(LOWER(""Doctor_Name"")) = @name WHERE ""Doctor_ID"" = @docId;";
//                                break;
//                            case 2:
//                                query = @"UPDATE ""Doctors"" SET ""Department"" = @department WHERE ""Doctor_ID"" = @docId;";
//                                break;
//                            case 3:
//                                query = @"UPDATE ""Doctors"" SET ""Career_Level"" = @careerLevel , ""Career_Rank"" = @newRank WHERE ""Doctor_ID"" = @docId;";
//                                break;
//                            case 4:
//                                query = @"UPDATE ""Doctors"" SET TRIM(LOWER(""Doctor_Gender"")) = @gender WHERE ""Doctor_ID"" = @docId;";
//                                break;
//                            case 5:
//                                query = @"UPDATE ""Doctors"" SET ""Doctor_Age"" = @age WHERE ""Doctor_ID"" = @docId;";
//                                break;
//                            case 6:
//                                query = @"UPDATE ""Doctors"" SET ""Doctor_Phone"" = @phone WHERE ""Doctor_ID"" = @docId;";
//                                break;
//                            case 7:
//                                query = @"UPDATE ""Doctors"" SET TRIM(LOWER(""Doctor_Email"")) = @email WHERE ""Doctor_ID"" = @docId;";
//                                break;
//                            case 8:
//                                query = @"UPDATE ""Doctors"" SET ""Doctor_Salary"" = @salary WHERE ""Doctor_ID"" = @docId;";
//                                break;
//                            case 9:
//                                query = @"UPDATE ""Doctors"" SET ""Shift_Start"" = @newStart , ""Shift_End"" = @newEnd WHERE ""Doctor_ID"" = @oldDoctorCode;";
//                                break;
//                            default:
//                                Console.WriteLine("Invalid choice. Please select a valid option.");
//                                return;
//                        }

//                        if (choice == 1)
//                            command.Parameters.AddWithValue("@name", newvalue);
//                        else if (choice == 2)
//                            command.Parameters.AddWithValue("@department", newvalue);
//                        else if (choice == 3)
//                        {
//                            command.Parameters.AddWithValue("@careerLevel", newvalue);
//                            command.Parameters.AddWithValue("@newRank", newRank);
//                        }
//                        else if (choice == 4)
//                            command.Parameters.AddWithValue("@gender", newvalue);
//                        else if (choice == 5)
//                            command.Parameters.AddWithValue("@age", newvalue);
//                        else if (choice == 6)
//                            command.Parameters.AddWithValue("@phone", newvalue);
//                        else if (choice == 7)
//                            command.Parameters.AddWithValue("@email", newvalue);
//                        else if (choice == 8)
//                            command.Parameters.AddWithValue("@salary", newvalue);
//                        else if (choice == 9)
//                        {
//                            command.Parameters.AddWithValue("@newStart", newStart);
//                            command.Parameters.AddWithValue("@newEnd", newEnd);
//                        }
//                        else
//                            throw new ArgumentException("Invalid choice. Please select a valid option.");

//                        command.Parameters.AddWithValue("@docId", DocCode);
//                        command.CommandText = query;
//                        int affected = command.ExecuteNonQuery();

//                        if (affected > 0)
//                        {
//                            Console.Clear(); Console.ForegroundColor = ConsoleColor.Green;
//                            Console.WriteLine("✅ Doctor updated.");
//                        }
//                        else
//                        {
//                            Console.Clear(); Console.ForegroundColor = ConsoleColor.Red;
//                            Console.WriteLine("❌ No doctor matched.");
//                        }
//                        Console.ResetColor(); Thread.Sleep(2000); Console.Clear();
//                    }
//                    connection.Close();
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.ResetColor();
//                Console.ForegroundColor = ConsoleColor.Red;
//                Console.WriteLine("An error occurred while updating the doctor's information");
//                Console.WriteLine($"RunTimeError: {ex.Message}");
//                Console.ResetColor(); Thread.Sleep(2000);
//            }
//        }
//        public static void SearchDoctors(string depart, string part, int choice, bool Choice1)
//        {
//            string query = string.Empty;
//            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
//            {
//                connection.Open();
//                bool DepartExists = false;
//                string checkQuery = @"SELECT 1 FROM ""Doctors"" WHERE ""Department"" = @department LIMIT 1;";
//                using (var checkCmd = new NpgsqlCommand(checkQuery, connection))
//                {
//                    checkCmd.Parameters.AddWithValue("@department", depart);
//                    using (var reader = checkCmd.ExecuteReader())
//                    {
//                        ReaderTracker.Register(reader);
//                        DepartExists = reader.HasRows;
//                        reader.Close();
//                        ReaderTracker.Unregister();
//                    }
//                }
//                if (DepartExists)
//                {
//                    if (!Choice1)
//                    {
//                        if (choice == 1)
//                            query = @"SELECT 
//				  ""Doctor_ID"",
//				  ""Doctor_Name"",
//				  ""Doctor_Gender"",
//				  ""Doctor_Age"",
//				  ""Department"",
//				  ""Career_Level"",
//				  ""Doctor_Email"",
//				  ""Doctor_Phone"",
//				  ""Shift_Start"",
//				  ""Shift_End""
//				FROM 
//				  ""Doctors""
//				WHERE 
//				  ""Department"" = @depart
//				  AND ""Doctor_Name"" ILIKE @part || '%'
//				ORDER BY LEFT(""Career_Rank"", 1);";
//                        else if (choice == 2)
//                            query = @"SELECT 
//				  ""Doctor_ID"",
//				  ""Doctor_Name"",
//				  ""Doctor_Gender"",
//				  ""Doctor_Age"",
//				  ""Department"",
//				  ""Career_Level"",
//				  ""Doctor_Email"",
//				  ""Doctor_Phone"",
//				  ""Shift_Start"",
//				  ""Shift_End""
//				FROM 
//				  ""Doctors""
//				WHERE 
//				  ""Department"" = @depart
//				  AND ""Doctor_ID"" ILIKE @part || '%'
//				ORDER BY LEFT(""Career_Rank"", 1);";

//                        using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
//                        {
//                            command.Parameters.AddWithValue("@part", part);
//                            command.Parameters.AddWithValue("@depart", depart);
//                            List<string[]> rows = new List<string[]>();
//                            string[] headers;
//                            var reader = command.ExecuteReader();
//                            ReaderTracker.Register(reader);
//                            int fieldCount = reader.FieldCount;
//                            headers = new string[fieldCount];
//                            for (int i = 0; i < fieldCount; i++)
//                            {
//                                headers[i] = reader.GetName(i);
//                            }
//                            while (reader.Read())
//                            {
//                                string[] row = new string[fieldCount];
//                                for (int i = 0; i < fieldCount; i++)
//                                {
//                                    row[i] = reader[i]?.ToString() ?? "";
//                                }
//                                rows.Add(row);
//                            }
//                            reader.Close();
//                            ReaderTracker.Unregister();
//                            PrintFancyTable(rows, headers, 8, 9);
//                        }
//                        connection.Close();
//                    }
//                    else
//                    {
//                        if (choice == 1)
//                            query = @"SELECT *
//				FROM 
//				  ""Doctors""
//				WHERE 
//				  ""Department"" = @depart
//				  AND ""Doctor_Name"" ILIKE @part || '%'
//				ORDER BY LEFT(""Career_Rank"", 1);";
//                        else if (choice == 2)
//                            query = @"SELECT *
//				FROM 
//				  ""Doctors""
//				WHERE 
//				  ""Department"" = @depart
//				  AND ""Doctor_ID"" ILIKE @part || '%'
//				ORDER BY LEFT(""Career_Rank"", 1);";
//                        using (NpgsqlCommand command2 = new NpgsqlCommand(query, connection))
//                        {
//                            command2.Parameters.AddWithValue("@part", part);
//                            command2.Parameters.AddWithValue("@depart", depart);
//                            List<string[]> rows = new List<string[]>();
//                            string[] headers;
//                            var reader = command2.ExecuteReader();
//                            ReaderTracker.Register(reader);
//                            int fieldCount = reader.FieldCount;
//                            headers = new string[fieldCount];
//                            for (int i = 0; i < fieldCount; i++)
//                            {
//                                headers[i] = reader.GetName(i);
//                            }
//                            while (reader.Read())
//                            {
//                                string[] row = new string[fieldCount];
//                                for (int i = 0; i < fieldCount; i++)
//                                {
//                                    row[i] = reader[i]?.ToString() ?? "";
//                                }
//                                rows.Add(row);
//                            }
//                            reader.Close();
//                            ReaderTracker.Unregister();
//                            PrintFancyTable(rows, headers, 10, 11);
//                        }
//                        connection.Close();
//                    }
//                }
//                else
//                {
//                    Console.ForegroundColor = ConsoleColor.Red;
//                    Console.WriteLine("❌ Department not found ");
//                    Console.ResetColor(); Thread.Sleep(2000);
//                }
//            }
//        }
//        // دالة تحديث بيانات طبيب حسب التخصص
//        static void UpdateDoctor(int ListNumber)
//        {
//            Console.Clear();
//            Console.ForegroundColor = ConsoleColor.DarkGray;
//            Console.Write("Enter id for Update Doctor Date the Doctor : \n\n");
//            Console.ForegroundColor = ConsoleColor.DarkGray;
//            Console.WriteLine("Enter * to Return to Main Menu");
//            Console.ForegroundColor = ConsoleColor.White;
//            Console.SetCursorPosition(44, 0);
//            string id = ValiDateIDForDoctor(Console.ReadLine(), 44, 0, 0, 3);
//            Console.Clear();
//            Console.ForegroundColor = ConsoleColor.White;
//            Console.WriteLine("1. Update Name");
//            Console.WriteLine("2. Update Department");
//            Console.WriteLine("3. Update Career Level");
//            Console.WriteLine("4. Update Gender");
//            Console.WriteLine("5. Update Age");
//            Console.WriteLine("6. Update Phone");
//            Console.WriteLine("7. Update Email");
//            Console.WriteLine("8. Update Doctor Salary");
//            Console.WriteLine("9. Update shift Time");
//            Console.WriteLine("10.Return to Main Menu");
//            Console.ForegroundColor = ConsoleColor.DarkGray;
//            Console.Write("Select the data you want to update:");
//            Console.ForegroundColor = ConsoleColor.White;
//            Console.SetCursorPosition(35, 10);
//            int updateOption = ValidateInput(Console.ReadLine(), 35, 10, 0, 11);
//            while (updateOption < 1 || updateOption > 10)
//            {
//                Console.ForegroundColor = ConsoleColor.DarkRed;
//                writeSlow("Invalid option,", 20, 0, 11);
//                writeSlow("Please select a valid option ", 20, 16, 11);
//                Console.ForegroundColor = ConsoleColor.White;
//                updateOption = ValidateInput(Console.ReadLine(), 39, 10, 0, 11);
//            }
//            string dateupdate = "";
//            string dateupdate1 = "";
//            switch (updateOption)
//            {
//                case 1:
//                    Console.Clear();
//                    Console.ForegroundColor = ConsoleColor.DarkGray;
//                    writeSlow("Enter new name: ", 20, 0, 0);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    dateupdate = ValiDateNameForDoctors(Console.ReadLine(), 17, 0, 0, 1);
//                    UpdateDoctorInfo(dateupdate, id, updateOption);
//                    break;
//                case 2:
//                    Console.Clear();
//                    Console.ForegroundColor = ConsoleColor.DarkGray;
//                    writeSlow("Enter new Department: ", 20, 0, 0);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    dateupdate = ValiDatephoneNumberForDoctors(Console.ReadLine(), 24, 0, 0, 1);
//                    UpdateDoctorInfo(dateupdate, id, updateOption);
//                    break;
//                case 3:
//                    Console.Clear();
//                    Console.ForegroundColor = ConsoleColor.DarkGray;
//                    writeSlow("Enter new Career Level:", 20, 0, 0);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    dateupdate = ValiDateCareerLevelForDoctors(Console.ReadLine(), 17, 0, 0, 1);
//                    dateupdate1 = GetCareerLevelRank(dateupdate);
//                    UpdateDoctorInfo(dateupdate, id, updateOption, newRank: dateupdate1);
//                    break;
//                case 4:
//                    Console.Clear();
//                    Console.ForegroundColor = ConsoleColor.DarkGray;
//                    writeSlow("Enter new Gender: ", 20, 0, 0);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    dateupdate = ValiDateCareerLevelForDoctors(Console.ReadLine(), 24, 0, 0, 1);
//                    UpdateDoctorInfo(dateupdate, id, updateOption);
//                    break;
//                case 5:
//                    Console.Clear();
//                    Console.ForegroundColor = ConsoleColor.DarkGray;
//                    writeSlow("Enter new Age: ", 20, 0, 0);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    dateupdate = Convert.ToString(ValidateInput(Console.ReadLine(), 27, 0, 0, 1));
//                    UpdateDoctorInfo(dateupdate, id, updateOption);
//                    break;
//                case 6:
//                    Console.Clear();
//                    Console.ForegroundColor = ConsoleColor.DarkGray;
//                    writeSlow("Enter new Phone: ", 20, 0, 0);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    dateupdate = ValiDatephoneNumberForDoctors(Console.ReadLine(), 27, 0, 0, 1);
//                    UpdateDoctorInfo(dateupdate, id, updateOption);
//                    break;
//                case 7:
//                    Console.Clear();
//                    Console.ForegroundColor = ConsoleColor.DarkGray;
//                    writeSlow("Enter new Doctor Email: ", 20, 0, 0);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    dateupdate = ValidateEmailForDoctors(Console.ReadLine(), 25, 0, 0, 1);
//                    break;
//                case 8:
//                    Console.Clear();
//                    Console.ForegroundColor = ConsoleColor.DarkGray;
//                    writeSlow("Enter new Doctor salary: ", 20, 0, 0);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    dateupdate = Convert.ToString(ValidateInput(Console.ReadLine(), 25, 0, 0, 1));
//                    UpdateDoctorInfo(dateupdate, id, updateOption);
//                    break;
//                case 9:
//                    Console.Clear();
//                    Console.ForegroundColor = ConsoleColor.DarkGray;
//                    writeSlow("Enter new work start time: ", 20, 0, 0);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    dateupdate = ValiDateWorkStartTimeForDoctors(Console.ReadLine(), 25, 0, 0, 3);
//                    Console.ForegroundColor = ConsoleColor.DarkGray;
//                    writeSlow("Enter new work end time: ", 20, 0, 1);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    dateupdate1 = ValiDateWorkEndTimeForDoctors(Console.ReadLine(), 25, 1, 0, 3);
//                    UpdateDoctorInfo(dateupdate, id, updateOption, newStart: dateupdate, newEnd: dateupdate1);
//                    break;
//                default:
//                    Console.ForegroundColor = ConsoleColor.DarkGray;
//                    Console.WriteLine("Returning to Main Menu...");
//                    Console.ForegroundColor = ConsoleColor.White;
//                    Console.ReadKey();
//                    MainDOctorForAdmin(); // العودة إلى قائمة المسؤول
//                    break;
//            }
//            // تحديث بيانات الطبيب في قاعدة البيانات
//            if (isadmin)
//            {
//                Console.ForegroundColor = ConsoleColor.DarkGray;
//                writeSlow("Press any key to continue...", 20, 0, 1);
//                Console.ForegroundColor = ConsoleColor.White;
//                Console.ReadKey();
//                MainDOctorForAdmin(); // العودة إلى قائمة المسؤول
//            }
//            else
//            {
//                Console.ForegroundColor = ConsoleColor.DarkGray;
//                writeSlow("Press any key to return to the main menu...", 20, 0, 1);
//                Console.ForegroundColor = ConsoleColor.White;
//                Console.ReadKey();
//                MainDOctor(); // العودة إلى القائمة الرئيسية للأطباء
//            }
//        }
//        // دالة للبحث عن طبيب حسب التخصص
//        static void SearchDoctor(int ListNumber)
//        {
//            Console.Clear();
//            Console.ForegroundColor = ConsoleColor.White;
//            Console.WriteLine("1. Search by Name");
//            Console.WriteLine("2. Search by ID");
//            Console.WriteLine("0. Return to Main Menu");
//            Console.ForegroundColor = ConsoleColor.DarkGray;
//            Console.Write("Please select an option (1-2) or 0 to return to the main menu:");
//            int option;
//            while (true)
//            {
//                string errorMessage = "Invalid option. Please select a valid option (1-2) or 0 to return to the main menu.";
//                Console.ForegroundColor = ConsoleColor.White;
//                option = ValidateInput(Console.ReadLine(), 62, 3, 0, 5);
//                if (option < 0 || option > 2)
//                {
//                    Console.ForegroundColor = ConsoleColor.DarkRed;
//                    writeSlow(errorMessage, 20, 0, 5);
//                    Console.ForegroundColor = ConsoleColor.White;
//                }
//                else
//                {
//                    spas(errorMessage, 0, 5);
//                    break;
//                }
//            }
//            string departmentValue = specialization(ListNumber);
//            if (option == 0)
//            {
//                Console.ForegroundColor = ConsoleColor.DarkGray;
//                writeSlow("Returning to Main Menu...", 20, 0, 0);
//                Console.ForegroundColor = ConsoleColor.White;
//                Console.ReadKey();
//                //-------------------------------------------------------------
//                if (isadmin)
//                {
//                    MainDOctorForAdmin();
//                }
//                else
//                {
//                    MainDOctor(); // العودة إلى القائمة الرئيسية
//                }
//                //-------------------------------------------------------------
//            }
//            else if (option == 1)
//            {
//                Console.Clear();
//                Console.ForegroundColor = ConsoleColor.DarkGray;
//                Console.Write($"Enter any part of name of the doctor you want to search for in the {departmentValue} department:\n");
//                Console.ForegroundColor = ConsoleColor.Cyan;
//                Console.WriteLine("Enter * to return to the main menu.");
//                Console.ForegroundColor = ConsoleColor.White;
//                Console.SetCursorPosition(82, 0);
//                string part = Console.ReadLine();
//                if (part == "*")
//                {
//                    //-------------------------------------------------------------
//                    if (isadmin)
//                    {
//                        MainDOctorForAdmin();
//                    }
//                    else
//                    {
//                        MainDOctor(); // العودة إلى القائمة الرئيسية
//                    }
//                    //-------------------------------------------------------------
//                }
//                Console.Clear();
//                SearchDoctors(departmentValue, part, 1, isadmin);
//                Console.WriteLine("Press any key to return to the main menu...");
//                Console.ReadKey();
//            }
//            else if (option == 2)
//            {
//                Console.Clear();
//                Console.ForegroundColor = ConsoleColor.DarkGray;
//                Console.WriteLine($"Enter any part of ID of the doctor you want to search for in the {departmentValue} department:");
//                Console.ForegroundColor = ConsoleColor.Cyan;
//                Console.WriteLine("Enter * to return to the main menu.");
//                Console.ForegroundColor = ConsoleColor.White;
//                Console.SetCursorPosition(80, 0);
//                string part = Console.ReadLine();
//                if (part == "*")
//                {
//                    //-------------------------------------------------------------
//                    if (isadmin)
//                    {
//                        MainDOctorForAdmin();
//                    }
//                    else
//                    {
//                        MainDOctor(); // العودة إلى القائمة الرئيسية
//                    }
//                    //-------------------------------------------------------------
//                }
//                Console.Clear();
//                SearchDoctors(departmentValue, part, 2, isadmin);
//                Console.WriteLine("Press any key to return to the main menu...");
//                Console.ReadKey();
//            }
//            // -------------------------------------------------------------
//            if (isadmin)
//            {
//                MainDOctorForAdmin(); // العودة إلى قائمة المسؤول
//            }
//            else
//            {
//                MainDOctor(); // العودة إلى القائمة الرئيسية
//            }
//            //-------------------------------------------------------------
//        }
//        // دالة لإضافة طبيب جديد
//        static string specialization(int ListNumber)
//        {
//            string specialization1 = ListNumber switch
//            {
//                1 => ("Internal Medicine"),
//                2 => ("Pediatrics"),
//                3 => ("Emergency Medicine"),
//                4 => ("General Surgery"),
//                5 => ("Orthopedic Surgery"),
//                6 => ("Obstetrics and Gynecology"),
//                7 => ("Cardiology"),
//                8 => ("Dermatology"),
//                9 => ("Neurology"),
//                10 => ("Psychiatry"),
//                11 => ("Radiology"),
//                12 => ("Urology"),
//                13 => ("Ophthalmology"),
//                14 => ("ENT"),
//                15 => ("Endocrinology"),
//                16 => ("Gastroenterology"),
//                17 => ("Nephrology"),
//                18 => ("Hematology"),
//                19 => ("Oncology"),
//                20 => ("Pulmonology"),
//                21 => ("Anesthesiology"),
//                22 => ("Geriatrics"),
//                23 => ("Addiction Medicine"),
//                _ => "",
//            };
//            return specialization1;

//        }
//        // دالة لإضافة طبيب إلى قائمة الأطباء
//        static void AddDoctorList(string specialization1)
//        {
//            string Name;
//            string specialization = specialization1;
//            string Age;
//            int PhoneNumber;
//            string Email;
//            string careerLevel;
//            string WorkStartTime;
//            string WorkEndTime;
//            int Salary = 0;
//            string gender;
//            string ID = GenerateDoctorID();
//            Console.Clear();
//            Console.ForegroundColor = ConsoleColor.Cyan;
//            Console.WriteLine(CenterText("+==============================================================================+"));
//            Console.WriteLine(CenterText(" |                             🩺  ADD NEW DOCTOR                               |"));
//            Console.WriteLine(CenterText("+==============================================================================+"));
//            Console.WriteLine(CenterText("| ➤ Name             :                                                         |"));
//            Console.WriteLine(CenterText("| ➤ Specialization   :                                                         |"));
//            Console.WriteLine(CenterText("| ➤ Age              :                                                         |"));
//            Console.WriteLine(CenterText("| ➤ Phone Number     :                                                         |"));
//            Console.WriteLine(CenterText("| ➤ Email            :                                                         |"));
//            Console.WriteLine(CenterText("| ➤ Career Level     :                                                         |"));
//            Console.WriteLine(CenterText("| ➤ Work Start Time  :                                                         |"));
//            Console.WriteLine(CenterText("| ➤ Work End Time    :                                                         |"));
//            Console.WriteLine(CenterText("| ➤ Salary           :                                                         |"));
//            Console.WriteLine(CenterText("| ➤ Gender           :                                                         |"));
//            Console.WriteLine(CenterText("| ➤ this doctor id is:                                                         |"));
//            Console.WriteLine(CenterText("+==============================================================================+"));
//            Console.WriteLine(CenterText("|         [ Please enter the required information above ]                      |"));
//            Console.WriteLine(CenterText("|         [ Press ENTER after each input to continue ]                         |"));
//            Console.WriteLine(CenterText("+==============================================================================+"));
//            Console.ForegroundColor = ConsoleColor.White;
//            Console.SetCursorPosition(42, 3);
//            Name = ValiDateNameForDoctors(Console.ReadLine(), 42, 3, 0, 19);
//            Console.SetCursorPosition(42, 4);
//            Console.WriteLine(specialization);
//            Console.SetCursorPosition(42, 5);
//            Age = Convert.ToString(ValidateInput(Console.ReadLine(), 42, 5, 0, 19));
//            Console.SetCursorPosition(42, 6);
//            PhoneNumber = Convert.ToInt32(ValiDatephoneNumberForDoctors(Console.ReadLine(), 42, 6, 0, 19));
//            Console.SetCursorPosition(42, 7);
//            Email = ValidateEmailForDoctors(Console.ReadLine(), 42, 7, 0, 19);
//            Console.SetCursorPosition(42, 8);
//            careerLevel = ValiDateCareerLevelForDoctors(Console.ReadLine(), 42, 8, 0, 19);
//            Console.SetCursorPosition(42, 9);
//            WorkStartTime = ValiDateWorkStartTimeForDoctors(Console.ReadLine(), 42, 9, 0, 19);
//            Console.SetCursorPosition(42, 10);
//            WorkEndTime = ValiDateWorkEndTimeForDoctors(Console.ReadLine(), 42, 10, 0, 19);
//            Console.SetCursorPosition(42, 11);
//            Console.Write(Salary);
//            Console.SetCursorPosition(42, 12);
//            gender = ValidateGenderForDoctors(Console.ReadLine(), 42, 12, 0, 19);
//            Console.SetCursorPosition(42, 13);
//            Console.WriteLine(ID);
//            string Rank = GetCareerLevelRank(careerLevel);
//            InsertDoctor(Rank, Name, ID, Age, gender, PhoneNumber, Email, specialization, careerLevel, Salary, WorkStartTime, WorkEndTime);
//            Console.Clear();
//            Console.ForegroundColor = ConsoleColor.White;
//            MainDOctorForAdmin();
//        }

//        private static string ValidateGenderForDoctors(string gender, int xaxis, int yaxis, int xaxis1, int yaxis1)
//        {
//            string title = "invalid gnder, Please enter a valid gender (Male,female) ,try again. ";
//            while (true)
//            {

//                gender = gender.Trim().ToLower();
//                if (gender == "male" || gender == "female")
//                {
//                    spas(title, xaxis1, yaxis1);
//                    return gender.ToUpper();

//                }
//                else
//                {
//                    Console.ForegroundColor = ConsoleColor.DarkRed;
//                    Console.SetCursorPosition(xaxis1, yaxis1);
//                    Console.Write(title);
//                    spas(gender, xaxis, yaxis);
//                    Console.ForegroundColor = ConsoleColor.White;
//                    Console.SetCursorPosition(xaxis, yaxis);
//                    gender = Console.ReadLine();
//                }
//            }

//        }
       
//        // دالة للحصول على ترتيب مستوى المهنة
//        static string GetCareerLevelRank(string careerLevel)
//        {
//            switch (careerLevel.ToLower())
//            {
//                case "Hospital Director":
//                    return "A";
//                case "Head of Department":
//                    return "B";
//                case "Consultant":
//                    return "C";
//                case "Specialist":
//                    return "D";
//                case "Registrar":
//                case "Specialist-in-Training":
//                    return "E";
//                case "Resident Doctor":
//                    return "F";
//                case "Intern Doctor":
//                    return "G";
//                default:
//                    return "H"; // مستوى غير معروف
//            }
//        }
//        // دالة لتوليد معرف فريد للطبيب
//        static string GenerateDoctorID()
//        {
//            Random random = new Random();
//            int numberPart = random.Next(10000, 99999); // 5 أرقام
//            return "DR" + numberPart.ToString();
//        }
//        // دالة لعرض قائمة التخصصات المختلفة
//        static void GetSpecialization(int xaise, int yaise)
//        {
//            Console.ForegroundColor = ConsoleColor.Cyan;
//            Console.WriteLine("+-----+---------------------------+---------------------------+------------------------------+\r\n| No. | Department                | Department                | Department                   |\r\n+-----+---------------------------+---------------------------+------------------------------+\r\n|  1  | Internal Medicine         |  9. Neurology             | 17. Nephrology               |\r\n|  2  | Pediatrics                | 10. Psychiatry            | 18. Hematology               |\r\n|  3  | Emergency Medicine        | 11. Radiology             | 19. Oncology                 |\r\n|  4  | General Surgery           | 12. Urology               | 20. Pulmonology              |\r\n|  5  | Orthopedic Surgery        | 13. Ophthalmology         | 21. Anesthesiology           |\r\n|  6  | Obstetrics And Gynecology | 14. ENT                   | 22. Geriatrics               |\r\n|  7  | Cardiology                | 15. Endocrinology         | 23. Addiction Medicine       |\r\n|  8  | Dermatology               | 16. Gastroenterology      |                              |\r\n+-----+---------------------------+---------------------------+------------------------------+");
//            Console.ForegroundColor = ConsoleColor.DarkGray;
//            writeSlow("Please select a specialization (1-23):", 20, xaise, yaise);
//            Console.ForegroundColor = ConsoleColor.White;
//        }
//        // دالة لعرض قائمة الأطباء حسب التخصصات المختلفة
//        static void ShowDoctors(int ListNumber)
//        {
//            Console.Clear();
//            switch (ListNumber)
//            {
//                case 1:
//                    ReadDoctors("Internal Medicine", isadmin);
//                    break;
//                case 2:
//                    ReadDoctors("Pediatrics", isadmin);
//                    break;
//                case 3:
//                    ReadDoctors("Emergency Medicine", isadmin);
//                    break;
//                case 4:
//                    ReadDoctors("General Surgery", isadmin);
//                    break;
//                case 5:
//                    ReadDoctors("Orthopedic Surgery", isadmin);
//                    break;
//                case 6:
//                    ReadDoctors("Obstetrics And Gynecology", isadmin);
//                    break;
//                case 7:
//                    ReadDoctors("Cardiology", isadmin);
//                    break;
//                case 8:
//                    ReadDoctors("Dermatology", isadmin);
//                    break;
//                case 9:
//                    ReadDoctors("Neurology", isadmin);
//                    break;
//                case 10:
//                    ReadDoctors("Psychiatry", isadmin);
//                    break;
//                case 11:
//                    ReadDoctors("Radiology", isadmin);
//                    break;
//                case 12:
//                    ReadDoctors("Urology", isadmin);
//                    break;
//                case 13:
//                    ReadDoctors("Ophthalmology", isadmin);
//                    break;
//                case 14:
//                    ReadDoctors("ENT", isadmin);
//                    break;
//                case 15:
//                    ReadDoctors("Endocrinology", isadmin);
//                    break;
//                case 16:
//                    ReadDoctors("Gastroenterology", isadmin);
//                    break;
//                case 17:
//                    ReadDoctors("Nephrology", isadmin);
//                    break;
//                case 18:
//                    ReadDoctors("Hematology", isadmin);
//                    break;
//                case 19:
//                    ReadDoctors("Oncology", isadmin);
//                    break;
//                case 20:
//                    ReadDoctors("Pulmonology", isadmin);
//                    break;
//                case 21:
//                    ReadDoctors("Anesthesiology", isadmin);
//                    break;
//                case 22:
//                    ReadDoctors("Geriatrics", isadmin);
//                    break;
//                case 23:
//                    ReadDoctors("Addiction Medicine", isadmin);
//                    break;
//            }
//            Console.Write("Press anykey to return to the back menu...");
//            Console.ReadKey();
//            Console.Clear();
//            if (isadmin)
//            {
//                MainDOctorForAdmin();
//            }
//            else
//            {
//                MainDOctor();
//            }
//        }
//        // دالة لعرض شاشة الترحيب
//        static void WelcomeScreenForDoctorsSec()
//        {
//            Console.ForegroundColor = ConsoleColor.DarkBlue;
//            Console.WriteLine("\n\n");
//            int startLeft = 15;
//            int startTop = Console.CursorTop;
//            string[] Doctor_Welcome =
//            {
//                "██████╗░░█████╗░░█████╗░████████╗░█████╗░██████╗░░██████╗   ░██████╗███████╗░█████╗░",
//                "██╔══██╗██╔══██╗██╔══██╗╚══██╔══╝██╔══██╗██╔══██╗██╔════╝   ██╔════╝██╔════╝██╔══██╗",
//                "██║░░██║██║░░██║██║░░╚═╝░░░██║░░░██║░░██║██████╔╝╚█████╗░   ╚█████╗░█████╗░░██║░░╚═╝",
//                "██║░░██║██║░░██║██║░░██╗░░░██║░░░██║░░██║██╔══██╗░╚═══██╗   ░╚═══██╗██╔══╝░░██║░░██╗",
//                "██████╔╝╚█████╔╝╚█████╔╝░░░██║░░░╚█████╔╝██║░░██║██████╔╝   ██████╔╝███████╗╚█████╔╝",
//                "╚═════╝░░╚════╝░░╚════╝░░░░╚═╝░░░░╚════╝░╚═╝░░╚═╝╚═════╝░   ╚═════╝░╚══════╝░╚════╝░"

//            };
//            for (int i = 0; i < Doctor_Welcome.Length; i++)
//            {
//                Console.SetCursorPosition(startLeft, startTop + i);
//                foreach (char c in Doctor_Welcome[i])
//                {
//                    Console.Write(c);
//                    Thread.Sleep(5);
//                }
//            }
//            Thread.Sleep(150);
//            Console.ForegroundColor = ConsoleColor.White;
//        }
        
       
//        static void DeleteDoctor(string Doctor_ID)
//        {
//            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
//            {
//                if (string.IsNullOrEmpty(Doctor_ID))
//                {
//                    Console.ResetColor(); Console.ForegroundColor = ConsoleColor.Red;
//                    Console.WriteLine("Doctor code or ID cannot be empty."); Console.ResetColor();
//                    return;
//                }
//                if (!Checking(2, Doctor_ID))
//                {
//                    Console.ResetColor(); Console.ForegroundColor = ConsoleColor.Red;
//                    Console.WriteLine("Doctor not found in the database  ❗❗");
//                    Console.ResetColor(); return;
//                }
//                else
//                {
//                    connection.Open();
//                    Console.ResetColor(); Console.ForegroundColor = ConsoleColor.Cyan;
//                    Console.Write(" Deleting patient........");
//                    Thread.Sleep(3000); Console.Clear();
//                    try
//                    {
//                        string query = @"DELETE FROM ""Doctors"" WHERE ""Doctor_ID"" = @Doctro_ID";
//                        using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
//                        {
//                            command.Parameters.AddWithValue("@Doctor_ID", Doctor_ID);
//                            int rowsAffected = command.ExecuteNonQuery();
//                            if (rowsAffected > 0)
//                            {
//                                Console.ResetColor(); Console.ForegroundColor = ConsoleColor.Green;
//                                Console.WriteLine("Doctor deleted successfully  ✅");
//                                Console.ResetColor(); Thread.Sleep(2000); Console.Clear();
//                            }
//                        }
//                    }
//                    catch (Exception ex)
//                    {
//                        Console.ForegroundColor = ConsoleColor.Red;
//                        Console.WriteLine("An error occurred while deleting the patient: " + ex.Message);
//                        Console.ResetColor(); Thread.Sleep(2000); Console.Clear();
//                    }
//                    finally { connection.Close(); }
//                }
//            }

//        }
//        public static bool Checking(int choice, string CheckValue)
//        {
//            bool exists = false;
//            try
//            {
//                if (string.IsNullOrEmpty(CheckValue))
//                {
//                    Console.ResetColor(); Console.ForegroundColor = ConsoleColor.Red;
//                    Console.WriteLine("Input value cannot be empty."); Console.ResetColor();
//                    return false;
//                }
//                using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
//                {
//                    connection.Open();
//                    string query;
//                    switch (choice)
//                    {
//                        case 1:
//                            query = "SELECT * FROM \"Doctors\" WHERE \"Doctor_ID\" = @DoctorCode";
//                            break;
//                        case 2:
//                            query = "SELECT * FROM \"Patients\" WHERE \"National_Id\" = @NationalID";
//                            break;
//                        case 3:
//                            query = "SELECT * FROM \"Rooms\" WHERE \"RoomNumber\" = @RoomNumber";
//                            break;
//                        case 4:
//                            query = "SELECT * FROM \"Users\" WHERE \"Usename\" = @Username";
//                            break;
//                        default:
//                            Console.WriteLine("Invalid choice. Please select a valid option.");
//                            return false;
//                    }
//                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
//                    {
//                        if (choice == 1)
//                            command.Parameters.AddWithValue("@DoctorCode", CheckValue);
//                        else if (choice == 2)
//                            command.Parameters.AddWithValue("@NationalID", CheckValue);
//                        else if (choice == 3)
//                            command.Parameters.AddWithValue("@RoomNumber", CheckValue);
//                        else if (choice == 4)
//                            command.Parameters.AddWithValue("@Username", CheckValue);

//                        NpgsqlDataReader reader = command.ExecuteReader();
//                        if (reader.HasRows)
//                        {
//                            Console.ForegroundColor = ConsoleColor.Cyan;
//                            Console.Write($"{(choice == 4 ? "User" : choice == 3 ? "Room" : choice == 2 ? "Patient" : "Doctor")} found ✅");
//                            Console.ResetColor(); Thread.Sleep(2000); Console.Clear();
//                            exists = true; reader.Close();
//                        }
//                        else
//                        {
//                            Console.ForegroundColor = ConsoleColor.Red;
//                            Console.Write($"{(choice == 4 ? "User" : choice == 3 ? "Room" : choice == 2 ? "Patient" : "Doctor")} not found ❌");
//                            reader.Close(); Console.ResetColor(); Thread.Sleep(2000); Console.Clear();
//                        }
//                    }
//                    connection.Close();
//                }
//                return exists;
//            }
//            catch (Exception ex)
//            {
//                Console.ForegroundColor = ConsoleColor.Red;
//                Console.WriteLine(ex.Message);
//                Console.ResetColor();
//                return exists;
//            }
//        }
//    }
//    public static class ReaderTracker
//    {
//        private static NpgsqlDataReader _currentReader;

//        public static void Register(NpgsqlDataReader reader)
//        {
//            _currentReader = reader;
//        }

//        public static void Unregister()
//        {
//            _currentReader = null;
//        }

//        public static bool IsReaderOpen()
//        {
//            return _currentReader != null && !_currentReader.IsClosed;
//        }

//        public static void EnsureClosed()
//        {
//            if (IsReaderOpen())
//            {
//                Console.ForegroundColor = ConsoleColor.Yellow;
//                Console.WriteLine("⚠ Warning: Reader is still open. Closing it to avoid conflicts...");
//                Console.ResetColor();
//                _currentReader.Close();
//                Unregister();
//            }
//        }
//    }
//}

 
