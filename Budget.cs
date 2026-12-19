using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Budget
{
    public int BudgetId { get; set; }
    public string CategoryName { get; set; }
    public decimal BudgetLimit { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
}