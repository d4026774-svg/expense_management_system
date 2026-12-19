
using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

class Program
{
    static ExpenseManager expenseManager = new ExpenseManager();
    static IncomeManager incomeManager = new IncomeManager();
    static BudgetManager budgetManager = new BudgetManager();
    static ReportManager reportManager = new ReportManager();
    static FileManager fileManager = new FileManager();

    static List<Category> categories = new List<Category>()
    {
        new Category { CategoryId = 1, CategoryName = "Food" },
        new Category { CategoryId = 2, CategoryName = "Transportation" },
        new Category { CategoryId = 3, CategoryName = "Education" },
        new Category { CategoryId = 4, CategoryName = "Shopping" },
        new Category { CategoryId = 5, CategoryName = "Bills" },
        new Category { CategoryId = 6, CategoryName = "Entertainment" },
        new Category { CategoryId = 7, CategoryName = "Healthcare" },
        new Category { CategoryId = 8, CategoryName = "Rent" },
        new Category { CategoryId = 9, CategoryName = "Personal Care" },
        new Category { CategoryId = 10, CategoryName = "Others" }
    };

    static int expenseId = 1;
    static int incomeId = 1;
    static int budgetId = 1;

    static void Main(string[] args)
    {
        expenseManager.Expenses = fileManager.LoadExpenses();
        incomeManager.Incomes = fileManager.LoadIncomes();
        budgetManager.Budgets = fileManager.LoadBudgets();

        if (expenseManager.Expenses.Count > 0)
            expenseId = expenseManager.Expenses.Max(e => e.TransactionId) + 1;

        if (incomeManager.Incomes.Count > 0)
            incomeId = incomeManager.Incomes.Max(i => i.TransactionId) + 1;

        if (budgetManager.Budgets.Count > 0)
            budgetId = budgetManager.Budgets.Max(b => b.BudgetId) + 1;

        int choice;

        do
        {
            Console.WriteLine("\n========== EXPENSE MANAGEMENT SYSTEM ==========");
            Console.WriteLine("1. Add Expense");
            Console.WriteLine("2. View Expenses");
            Console.WriteLine("3. Search Expense");
            Console.WriteLine("4. Update Expense");
            Console.WriteLine("5. Delete Expense");
            Console.WriteLine("6. Add Income");
            Console.WriteLine("7. View Income");
            Console.WriteLine("8. Search Income");
            Console.WriteLine("9. Update Income");
            Console.WriteLine("10. Delete Income");
            Console.WriteLine("11. View Categories");
            Console.WriteLine("12. Add Budget");
            Console.WriteLine("13. View Budgets");
            Console.WriteLine("14. Search Budget");
            Console.WriteLine("15. Update Budget");
            Console.WriteLine("16. Delete Budget");
            Console.WriteLine("17. Check Budget");
            Console.WriteLine("18. Generate Financial Report");
            Console.WriteLine("19. Exit");
            Console.WriteLine("20. Spending Analysis");
            Console.WriteLine("21. Monthly Financial Summary");
            Console.WriteLine("22. Highest Spending Month");
            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Enter a valid number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    AddExpense();
                    break;

                case 2:
                    expenseManager.ViewExpenses();
                    break;

                case 3:
                    Console.Write("Enter Expense ID: ");
                    int searchExpenseId;
                    if (int.TryParse(Console.ReadLine(), out searchExpenseId))
                        expenseManager.SearchExpense(searchExpenseId);
                    else
                        Console.WriteLine("Invalid ID.");
                    break;

                case 4:
                    UpdateExpense();
                    break;

                case 5:
                    Console.Write("Enter Expense ID to delete: ");
                    int deleteExpenseId;
                    if (int.TryParse(Console.ReadLine(), out deleteExpenseId))
                    {
                        expenseManager.DeleteExpense(deleteExpenseId);
                        fileManager.SaveExpenses(expenseManager.Expenses);
                    }
                    else
                        Console.WriteLine("Invalid ID.");
                    break;

                case 6:
                    AddIncome();
                    break;

                case 7:
                    incomeManager.ViewIncomes();
                    break;

                case 8:
                    Console.Write("Enter Income ID: ");
                    int searchIncomeId;
                    if (int.TryParse(Console.ReadLine(), out searchIncomeId))
                        incomeManager.SearchIncome(searchIncomeId);
                    else
                        Console.WriteLine("Invalid ID.");
                    break;

                case 9:
                    UpdateIncome();
                    break;

                case 10:
                    Console.Write("Enter Income ID to delete: ");
                    int deleteIncomeId;
                    if (int.TryParse(Console.ReadLine(), out deleteIncomeId))
                    {
                        incomeManager.DeleteIncome(deleteIncomeId);
                        fileManager.SaveIncomes(incomeManager.Incomes);
                    }
                    else
                        Console.WriteLine("Invalid ID.");
                    break;

                case 11:
                    ViewCategories();
                    break;

                case 12:
                    AddBudget();
                    break;

                case 13:
                    budgetManager.ViewBudgets();
                    break;

                case 14:
                    Console.Write("Enter Budget ID: ");
                    int searchBudgetId;
                    if (int.TryParse(Console.ReadLine(), out searchBudgetId))
                        budgetManager.SearchBudget(searchBudgetId);
                    else
                        Console.WriteLine("Invalid ID.");
                    break;

                case 15:
                    UpdateBudget();
                    break;

                case 16:
                    Console.Write("Enter Budget ID to delete: ");
                    int deleteBudgetId;
                    if (int.TryParse(Console.ReadLine(), out deleteBudgetId))
                    {
                        budgetManager.DeleteBudget(deleteBudgetId);
                        fileManager.SaveBudgets(budgetManager.Budgets);
                    }
                    else
                        Console.WriteLine("Invalid ID.");
                    break;

                case 17:
                    CheckBudget();
                    break;

                case 18:
                    reportManager.GenerateReport(expenseManager, incomeManager);
                    break;

                case 19:
                    fileManager.SaveExpenses(expenseManager.Expenses);
                    fileManager.SaveIncomes(incomeManager.Incomes);
                    fileManager.SaveBudgets(budgetManager.Budgets);
                    Console.WriteLine("Data saved. Thank you!");
                    break;

                case 20:
                    SpendingAnalysis();
                    break;

                case 21:
                    reportManager.GenerateMonthlySummary(expenseManager, incomeManager);
                    break;

                case 22:
                    reportManager.ShowHighestSpendingMonth(expenseManager);
                    break;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }

        } while (choice != 19);
    }

    static void ViewCategories()
    {
        Console.WriteLine("\n========== AVAILABLE CATEGORIES ==========");

        foreach (Category category in categories)
        {
            Console.WriteLine(category.CategoryId + ". " + category.CategoryName);
        }

        Console.WriteLine("==========================================");
    }

    static string SelectCategory()
    {
        ViewCategories();

        int categoryChoice;

        while (true)
        {
            Console.Write("\nSelect category number: ");

            if (int.TryParse(Console.ReadLine(), out categoryChoice))
            {
                Category selectedCategory = categories.FirstOrDefault(
                    c => c.CategoryId == categoryChoice);

                if (selectedCategory != null)
                    return selectedCategory.CategoryName;
            }

            Console.WriteLine("Invalid category. Please select a number from 1 to 10.");
        }
    }

    static void AddExpense()
    {
        Console.WriteLine("\n========== ADD EXPENSE ==========");

        Console.Write("Enter description: ");
        string description = Console.ReadLine();

        decimal amount;
        while (true)
        {
            Console.Write("Enter amount: ");

            if (decimal.TryParse(Console.ReadLine(), out amount) && amount > 0)
                break;

            Console.WriteLine("Enter a valid positive amount.");
        }

        DateTime date;
        while (true)
        {
            Console.Write("Enter date (dd-MM-yyyy): ");

            if (DateTime.TryParseExact(
                Console.ReadLine(),
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
                break;

            Console.WriteLine("Enter date in dd-MM-yyyy format.");
        }

        string categoryName = SelectCategory();

        Expense expense = new Expense
        {
            TransactionId = expenseId++,
            Description = description,
            Amount = amount,
            TransactionDate = date,
            CategoryName = categoryName
        };

        expenseManager.AddExpense(expense);
        fileManager.SaveExpenses(expenseManager.Expenses);

        Console.WriteLine("Expense added successfully!");
    }

    static void UpdateExpense()
    {
        Console.Write("Enter Expense ID to update: ");
        int id;

        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        Expense expense = expenseManager.Expenses.FirstOrDefault(
            e => e.TransactionId == id);

        if (expense == null)
        {
            Console.WriteLine("Expense not found.");
            return;
        }

        Console.Write("Enter new description: ");
        expense.Description = Console.ReadLine();

        decimal amount;
        while (true)
        {
            Console.Write("Enter new amount: ");

            if (decimal.TryParse(Console.ReadLine(), out amount) && amount > 0)
                break;

            Console.WriteLine("Enter a valid positive amount.");
        }

        expense.Amount = amount;

        DateTime date;
        while (true)
        {
            Console.Write("Enter new date (dd-MM-yyyy): ");

            if (DateTime.TryParseExact(
                Console.ReadLine(),
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
                break;

            Console.WriteLine("Enter date in dd-MM-yyyy format.");
        }

        expense.TransactionDate = date;
        expense.CategoryName = SelectCategory();

        fileManager.SaveExpenses(expenseManager.Expenses);
        Console.WriteLine("Expense updated successfully!");
    }

    static void AddIncome()
    {
        Console.WriteLine("\n========== ADD INCOME ==========");

        Console.Write("Enter description: ");
        string description = Console.ReadLine();

        decimal amount;
        while (true)
        {
            Console.Write("Enter amount: ");

            if (decimal.TryParse(Console.ReadLine(), out amount) && amount > 0)
                break;

            Console.WriteLine("Enter a valid positive amount.");
        }

        DateTime date;
        while (true)
        {
            Console.Write("Enter date (dd-MM-yyyy): ");

            if (DateTime.TryParseExact(
                Console.ReadLine(),
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
                break;

            Console.WriteLine("Enter date in dd-MM-yyyy format.");
        }

        Console.Write("Enter income source: ");
        string source = Console.ReadLine();

        Income income = new Income
        {
            TransactionId = incomeId++,
            Description = description,
            Amount = amount,
            TransactionDate = date,
            Source = source
        };

        incomeManager.AddIncome(income);
        fileManager.SaveIncomes(incomeManager.Incomes);

        Console.WriteLine("Income added successfully!");
    }

    static void UpdateIncome()
    {
        Console.Write("Enter Income ID to update: ");
        int id;

        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        Income income = incomeManager.Incomes.FirstOrDefault(
            i => i.TransactionId == id);

        if (income == null)
        {
            Console.WriteLine("Income not found.");
            return;
        }

        Console.Write("Enter new description: ");
        income.Description = Console.ReadLine();

        decimal amount;
        while (true)
        {
            Console.Write("Enter new amount: ");

            if (decimal.TryParse(Console.ReadLine(), out amount) && amount > 0)
                break;

            Console.WriteLine("Enter a valid positive amount.");
        }

        income.Amount = amount;

        DateTime date;
        while (true)
        {
            Console.Write("Enter new date (dd-MM-yyyy): ");

            if (DateTime.TryParseExact(
                Console.ReadLine(),
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
                break;

            Console.WriteLine("Enter date in dd-MM-yyyy format.");
        }

        income.TransactionDate = date;

        Console.Write("Enter new income source: ");
        income.Source = Console.ReadLine();

        fileManager.SaveIncomes(incomeManager.Incomes);
        Console.WriteLine("Income updated successfully!");
    }

    static void AddBudget()
    {
        Console.WriteLine("\n========== ADD BUDGET ==========");

        string categoryName = SelectCategory();

        decimal limit;
        while (true)
        {
            Console.Write("Enter budget limit: ");

            if (decimal.TryParse(Console.ReadLine(), out limit) && limit > 0)
                break;

            Console.WriteLine("Enter a valid positive budget.");
        }

        int month;
        while (true)
        {
            Console.Write("Enter month (1-12): ");

            if (int.TryParse(Console.ReadLine(), out month) &&
                month >= 1 && month <= 12)
                break;

            Console.WriteLine("Enter a valid month.");
        }

        int year;
        while (true)
        {
            Console.Write("Enter year: ");

            if (int.TryParse(Console.ReadLine(), out year) &&
                year > 0)
                break;

            Console.WriteLine("Enter a valid year.");
        }

        Budget budget = new Budget
        {
            BudgetId = budgetId++,
            CategoryName = categoryName,
            BudgetLimit = limit,
            Month = month,
            Year = year
        };

        budgetManager.AddBudget(budget);
        fileManager.SaveBudgets(budgetManager.Budgets);

        Console.WriteLine("Budget added successfully!");
    }

    static void UpdateBudget()
    {
        Console.Write("Enter Budget ID to update: ");
        int id;

        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        Budget budget = budgetManager.Budgets.FirstOrDefault(
            b => b.BudgetId == id);

        if (budget == null)
        {
            Console.WriteLine("Budget not found.");
            return;
        }

        budget.CategoryName = SelectCategory();

        decimal limit;
        while (true)
        {
            Console.Write("Enter new budget limit: ");

            if (decimal.TryParse(Console.ReadLine(), out limit) && limit > 0)
                break;

            Console.WriteLine("Enter a valid positive amount.");
        }

        budget.BudgetLimit = limit;

        Console.Write("Enter new month (1-12): ");
        int month;

        if (!int.TryParse(Console.ReadLine(), out month) ||
            month < 1 || month > 12)
        {
            Console.WriteLine("Invalid month. Budget not updated.");
            return;
        }

        budget.Month = month;

        Console.Write("Enter new year: ");
        int year;

        if (!int.TryParse(Console.ReadLine(), out year) || year <= 0)
        {
            Console.WriteLine("Invalid year. Budget not updated.");
            return;
        }

        budget.Year = year;

        fileManager.SaveBudgets(budgetManager.Budgets);
        Console.WriteLine("Budget updated successfully!");
    }

    static void CheckBudget()
    {
        string categoryName = SelectCategory();

        Console.Write("Enter month (1-12): ");
        int month;

        if (!int.TryParse(Console.ReadLine(), out month) ||
            month < 1 || month > 12)
        {
            Console.WriteLine("Invalid month.");
            return;
        }

        Console.Write("Enter year: ");
        int year;

        if (!int.TryParse(Console.ReadLine(), out year) || year <= 0)
        {
            Console.WriteLine("Invalid year.");
            return;
        }

        decimal totalExpense = expenseManager.Expenses
            .Where(e =>
                e.CategoryName.Equals(categoryName, StringComparison.OrdinalIgnoreCase) &&
                e.TransactionDate.Month == month &&
                e.TransactionDate.Year == year)
            .Sum(e => e.Amount);

        budgetManager.CheckBudget(categoryName, totalExpense, month, year);
    }

    static void SpendingAnalysis()
    {
        Console.Write("Enter month (1-12): ");
        int month;

        if (!int.TryParse(Console.ReadLine(), out month) ||
            month < 1 || month > 12)
        {
            Console.WriteLine("Invalid month.");
            return;
        }

        Console.Write("Enter year: ");
        int year;

        if (!int.TryParse(Console.ReadLine(), out year) || year <= 0)
        {
            Console.WriteLine("Invalid year.");
            return;
        }

        expenseManager.SpendingAnalysis(month, year);
    }
}
