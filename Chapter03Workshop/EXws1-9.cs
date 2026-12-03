/*
// WS01: ตรวจสอบผลสอบด้วย if / else
Console.Write("Score (0-100): ");
int score1 = int.Parse(Console.ReadLine()!);

if (score1 >= 50)
{
    Console.WriteLine("Pass");
}
else
{
    Console.WriteLine("Fail");
}
*/

/*
// WS02: ตัดเกรดหลายระดับ
Console.Write("Score (0-100): ");
int score2 = int.Parse(Console.ReadLine()!);
string grade;

if (score2 >= 80)
{
    grade = "A";
}
else if (score2 >= 70)
{
    grade = "B";
}
else if (score2 >= 60)
{
    grade = "C";
}
else if (score2 >= 50)
{
    grade = "D";
}
else
{
    grade = "F";
}

Console.WriteLine($"Grade: {grade}");
*/

/*
// WS03: ตรวจสอบสิทธิ์ส่วนลด
Console.Write("Purchase amount: ");
decimal amount = decimal.Parse(Console.ReadLine()!);
Console.Write("Member (Y/N): ");
string? member = Console.ReadLine();
bool isMember = member == "Y";
decimal discount = 0;

if (amount >= 0)
{
    if ((isMember && amount >= 1000) || amount >= 2000)
    {
        discount = amount * 0.10m;
    }

    Console.WriteLine($"Discount: {discount:F2}");
    Console.WriteLine($"Net: {amount - discount:F2}");
}
else
{
    Console.WriteLine("Invalid amount");
}
*/

/*
// WS04: เครื่องคิดเลขด้วย switch
Console.WriteLine("1. Add 2. Subtract");
Console.Write("Choice: ");
string? choice4 = Console.ReadLine();

if (choice4 == "1" || choice4 == "2")
{
    Console.Write("First number: ");
    int a = int.Parse(Console.ReadLine()!);
    Console.Write("Second number: ");
    int b = int.Parse(Console.ReadLine()!);

    switch (choice4)
    {
        case "1":
            Console.WriteLine($"Result: {a + b}");
            break;
        case "2":
            Console.WriteLine($"Result: {a - b}");
            break;
    }
}
else
{
    Console.WriteLine("Invalid choice");
}
*/

/*
// WS05: คำนวณผลรวมด้วย for
Console.Write("Enter n (1-1000): ");
int n = int.Parse(Console.ReadLine()!);

if (n < 1 || n > 1000)
{
    Console.WriteLine("Invalid n");
    return;
}

int total = 0;
for (int i = 1; i <= n; i++)
{
    total = total + i;
}

Console.WriteLine($"Total: {total}");
*/

/*
// WS06: ตรวจสอบข้อมูลด้วย while
int score6;
Console.Write("Score (0-100): ");
string? input6 = Console.ReadLine();

while (!int.TryParse(input6, out score6) || score6 < 0 || score6 > 100)
{
    if (input6 == null)
    {
        return;
    }
    Console.Write("Invalid; try again: ");
    input6 = Console.ReadLine();
}

Console.WriteLine($"Accepted: {score6}");
*/

/*
// WS07: แสดงเมนูซ้ำด้วย do...while
string? choice7;
do
{
    Console.WriteLine("1. Hello 0. Exit");
    Console.Write("Choice: ");
    choice7 = Console.ReadLine();

    if (choice7 == null)
    {
        return;
    }

    switch (choice7)
    {
        case "1":
            Console.WriteLine("Hello C#");
            break;
        case "0":
            Console.WriteLine("Goodbye");
            break;
        default:
            Console.WriteLine("Invalid choice");
            break;
    }
} while (choice7 != "0");
*/

/*
// WS08: หยุดและข้ามรอบด้วย break / continue
for (int i = 1; i <= 5; i++)
{
    Console.WriteLine($"Check {i}");
    if (i == 3)
    {
        Console.WriteLine("Found 3");
        break;
    }
}

Console.Write("Odd: ");
for (int i = 1; i <= 5; i++)
{
    if (i % 2 == 0)
    {
        continue;
    }
    Console.Write($"{i} ");
}
Console.WriteLine();
*/

/*
// WS09: ตารางสูตรคูณด้วยลูปซ้อน
int size = 3;
for (int row = 1; row <= size; row++)
{
    for (int column = 1; column <= size; column++)
    {
        Console.Write($"{row * column,4}");
    }
    Console.WriteLine();
}
*/