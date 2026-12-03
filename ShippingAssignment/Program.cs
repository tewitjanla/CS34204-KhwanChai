using System;
using System.Globalization;

namespace ShippingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            const decimal VatRate = 0.07m;
            const decimal MemberDiscount = 0.10m;
            const decimal DistanceRate = 0.50m;
            const decimal ExpressFee = 50m;

            // TODO 1: รับข้อมูลผู้ส่งและพัสดุ
            Console.Write("Sender name: ");
            string? senderInput = Console.ReadLine();

            Console.Write("Weight (kg): ");
            string? weightInput = Console.ReadLine();

            Console.Write("Distance (km): ");
            string? distanceInput = Console.ReadLine();

            Console.Write("Service (1 = Standard, 2 = Express): ");
            string? serviceInput = Console.ReadLine();

            Console.Write("Member (Y/N): ");
            string? memberInput = Console.ReadLine();

            // TODO 2: ตรวจสอบข้อมูล
            string? normalizedMember = memberInput?.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(senderInput) ||
                !decimal.TryParse(weightInput, out decimal weight) ||
                !decimal.TryParse(distanceInput, out decimal distance) ||
                !int.TryParse(serviceInput, out int serviceType) ||
                weight <= 0m ||
                distance <= 0m ||
                (serviceType != 1 && serviceType != 2) ||
                (normalizedMember != "Y" && normalizedMember != "N"))
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            string senderName = senderInput.Trim();

            // TODO 3: คำนวณค่าจัดส่งพื้นฐาน
            decimal baseFee;
            if (weight <= 1m)
            {
                baseFee = 35m;
            }
            else if (weight <= 5m)
            {
                baseFee = 60m;
            }
            else if (weight <= 10m)
            {
                baseFee = 100m;
            }
            else
            {
                baseFee = 150m;
            }

            // TODO 4: คำนวณค่าระยะทาง
            decimal distanceFee = distance * DistanceRate;

            // TODO 5: คำนวณค่าบริการเพิ่มเติม
            string serviceName = serviceType == 1 ? "Standard" : "Express";
            decimal extraFee = serviceType == 2 ? ExpressFee : 0m;

            // TODO 6: คำนวณส่วนลดสมาชิก
            decimal total = baseFee + distanceFee + extraFee;
            decimal discount = normalizedMember == "Y" ? total * MemberDiscount : 0m;
            decimal afterDiscount = total - discount;

            // TODO 7: คำนวณภาษีและยอดสุทธิ
            decimal vat = afterDiscount * VatRate;
            decimal netAmount = afterDiscount + vat;

            // TODO 8: แสดงผลลัพธ์
            Console.WriteLine("=== Shipping Summary ===");
            Console.WriteLine($"Sender       : {senderName}");
            Console.WriteLine($"Service      : {serviceName}");
            Console.WriteLine($"Weight       : {weight:N2} kg");
            Console.WriteLine($"Base fee     : {baseFee:N2}");
            Console.WriteLine($"Distance fee : {distanceFee:N2}");
            Console.WriteLine($"Extra fee    : {extraFee:N2}");
            Console.WriteLine($"Total        : {total:N2}");
            Console.WriteLine($"Discount     : {discount:N2}");
            Console.WriteLine($"VAT          : {vat:N2}");
            Console.WriteLine($"Net amount   : {netAmount:N2} Baht");
        }
    }
}