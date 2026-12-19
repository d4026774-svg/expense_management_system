using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class ReportManager
{
    public void GenerateReport(ExpenseManager expenseManager, IncomeManager incomeManager)
    {
        decimal totalExpenses = expenseManager.GetTotalExpenses();
        decimal totalIncome = incomeManager.GetTotalIncome();

        decimal balance = totalIncome - totalExpenses;

        Console.WriteLine("\n========== FINANCIAL REPORT ==========");
        Console.WriteLine("Total Income: " + totalIncome);
        Console.WriteLine("Total Expenses: " + totalExpenses);
        Console.WriteLine("Remaining Balance: " + balance);
        Console.WriteLine("======================================");
    }

    // Monthly Financial Summary

    public void GenerateMonthlySummary(ExpenseManager expenseManager, IncomeManager incomeManager)
    {
        Console.Write("Enter Month (1-12): ");

        if (!int.TryParse(Console.ReadLine(), out int month) ||
            month < 1 || month > 12)
        {
            Console.WriteLine("Invalid month.");
            return;
        }

        Console.Write("Enter Year: ");

        if (!int.TryParse(Console.ReadLine(), out int year) || year < 1)
        {
            Console.WriteLine("Invalid year.");
            return;
        }

        decimal monthlyIncome = incomeManager.Incomes
            .Where(i => i.TransactionDate.Month == month &&
                        i.TransactionDate.Year == year)
            .Sum(i => i.Amount);

        decimal monthlyExpenses = expenseManager.Expenses
            .Where(e => e.TransactionDate.Month == month &&
                        e.TransactionDate.Year == year)
            .Sum(e => e.Amount);

        decimal monthlySavings = monthlyIncome - monthlyExpenses;

        Console.WriteLine("\n======= MONTHLY FINANCIAL SUMMARY =======");
        Console.WriteLine("Month: " + month + "/" + year);
        Console.WriteLine("Monthly Income: " + monthlyIncome);
        Console.WriteLine("Monthly Expenses: " + monthlyExpenses);
        Console.WriteLine("Monthly Savings: " + monthlySavings);

        if (monthlySavings > 0)
        {
            Console.WriteLine("Status: You have saved money this month.");
        }
        else if (monthlySavings < 0)
        {
            Console.WriteLine("Status: Your expenses are higher than income.");
        }
        else
        {
            Console.WriteLine("Status: Your income and expenses are equal.");
        }

        Console.WriteLine("=========================================");
    }

    // Highest Spending Month

    public void ShowHighestSpendingMonth(ExpenseManager expenseManager)
    {
        if (expenseManager.Expenses.Count == 0)
        {
            Console.WriteLine("No expense records found.");
            return;
        }

        var monthlyExpenses = expenseManager.Expenses
            .GroupBy(e => new
            {
                e.TransactionDate.Month,
                e.TransactionDate.Year
            })
            .Select(g => new
            {
                Month = g.Key.Month,
                Year = g.Key.Year,
                Total = g.Sum(e => e.Amount)
            })
            .OrderByDescending(g => g.Total)
            .First();

        Console.WriteLine("\n======= HIGHEST SPENDING MONTH =======");
        Console.WriteLine("Month: " + monthlyExpenses.Month);
        Console.WriteLine("Year: " + monthlyExpenses.Year);
        Console.WriteLine("Total Expenses: " + monthlyExpenses.Total);
        Console.WriteLine("=====================================");
    }
}