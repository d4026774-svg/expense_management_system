using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class BudgetManager
{
    public List<Budget> Budgets = new List<Budget>();

    public void AddBudget(Budget budget)
    {
        Budgets.Add(budget);
        Console.WriteLine("Budget added successfully.");
    }

    public void ViewBudgets()
    {
        if (Budgets.Count == 0)
        {
            Console.WriteLine("No budgets found.");
            return;
        }

        foreach (Budget budget in Budgets)
        {
            Console.WriteLine("\nBudget ID: " + budget.BudgetId);
            Console.WriteLine("Category: " + budget.CategoryName);
            Console.WriteLine("Budget Limit: " + budget.BudgetLimit);
            Console.WriteLine("Month: " + budget.Month);
            Console.WriteLine("Year: " + budget.Year);
            Console.WriteLine("----------------------");
        }
    }

    public void SearchBudget(int id)
    {
        Budget budget = Budgets.Find(b => b.BudgetId == id);

        if (budget != null)
        {
            Console.WriteLine("Budget ID: " + budget.BudgetId);
            Console.WriteLine("Category: " + budget.CategoryName);
            Console.WriteLine("Budget Limit: " + budget.BudgetLimit);
            Console.WriteLine("Month: " + budget.Month);
            Console.WriteLine("Year: " + budget.Year);
        }
        else
        {
            Console.WriteLine("Budget not found.");
        }
    }

    public void UpdateBudget(int id, Budget updatedBudget)
    {
        Budget budget = Budgets.Find(b => b.BudgetId == id);

        if (budget != null)
        {
            budget.CategoryName = updatedBudget.CategoryName;
            budget.BudgetLimit = updatedBudget.BudgetLimit;
            budget.Month = updatedBudget.Month;
            budget.Year = updatedBudget.Year;

            Console.WriteLine("Budget updated successfully.");
        }
        else
        {
            Console.WriteLine("Budget not found.");
        }
    }

    public void DeleteBudget(int id)
    {
        Budget budget = Budgets.Find(b => b.BudgetId == id);

        if (budget != null)
        {
            Budgets.Remove(budget);
            Console.WriteLine("Budget deleted successfully.");
        }
        else
        {
            Console.WriteLine("Budget not found.");
        }
    }

    public void CheckBudget(string category, decimal totalExpense, int month, int year)
    {
        Budget budget = Budgets.Find(b =>
            b.CategoryName.Equals(category, StringComparison.OrdinalIgnoreCase)
            && b.Month == month
            && b.Year == year);

        if (budget != null)
        {
            decimal remainingBudget = budget.BudgetLimit - totalExpense;

            decimal percentageUsed =
                (totalExpense / budget.BudgetLimit) * 100;

            Console.WriteLine("\n========== SMART BUDGET ALERT ==========");
            Console.WriteLine("Category: " + category);
            Console.WriteLine("Budget Limit: " + budget.BudgetLimit);
            Console.WriteLine("Total Expense: " + totalExpense);
            Console.WriteLine("Budget Used: " + percentageUsed.ToString("F2") + "%");

            if (totalExpense > budget.BudgetLimit)
            {
                Console.WriteLine("WARNING: Budget exceeded!");
                Console.WriteLine("Exceeded Amount: " +
                    (totalExpense - budget.BudgetLimit));
            }
            else if (percentageUsed >= 80)
            {
                Console.WriteLine("WARNING: You have used 80% or more of your budget!");
                Console.WriteLine("Remaining Budget: " + remainingBudget);
            }
            else
            {
                Console.WriteLine("Good! Your spending is under control.");
                Console.WriteLine("Remaining Budget: " + remainingBudget);
            }

            Console.WriteLine("========================================");
        }
        else
        {
            Console.WriteLine("Budget not found for this category and month.");
        }
    }
}