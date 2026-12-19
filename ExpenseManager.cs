using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class ExpenseManager
{
    public List<Expense> Expenses = new List<Expense>();

    public void AddExpense(Expense expense)
    {
        Expenses.Add(expense);
        Console.WriteLine("Expense added successfully.");
    }

    public void ViewExpenses()
    {
        if (Expenses.Count == 0)
        {
            Console.WriteLine("No expenses found.");
            return;
        }

        foreach (Expense expense in Expenses)
        {
            expense.DisplayTransaction();
            Console.WriteLine("----------------------");
        }
    }

    public void SearchExpense(int id)
    {
        Expense expense = Expenses.Find(e => e.TransactionId == id);

        if (expense != null)
        {
            expense.DisplayTransaction();
        }
        else
        {
            Console.WriteLine("Expense not found.");
        }
    }

    public void UpdateExpense(int id, Expense updatedExpense)
    {
        Expense expense = Expenses.Find(e => e.TransactionId == id);

        if (expense != null)
        {
            expense.Description = updatedExpense.Description;
            expense.Amount = updatedExpense.Amount;
            expense.TransactionDate = updatedExpense.TransactionDate;
            expense.CategoryName = updatedExpense.CategoryName;

            Console.WriteLine("Expense updated successfully.");
        }
        else
        {
            Console.WriteLine("Expense not found.");
        }
    }

    public void DeleteExpense(int id)
    {
        Expense expense = Expenses.Find(e => e.TransactionId == id);

        if (expense != null)
        {
            Expenses.Remove(expense);
            Console.WriteLine("Expense deleted successfully.");
        }
        else
        {
            Console.WriteLine("Expense not found.");
        }
    }

    public decimal GetTotalExpenses()
    {
        return Expenses.Sum(e => e.Amount);
    }

    // Spending Analysis Feature

    public void SpendingAnalysis(int month, int year)
    {
        List<Expense> monthlyExpenses = Expenses
            .Where(e => e.TransactionDate.Month == month &&
                        e.TransactionDate.Year == year)
            .ToList();

        if (monthlyExpenses.Count == 0)
        {
            Console.WriteLine("No expenses found for this month.");
            return;
        }

        decimal totalExpense = monthlyExpenses.Sum(e => e.Amount);

        var categoryWiseExpenses = monthlyExpenses
            .GroupBy(e => e.CategoryName)
            .Select(g => new
            {
                Category = g.Key,
                Total = g.Sum(e => e.Amount)
            })
            .ToList();

        var highestCategory = categoryWiseExpenses
            .OrderByDescending(c => c.Total)
            .First();

        Console.WriteLine("\n========== SPENDING ANALYSIS ==========");
        Console.WriteLine("Month: " + month + "/" + year);
        Console.WriteLine("Total Monthly Expenses: " + totalExpense);

        Console.WriteLine("\nCategory-wise Spending:");

        foreach (var item in categoryWiseExpenses)
        {
            Console.WriteLine(item.Category + ": " + item.Total);
        }

        Console.WriteLine("\nHighest Spending Category: " +
                          highestCategory.Category);

        Console.WriteLine("Highest Category Amount: " +
                          highestCategory.Total);

        Console.WriteLine("=======================================");
    }
}