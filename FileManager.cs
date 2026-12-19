
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;

public class FileManager
{
    private string expenseFile = "Expenses.txt";
    private string incomeFile = "Incomes.txt";
    private string budgetFile = "Budgets.txt";

    public void SaveExpenses(List<Expense> expenses)
    {
        List<string> lines = new List<string>();

        foreach (Expense e in expenses)
        {
            lines.Add(e.TransactionId + "|" +
                e.Description + "|" +
                e.Amount.ToString(CultureInfo.InvariantCulture) + "|" +
                e.TransactionDate.ToString("O") + "|" +
                e.CategoryName);
        }

        File.WriteAllLines(expenseFile, lines);
    }

    public List<Expense> LoadExpenses()
    {
        List<Expense> expenses = new List<Expense>();

        if (File.Exists(expenseFile))
        {
            foreach (string line in File.ReadAllLines(expenseFile))
            {
                string[] data = line.Split('|');

                expenses.Add(new Expense
                {
                    TransactionId = int.Parse(data[0]),
                    Description = data[1],
                    Amount = decimal.Parse(data[2], CultureInfo.InvariantCulture),
                    TransactionDate = DateTime.Parse(data[3], CultureInfo.InvariantCulture),
                    CategoryName = data[4]
                });
            }
        }

        return expenses;
    }

    public void SaveIncomes(List<Income> incomes)
    {
        List<string> lines = new List<string>();

        foreach (Income i in incomes)
        {
            lines.Add(i.TransactionId + "|" +
                i.Description + "|" +
                i.Amount.ToString(CultureInfo.InvariantCulture) + "|" +
                i.TransactionDate.ToString("O") + "|" +
                i.Source);
        }

        File.WriteAllLines(incomeFile, lines);
    }

    public List<Income> LoadIncomes()
    {
        List<Income> incomes = new List<Income>();

        if (File.Exists(incomeFile))
        {
            foreach (string line in File.ReadAllLines(incomeFile))
            {
                string[] data = line.Split('|');

                incomes.Add(new Income
                {
                    TransactionId = int.Parse(data[0]),
                    Description = data[1],
                    Amount = decimal.Parse(data[2], CultureInfo.InvariantCulture),
                    TransactionDate = DateTime.Parse(data[3], CultureInfo.InvariantCulture),
                    Source = data[4]
                });
            }
        }

        return incomes;
    }

    public void SaveBudgets(List<Budget> budgets)
    {
        List<string> lines = new List<string>();

        foreach (Budget b in budgets)
        {
            lines.Add(b.BudgetId + "|" +
                b.CategoryName + "|" +
                b.BudgetLimit.ToString(CultureInfo.InvariantCulture) + "|" +
                b.Month + "|" +
                b.Year);
        }

        File.WriteAllLines(budgetFile, lines);
    }

    public List<Budget> LoadBudgets()
    {
        List<Budget> budgets = new List<Budget>();

        if (File.Exists(budgetFile))
        {
            foreach (string line in File.ReadAllLines(budgetFile))
            {
                string[] data = line.Split('|');

                budgets.Add(new Budget
                {
                    BudgetId = int.Parse(data[0]),
                    CategoryName = data[1],
                    BudgetLimit = decimal.Parse(data[2], CultureInfo.InvariantCulture),
                    Month = int.Parse(data[3]),
                    Year = int.Parse(data[4])
                });
            }
        }

        return budgets;
    }
}
