//Main C# application
Console.Clear();
Console.WriteLine("wellcome to my first C# application");
strLine(".",30);
Console.WriteLine("โปรแกรมแนะนำตัวเอง");
Console.Write("โปรดกรอกชื่อของคุณ: ");
string name = Console.ReadLine();
Console.WriteLine("สวัสดี, " + name + "!");
strLine(".",30);
Console.WriteLine("ขอบคุณที่ใช้โปรแกรมของเรา!");

//ทดสอบสร้าง function
void strLine(string strInput, int n)
{
    string strOutput = "";
    for (int i = 0; i < n; i++)
    {
        strOutput += strInput;
    }
    Console.WriteLine(strOutput);
}