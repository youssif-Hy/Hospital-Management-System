using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;

namespace Hospital_Management_System.Pharmacy
{
    internal class PharmacySCE
    {

        // ========== Shared ==========
       

        void ShowItems()
        {
            Console.Clear();
            string filePath = "pharmacy.txt";

            Console.ForegroundColor = ConsoleColor.DarkCyan;

            writeSlow("\t\t\t\t\tPharmacy Items List ", 40);

            Console.ResetColor();

            if (!File.Exists(filePath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("File not found.");
                Console.ResetColor();
                return;
            }

            var lines = File.ReadAllLines(filePath)
                            .Where(line => !string.IsNullOrWhiteSpace(line))
                            .Select(line => line.Trim())
                            .Distinct(StringComparer.OrdinalIgnoreCase)
                            .ToList();

            lines.Sort((a, b) =>
            {
                var name1 = a.Split(',')[1].Trim().ToLower();
                var name2 = b.Split(',')[1].Trim().ToLower();
                return name1.CompareTo(name2);
            });

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n" + new string('*', 110));
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\t\t{"ID",-10} | {"Name",-20} | {"Price",-10} | {"Quantity",-10} | {"Category",-20}");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('*', 110));

            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length >= 5)
                {

                    string id = parts[0].PadRight(10);
                    string name = parts[1].PadRight(20);
                    string price = parts[2].PadRight(10);
                    string qty = parts[3].PadRight(10);
                    string cate = parts[4].PadRight(20);

                    Console.WriteLine($"\t\t{id} | {name} | {price} | {qty} | {cate}");



                }
            }

            Console.WriteLine(new string('*', 110));
            Console.ResetColor();
        }
        void SearchItem()
        {
            Console.Clear();
            string filePath = "pharmacy.txt";
            Console.Write("Enter any part of medicine name: ");
            string searchTerm = Console.ReadLine().Trim().ToLower();

            bool found = false;

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    if (line.ToLower().Contains(searchTerm))
                    {
                        Console.WriteLine(line);
                        found = true;
                    }
                }

