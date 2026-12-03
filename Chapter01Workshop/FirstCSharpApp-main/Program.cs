Console.Clear();
Console.WriteLine("Hello, C#!");
Console.WriteLine("Welcome to .NET");
Console.WriteLine("welcome to My First C# Application");
strLine("-", 30);
Console.WriteLine("โปรแกรมปนะนำตัวเอง");
Console.Write("โปรดดรอกชื่อของคุณ: ");
string name = Console.ReadLine();
Console.WriteLine("สวัสดี , " + name + "!");
strLine("-", 30);
Console.WriteLine("ขอบคุณที่ใช้โปรแกรมของฉัน");

void strLine(string strInput, int n)
{
    string strOutput = "";
    for (int i = 0; i < n; i++)
    {
        strOutput += strInput;
    }
    Console.WriteLine(strOutput);
}