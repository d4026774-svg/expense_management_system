using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Income : Transaction
{
    public string Source { get; set; }

    public override void DisplayTransaction()
    {
        Console.WriteLine("Income ID: " + TransactionId);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Amount: " + Amount);
        Console.WriteLine("Date: " + TransactionDate.ToShortDateString());
        Console.WriteLine("Source: " + Source);
    }
}