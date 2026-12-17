using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

class Assignment04_StudentID
{
    static void Main(string[] args)
    {
        Console.WriteLine("====================================");
        Console.WriteLine(" SALES SUMMARY PROGRAM");
        Console.WriteLine("====================================");

        // 1. รับข้อมูลยอดขาย
        Console.Write("Enter sales: ");
        string input = Console.ReadLine();
        if (input == null)
        {
            input = "";
        }

        // 2. แยกข้อความด้วย Split() และตัดช่องว่างด้วย Trim()
        string[] items = input.Split(',');

        // 3. ตรวจสอบและเก็บข้อมูลที่ถูกต้องลงใน List<decimal>
        List<decimal> validSales = new List<decimal>();
        int invalidCount = 0;

        for (int i = 0; i < items.Length; i++)
        {
            string item = items[i].Trim();
            decimal value;

            if (decimal.TryParse(item, out value) && value > 0)
            {
                validSales.Add(value);
            }
            else
            {
                Console.WriteLine("Invalid data: " + item);
                invalidCount++;
            }
        }

        // 8. ไม่มียอดขายที่ถูกต้อง ให้แจ้งเตือนและจบโปรแกรม
        if (validSales.Count == 0)
        {
            Console.WriteLine("No valid sales records.");
            Console.WriteLine("====================================");
            return;
        }

        // 4. คำนวณผลรวม ค่าเฉลี่ย ค่าสูงสุด ค่าต่ำสุด
        int validCount = validSales.Count;
        decimal total = 0;
        decimal max = validSales[0];
        decimal min = validSales[0];

        for (int i = 0; i < validCount; i++)
        {
            decimal value = validSales[i];
            total += value;

            if (value > max)
            {
                max = value;
            }
            if (value < min)
            {
                min = value;
            }
        }

        decimal average = total / validCount;

        // 5. แสดงสรุปผล
        Console.WriteLine("------------ SALES SUMMARY ---------");
        Console.WriteLine("Valid records : " + validCount);
        Console.WriteLine("Invalid records : " + invalidCount);
        Console.WriteLine("Total sales : " + FormatMoney(total));
        Console.WriteLine("Average sales : " + FormatMoney(average));
        Console.WriteLine("Maximum sales : " + FormatMoney(max));
        Console.WriteLine("Minimum sales : " + FormatMoney(min));

        // 6. แสดงข้อมูลต้นฉบับ
        Console.WriteLine("Original sales:");
        StringBuilder originalText = new StringBuilder();
        for (int i = 0; i < validCount; i++)
        {
            if (i > 0)
            {
                originalText.Append(", ");
            }
            originalText.Append(FormatMoney(validSales[i]));
        }
        Console.WriteLine(originalText.ToString());

        // 6. แปลง List เป็น Array แล้วเรียงจากมากไปน้อย (List เดิมไม่ถูกเปลี่ยน)
        decimal[] sortedSales = validSales.ToArray();
        Array.Sort(sortedSales);
        Array.Reverse(sortedSales);

        Console.WriteLine("Sorted sales (Descending):");
        StringBuilder sortedText = new StringBuilder();
        for (int i = 0; i < sortedSales.Length; i++)
        {
            if (i > 0)
            {
                sortedText.Append(", ");
            }
            sortedText.Append(FormatMoney(sortedSales[i]));
        }
        Console.WriteLine(sortedText.ToString());

        // 7. รับจำนวนเงินที่ต้องการค้นหา (ตรวจสอบจนกว่าจะถูกต้อง)
        decimal searchAmount;
        while (true)
        {
            Console.Write("Enter amount to search: ");
            string searchInput = Console.ReadLine();
            if (searchInput == null)
            {
                return;
            }

            if (decimal.TryParse(searchInput.Trim(), out searchAmount))
            {
                break;
            }

            Console.WriteLine("Invalid amount, please enter a number.");
        }

        int foundCount = 0;
        for (int i = 0; i < validCount; i++)
        {
            if (validSales[i] == searchAmount)
            {
                foundCount++;
            }
        }

        Console.WriteLine("Found: " + foundCount + " record(s)");
        Console.WriteLine("====================================");
    }

    // แสดงจำนวนเงินทศนิยม 2 ตำแหน่ง
    static string FormatMoney(decimal amount)
    {
        return amount.ToString("F2", CultureInfo.InvariantCulture);
    }
}