                if (!found)
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("No item found.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("File not found.");
                Console.ResetColor();
            }
        }

        void screen()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            string[] main =
            {
"   ██████╗ ██╗  ██╗ █████╗ ██████╗ ███╗   ███╗ █████╗  ██████╗██╗   ██╗ ",
"    ██╔══██╗██║  ██║██╔══██╗██╔══██╗████╗ ████║██╔══██╗██╔════╝╚██╗ ██╔╝  ",
"   ██████╔╝███████║███████║██████╔╝██╔████╔██║███████║██║      ╚████╔╝  ",
"   ██╔═══╝ ██╔══██║██╔══██║██╔══██╗██║╚██╔╝██║██╔══██║██║       ╚██╔╝  ",
"   ██║     ██║  ██║██║  ██║██║  ██║██║ ╚═╝ ██║██║  ██║╚██████╗   ██║   ",
"   ╚═╝     ╚═╝  ╚═╝╚═╝  ╚═╝╚═╝  ╚═╝╚═╝     ╚═╝╚═╝  ╚═╝ ╚═════╝   ╚═╝   ",

    };

            foreach (string line in main)
            {
                writeSlow(Center(line), 10);
            }
            string Center(string text)
            {
                int width = Console.WindowWidth;
                int padding = (width - text.Length) / 2;
                return new string(' ', Math.Max(0, padding)) + text;

            }

            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Blue;
            writeSlow("\n\n \t\t\t\t\t Welcome to our Pharmacy ! \n \t\t\t\t\tWe’re happy to have you here. \n \t\t\t\t\t Your health matters to us. ", 60);
            Console.ResetColor();

        }

        // ========== Admin ==========
        void AdminMenu()
        {
            screen();
            Thread.Sleep(1000);
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Clear();
                Console.WriteLine("[1] Add Item");
                Console.WriteLine("[2] Delete Item");
                Console.WriteLine("[3] Edit Item");
                Console.WriteLine("[4] Dispense Item");
                Console.WriteLine("[5] Search Item");
                Console.WriteLine("[6] Show Items");
                Console.WriteLine("[7] Exit");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write("Choose an option: ");
                Console.ResetColor();
                string choice = Console.ReadLine();

                Console.Clear();

                switch (choice)
                {
                    case "1": AddItem(); break;
                    case "2": DeleteItem(); break;
                    case "3": EditItem(); break;
                    case "4": DispenseItem(); break;
                    case "5": SearchItem(); break;
                    case "6": ShowItems(); break;

                    case "7":
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.WriteLine("Exiting system, good bye 👋."); Console.ResetColor(); return;


                    default:
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("Invalid choice.");
                        Console.ResetColor();
                        Thread.Sleep(1000);
                        break;
                }
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\nPress any key to return to menu...");
                Console.ResetColor();
                Console.ReadKey();
            }
        }

        void AddItem()
        {
            Console.Clear();
            string filePath = "pharmacy.txt";
            string id;
            bool idExists;

            do
            {
                Console.Write("Enter Medicine ID: ");
                id = Console.ReadLine().Trim();
                idExists = File.Exists(filePath) && File.ReadLines(filePath).Any(line => line.StartsWith(id + ","));
                if (idExists || string.IsNullOrWhiteSpace(id))
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("ID is invalid or already exists. Try again.");
                Console.ResetColor();
            } while (idExists || string.IsNullOrWhiteSpace(id));

            Console.Write("Enter Medicine Name: ");
            string name = Console.ReadLine().Trim();
            Console.Write("Enter Medicine Price: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("Invalid price.");
                Console.ResetColor();
                return;
            }

            Console.Write("Enter Medicine Quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int quantity))
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("Invalid quantity.");
                Console.ResetColor();
                return;
            }

            Console.Write("Enter Medicine Category: ");
            string category = Console.ReadLine().Trim();

            string newLine = $"{id},{name},{price},{quantity},{category}";
            File.AppendAllText(filePath, newLine + Environment.NewLine);
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Medicine added successfully.");
            Console.ResetColor();
        }

        void DeleteItem()
        {
            Console.Clear();
            string filePath = "pharmacy.txt";
            Console.Write("Enter Item ID to delete: ");
            string id = Console.ReadLine().Trim();

            if (!File.Exists(filePath))
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("File not found.");
                Console.ResetColor();
                return;
            }

            var lines = File.ReadAllLines(filePath).ToList();
            var item = lines.FirstOrDefault(l => l.StartsWith(id + ","));

            if (item == null)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("ID not found.");
                Console.ResetColor();
                return;
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Are you sure you want to delete it? (yes/no): ");
            Console.ResetColor();
            string confirm = Console.ReadLine().Trim().ToLower();
            if (confirm == "yes" || confirm == "y")
            {
                lines.Remove(item);
                File.WriteAllLines(filePath, lines);
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine("Item deleted successfully.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("Deletion canceled.");
                Console.ResetColor();
            }
        }

        void EditItem()
        {
            Console.Clear();
            string filePath = "pharmacy.txt";
            Console.Write("Enter Item ID to edit: ");
            string id = Console.ReadLine().Trim();

            if (!File.Exists(filePath))
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("File not found.");
                Console.ResetColor();
                return;
            }

            var lines = File.ReadAllLines(filePath).ToList();
            int index = lines.FindIndex(l => l.StartsWith(id + ","));

            if (index == -1)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("ID not found.");
                Console.ResetColor();
                return;
            }

            Console.Write("Enter New ID: ");
            string newId = Console.ReadLine().Trim();
            Console.Write("Enter New Name: ");
            string newName = Console.ReadLine().Trim();
            Console.Write("Enter New Price: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal newPrice))
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("Invalid price.");
                Console.ResetColor();
                return;
            }

            Console.Write("Enter New Quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int newQty))
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("Invalid quantity.");
                Console.ResetColor();
                return;
            }

            Console.Write("Enter New Category: ");
            string newCategory = Console.ReadLine().Trim();

            lines[index] = $"{newId},{newName},{newPrice},{newQty},{newCategory}";
            File.WriteAllLines(filePath, lines);
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Item updated successfully.");
            Console.ResetColor();
        }

        void DispenseItem()
        {
            Console.Clear();
            string filePath = "pharmacy.txt";
            Console.Write("Enter Item ID to dispense: ");
            string id = Console.ReadLine().Trim();

            if (!File.Exists(filePath))
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("File not found.");
                Console.ResetColor();
                return;
            }

            var lines = File.ReadAllLines(filePath).ToList();
            int index = lines.FindIndex(l => l.StartsWith(id + ","));

            if (index == -1)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("ID not found.");
                Console.ResetColor();
                return;
            }

            var parts = lines[index].Split(',');
            if (!int.TryParse(parts[3], out int currentQty))
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("Invalid quantity in file.");
                Console.ResetColor();
                return;
            }

            Console.Write("Enter quantity to dispense: ");
            if (!int.TryParse(Console.ReadLine(), out int qtyToDispense))
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("Invalid quantity.");
                Console.ResetColor();
                return;
            }

            if (qtyToDispense <= 0 || qtyToDispense > currentQty)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("Invalid dispense quantity.");
                Console.ResetColor();
                return;
            }

            int newQty = currentQty - qtyToDispense;
            parts[3] = newQty.ToString();
            lines[index] = string.Join(",", parts);
            File.WriteAllLines(filePath, lines);
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"Dispensed successfully. New quantity: {newQty}");
            Console.ResetColor();
            if (newQty <= 3)
                Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"⚠ Warning: Low stock of {parts[1]} (only {newQty} left).");
            Console.ResetColor();
        }

        // ========== User ==========
        void UserMenu()
        {
            screen();
            Thread.Sleep(1000);
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Clear();
                Console.WriteLine("[1] Search Item");
                Console.WriteLine("[2] Show Items");
                Console.WriteLine("[3] Exit"); Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write("Choose an option: ");
                Console.ResetColor();

                string choice = Console.ReadLine();

                Console.Clear();

                switch (choice)
                {
                    case "1": SearchItem(); break;
                    case "2": ShowItems(); break;

                    case "3":
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.WriteLine("Exiting system, Bye 👋"); Console.ResetColor();
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("Invalid choice.");
                        Console.ResetColor();
                        Thread.Sleep(1000);
                        break;
                }
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\nPress any key to return to menu...");
                Console.ResetColor();
                Console.ReadKey();
            }

        }
    }
}
