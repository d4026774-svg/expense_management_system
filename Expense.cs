using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Expense : Transaction
{
    public string CategoryName { get; set; }

    public override void DisplayTransaction()
    {
        Console.WriteLine("Expense ID: " + TransactionId);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Amount: " + Amount);
        Console.WriteLine("Date: " + TransactionDate.ToShortDateString());
        Console.WriteLine("Category: " + CategoryName);
    }
}