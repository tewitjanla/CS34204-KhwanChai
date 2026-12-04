using System;
using System.Globalization;

namespace ParkingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            const decimal MotorcycleRate = 10m;
            const decimal CarRate = 20m;
            const decimal MediumDiscount = 0.10m;
            const decimal HighDiscount = 0.20m;

            // TODO 1: สร้างเมนูและวนซ้ำ
            int choice;
            do
            {
                Console.WriteLine("=== Parking Fee ===");
                Console.WriteLine("1. Calculate parking fees");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

                // TODO 2: ตรวจสอบตัวเลือกและจำนวนรถ
                string? choiceInput = Console.ReadLine();
                if (!int.TryParse(choiceInput, out choice) || (choice != 1 && choice != 0))
                {
                    Console.WriteLine("Invalid input.");
                    choice = -1;
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        int vehicleCount;
                        while (true)
                        {
                            Console.Write("Vehicle count: ");
                            string? countInput = Console.ReadLine();
                            if (int.TryParse(countInput, out vehicleCount) && vehicleCount >= 1 && vehicleCount <= 20)
                            {
                                break;
                            }
                            Console.WriteLine("Invalid input.");
                        }

                        int motorcycleCount = 0;
                        int carCount = 0;
                        decimal totalRevenue = 0m;

                        // TODO 3: วนรับประเภทรถและชั่วโมง
                        for (int i = 1; i <= vehicleCount; i++)
                        {
                            int vehicleType;
                            while (true)
                            {
                                Console.Write($"Vehicle {i} type (1/2): ");
                                string? typeInput = Console.ReadLine();
                                if (int.TryParse(typeInput, out vehicleType) && (vehicleType == 1 || vehicleType == 2))
                                {
                                    break;
                                }
                                Console.WriteLine("Invalid input.");
                            }

                            int hours;
                            while (true)
                            {
                                Console.Write("Hours: ");
                                string? hoursInput = Console.ReadLine();
                                if (int.TryParse(hoursInput, out hours) && hours >= 1 && hours <= 24)
                                {
                                    break;
                                }
                                Console.WriteLine("Invalid input.");
                            }

                            // TODO 4: เลือกอัตราและส่วนลด
                            decimal hourlyRate;
                            switch (vehicleType)
                            {
                                case 1:
                                    hourlyRate = MotorcycleRate;
                                    break;
                                case 2:
                                    hourlyRate = CarRate;
                                    break;
                                default:
                                    hourlyRate = 0m;
                                    break;
                            }

                            decimal discountRate;
                            if (hours >= 1 && hours <= 4)
                            {
                                discountRate = 0m;
                            }
                            else if (hours >= 5 && hours <= 9)
                            {
                                discountRate = MediumDiscount;
                            }
                            else
                            {
                                discountRate = HighDiscount;
                            }

                            if (vehicleType == 1)
                            {
                                motorcycleCount++;
                            }
                            else if (vehicleType == 2)
                            {
                                carCount++;
                            }

                            // TODO 5: คำนวณและสะสมผลรายคัน
                            decimal grossFee = hours * hourlyRate;
                            decimal discountAmount = grossFee * discountRate;
                            decimal netFee = grossFee - discountAmount;
                            totalRevenue += netFee;

                            Console.WriteLine($"Fee: {netFee:N2} Baht");
                        }

                        // TODO 6: แสดงรายงานและกลับสู่เมนู
                        Console.WriteLine("=== Batch Summary ===");
                        Console.WriteLine($"Vehicles: {vehicleCount}");
                        Console.WriteLine($"Motorcycles: {motorcycleCount}");
                        Console.WriteLine($"Cars: {carCount}");
                        Console.WriteLine($"Total revenue: {totalRevenue:N2} Baht");
                        break;

                    case 0:
                        Console.WriteLine("Goodbye.");
                        break;
                }
            } while (choice != 0);
        }
    }
}