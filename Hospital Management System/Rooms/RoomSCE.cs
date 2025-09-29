using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Hospital_Management_System.Rooms
{
    internal class RoomSCE
    {
        public int Number { get; set; }
        public bool IsBooked { get; set; }
        public RoomSection Section { get; set; }
        public DateTime? BookingDate { get; set; }

        static List<RoomSCE> rooms = new List<RoomSCE>();

        static void Main(string[] args)
        {
            SeedRooms();
            MainMenu();
        }

        static void MainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n═══════════════════════════════════════════════════════");
                Console.WriteLine("           🏥 HOSPITAL ROOM MANAGEMENT SYSTEM 🏥");
                Console.WriteLine("═══════════════════════════════════════════════════════");
                Console.WriteLine("\n1️  Book a Room");
                Console.WriteLine("2️  Cancel a Booking");
                Console.WriteLine("3  View All Rooms");
                Console.WriteLine("4  Explore Rooms 🔍");
                Console.WriteLine("    ├─ Search by Room Number");
                Console.WriteLine("    └─ Filter by Section");
                Console.WriteLine("\n🔐  Admin Login");
                Console.WriteLine("❌  Exit");
                Console.Write("\nEnter your choice: ");

                string input = Console.ReadLine()?.Trim().ToLower();
                switch (input)
                {
                    case "1":
                        BookRoom();
                        break;
                    case "2":
                        CancelBooking();
                        break;
                    case "3":
                        ViewAllRooms();
                        break;
                    case "4":
                        ExploreRooms();
                        break;
                    case "admin":
                        if (AdminLogin()) AdminMenu();
                        break;
                    case "exit":
                    case "x":
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Try again...");
                        Thread.Sleep(1000);
                        break;
                }
            }
        }

        static void ExploreRooms()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("══════════════════════════════════════");
                Console.WriteLine("         🔍 EXPLORE ROOMS MENU");
                Console.WriteLine("══════════════════════════════════════");
                Console.WriteLine("1️ Search by Room Number");
                Console.WriteLine("2️ Filter by Section");
                Console.WriteLine("3️ Back to Main Menu");
                Console.Write("\nEnter your choice: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        SearchRoom();
                        break;
                    case "2":
                        FilterBySection();
                        break;
                    case "3":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Try again...");
                        Thread.Sleep(1000);
                        break;
                }
            }
        }
        static void SeedRooms()
        {
            for (int i = 1; i <= 10; i++)
            {
                rooms.Add(new RoomSCE { Number = i, IsBooked = false, Section = RoomSection.GeneralWard });
            }
            for (int i = 11; i <= 15; i++)
            {
                rooms.Add(new RoomSCE { Number = i, IsBooked = false, Section = RoomSection.ICU });
            }
        }

        static bool AdminLogin()
        {
            Console.Clear();
            Console.Write("Enter admin password: ");
            string password = Console.ReadLine();
            if (password == "admin123")
            {
                Console.WriteLine("Login successful!");
                Thread.Sleep(1000);
                return true;
            }
            else
            {
                Console.WriteLine("Incorrect password.");
                Thread.Sleep(1000);
                return false;
            }
        }

        static void AdminMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("══════════════════════════════════════");
                Console.WriteLine("           🔐 ADMIN PANEL");
                Console.WriteLine("══════════════════════════════════════");
                Console.WriteLine("1️ Add a Room");
                Console.WriteLine("2️ Remove a Room");
                Console.WriteLine("3️ Edit Room Info");
                Console.WriteLine("4️ View All Rooms");
                Console.WriteLine("5️ Back to Main Menu");
                Console.Write("\nEnter your choice: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddRoom();
                        break;
                    case "2":
                        RemoveRoom();
                        break;
                    case "3":
                        EditRoom();
                        break;
                    case "4":
                        ViewAllRooms();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Try again...");
                        Thread.Sleep(1000);
                        break;
                }
            }
        }

        static void AddRoom()
        {
            Console.Clear();
            Console.Write("Enter new room number: ");
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Invalid input. Must be a number.");
                Thread.Sleep(1000);
                return;
            }

            if (rooms.Exists(r => r.Number == number))
            {
                Console.WriteLine("Room already exists.");
                Thread.Sleep(1000);
                return;
            }

            Console.WriteLine("Select room section:");
            foreach (var val in Enum.GetValues(typeof(RoomSection)))
            {
                Console.WriteLine($"{(int)val} - {val}");
            }

            if (!int.TryParse(Console.ReadLine(), out int section) || !Enum.IsDefined(typeof(RoomSection), section))
            {
                Console.WriteLine("Invalid section.");
                Thread.Sleep(1000);
                return;
            }

            rooms.Add(new RoomSCE
            {
                Number = number,
                IsBooked = false,
                Section = (RoomSection)section
            });
            Console.WriteLine("Room added successfully!");
            Thread.Sleep(1000);
        }

        static void RemoveRoom()
        {
            Console.Clear();
            Console.Write("Enter room number to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Invalid input.");
                Thread.Sleep(1000);
                return;
            }

            var room = rooms.Find(r => r.Number == number);
            if (room != null)
            {
                rooms.Remove(room);
                Console.WriteLine("Room removed.");
            }
            else
            {
                Console.WriteLine("Room not found.");
            }
            Thread.Sleep(1000);
        }

        static void EditRoom()
        {
            Console.Clear();
            Console.Write("Enter room number to edit: ");
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Invalid input.");
                Thread.Sleep(1000);
                return;
            }

            var room = rooms.Find(r => r.Number == number);
            if (room == null)
            {
                Console.WriteLine("Room not found.");
                Thread.Sleep(1000);
                return;
            }

            Console.Write("Enter new room number: ");
            if (!int.TryParse(Console.ReadLine(), out int newNumber))
            {
                Console.WriteLine("Invalid input.");
                Thread.Sleep(1000);
                return;
            }

            room.Number = newNumber;
            Console.WriteLine("Room updated successfully!");
            Thread.Sleep(1000);
        }

        static void ViewAllRooms()
        {
            Console.Clear();
            Console.WriteLine("\nAll Rooms:");
            foreach (var room in rooms)
            {
                Console.ForegroundColor = room.IsBooked ? ConsoleColor.Red : ConsoleColor.Green;
                Console.Write($"Room {room.Number} - {room.Section} - {(room.IsBooked ? "Booked" : "Available")}\n");
                Console.ResetColor();
            }
            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        static void BookRoom()
        {
            Console.Clear();
            Console.Write("Enter room number to book: ");
            ViewAllRooms();
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Invalid input.");
                Thread.Sleep(1000);
                return;
            }

            var room = rooms.Find(r => r.Number == number && !r.IsBooked);
            if (room != null)
            {
                room.IsBooked = true;
                room.BookingDate = DateTime.Now;
                Console.WriteLine("Room booked successfully!");
            }
            else
            {
                Console.WriteLine("Room not available or already booked.");
            }
            Thread.Sleep(1000);
        }

        static void CancelBooking()
        {
            Console.Clear();
            Console.Write("Enter room number to cancel booking: ");
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Invalid input.");
                Thread.Sleep(1000);
                return;
            }

            var room = rooms.Find(r => r.Number == number && r.IsBooked);
            if (room != null)
            {
                room.IsBooked = false;
                room.BookingDate = null;
                Console.WriteLine("Booking cancelled successfully!");
            }
            else
            {
                Console.WriteLine("Room not found or not booked.");
            }
            Thread.Sleep(1000);
        }


        static void SearchRoom()
        {
            Console.Clear();
            Console.Write("Enter room number to search: ");
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Invalid input.");
                Thread.Sleep(1000);
                return;
            }

            var room = rooms.Find(r => r.Number == number);
            if (room != null)
            {
                Console.WriteLine($"Room {room.Number} - {room.Section} - {(room.IsBooked ? "Booked" : "Available")}");
                if (room.BookingDate.HasValue)
                {
                    Console.WriteLine($"Booked at: {room.BookingDate.Value}");
                }
            }
            else
            {
                Console.WriteLine("Room not found.");
            }
            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        static void FilterBySection()
        {
            Console.Clear();
            Console.WriteLine("Select room section to filter:");
            foreach (var val in Enum.GetValues(typeof(RoomSection)))
            {
                Console.WriteLine($"{(int)val} - {val}");
            }

            if (!int.TryParse(Console.ReadLine(), out int section) || !Enum.IsDefined(typeof(RoomSection), section))
            {
                Console.WriteLine("Invalid section.");
                Thread.Sleep(1000);
                return;
            }

            var filtered = rooms.FindAll(r => r.Section == (RoomSection)section);
            Console.Clear();
            Console.WriteLine($"Rooms in section {(RoomSection)section}:");
            foreach (var room in filtered)
            {
                Console.WriteLine($"Room {room.Number} - {(room.IsBooked ? "Booked" : "Available")}");
            }
            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }
    }
    enum RoomSection
    {
        ICU,
        Emergency,
        GeneralWard,
        Maternity,
        Pediatrics,
        Isolation,
        Surgery,
        VIP
    }

}
