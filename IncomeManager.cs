using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class IncomeManager
{
    public List<Income> Incomes = new List<Income>();

    public void AddIncome(Income income)
    {
        Incomes.Add(income);
        Console.WriteLine("Income added successfully.");
    }

    public void ViewIncomes()
    {
        if (Incomes.Count == 0)
        {
            Console.WriteLine("No income records found.");
            return;
        }

        foreach (Income income in Incomes)
        {
            income.DisplayTransaction();
            Console.WriteLine("----------------------");
        }
    }

    public void SearchIncome(int id)
    {
        Income income = Incomes.Find(i => i.TransactionId == id);

        if (income != null)
        {
            income.DisplayTransaction();
        }
        else
        {
            Console.WriteLine("Income not found.");
        }
    }

    public void UpdateIncome(int id, Income updatedIncome)
    {
        Income income = Incomes.Find(i => i.TransactionId == id);

        if (income != null)
        {
            income.Description = updatedIncome.Description;
            income.Amount = updatedIncome.Amount;
            income.TransactionDate = updatedIncome.TransactionDate;
            income.Source = updatedIncome.Source;

            Console.WriteLine("Income updated successfully.");
        }
        else
        {
            Console.WriteLine("Income not found.");
        }
    }

    public void DeleteIncome(int id)
    {
        Income income = Incomes.Find(i => i.TransactionId == id);

        if (income != null)
        {
            Incomes.Remove(income);
            Console.WriteLine("Income deleted successfully.");
        }
        else
        {
            Console.WriteLine("Income not found.");
        }
    }

    public decimal GetTotalIncome()
    {
        return Incomes.Sum(i => i.Amount);
    }
}