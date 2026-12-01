using ExpenseTracker.Data;
using ExpenseTracker.Models;
using ExpenseTracker.Services;

namespace ExpenseTracker;

/// <summary>
/// Console menu entry point for the Expense Tracker application.
/// </summary>
public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var dataService = new JsonDataService();
        var expenseService = new ExpenseService(dataService);

        while (true)
        {
            Console.Clear();
            DisplayHeader();

            Console.WriteLine("1. Add Expense");
            Console.WriteLine("2. View Expenses");
            Console.WriteLine("3. Filter Expenses");
            Console.WriteLine("4. Edit Expense");
            Console.WriteLine("5. Delete Expense");
            Console.WriteLine("6. View Monthly Summary");
            Console.WriteLine("0. Exit");
            Console.WriteLine();
            Console.Write("Select an option: ");

            var option = Console.ReadLine();

            try
            {
                switch (option)
                {
                    case "1":
                        AddExpenseFlow(expenseService);
                        break;
                    case "2":
                        ViewExpenses(expenseService.GetAllExpenses());
                        break;
                    case "3":
                        FilterExpensesFlow(expenseService);
                        break;
                    case "4":
                        EditExpenseFlow(expenseService);
                        break;
                    case "5":
                        DeleteExpenseFlow(expenseService);
                        break;
                    case "6":
                        MonthlySummaryFlow(expenseService);
                        break;
                    case "0":
                        Console.WriteLine("Thank you for using Expense Tracker.");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please choose a menu item from the list.");
                        Pause();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Pause();
            }
        }
    }

    private static void DisplayHeader()
    {
        Console.WriteLine("===========================================");
        Console.WriteLine("           Expense Tracker");
        Console.WriteLine("===========================================");
        Console.WriteLine();
    }

    private static void AddExpenseFlow(ExpenseService expenseService)
    {
        Console.Clear();
        DisplayHeader();
        Console.WriteLine("Add Expense");
        Console.WriteLine("-----------");

        var categories = expenseService.GetCategories();
        ShowCategories(categories);

        Console.Write("Enter category ID: ");
        var categoryId = ParseInt(Console.ReadLine(), "Category ID");

        Console.Write("Enter amount: ");
        var amount = ParseDecimal(Console.ReadLine(), "Amount");

        Console.Write("Enter date (yyyy-MM-dd): ");
        var date = ParseDate(Console.ReadLine(), "Expense date");

        Console.Write("Enter description: ");
        var description = Console.ReadLine() ?? string.Empty;

        var expense = expenseService.AddExpense(amount, categoryId, date, description);

        Console.WriteLine();
        Console.WriteLine("Expense added successfully.");
        Console.WriteLine($"ID: {expense.Id}, Amount: {expense.Amount:C}, Category: {expense.CategoryName}, Date: {expense.Date:yyyy-MM-dd}, Description: {expense.Description}");
        Pause();
    }

    private static void ViewExpenses(List<Expense> expenses)
    {
        Console.Clear();
        DisplayHeader();
        Console.WriteLine("All Expenses");
        Console.WriteLine("------------");
        Console.WriteLine();

        if (expenses.Count == 0)
        {
            Console.WriteLine("No expenses found.");
            Pause();
            return;
        }

        PrintExpenseTable(expenses);
        Pause();
    }

    private static void FilterExpensesFlow(ExpenseService expenseService)
    {
        Console.Clear();
        DisplayHeader();
        Console.WriteLine("Filter Expenses");
        Console.WriteLine("---------------");

        Console.Write("Filter by category ID? (leave blank for all): ");
        var categoryText = Console.ReadLine();

        int? categoryId = null;
        if (!string.IsNullOrWhiteSpace(categoryText))
        {
            categoryId = ParseInt(categoryText, "Category ID");
        }

        Console.Write("Start date (yyyy-MM-dd, leave blank for all): ");
        var startText = Console.ReadLine();
        DateTime? startDate = null;
        if (!string.IsNullOrWhiteSpace(startText))
        {
            startDate = ParseDate(startText, "Start date");
        }

        Console.Write("End date (yyyy-MM-dd, leave blank for all): ");
        var endText = Console.ReadLine();
        DateTime? endDate = null;
        if (!string.IsNullOrWhiteSpace(endText))
        {
            endDate = ParseDate(endText, "End date");
        }

        var filtered = expenseService.FilterExpenses(categoryId, startDate, endDate);
        ViewExpenses(filtered);
    }

    private static void EditExpenseFlow(ExpenseService expenseService)
    {
        Console.Clear();
        DisplayHeader();
        Console.WriteLine("Edit Expense");
        Console.WriteLine("------------");

        var expenses = expenseService.GetAllExpenses();
        if (expenses.Count == 0)
        {
            Console.WriteLine("No expenses available to edit.");
            Pause();
            return;
        }

        PrintExpenseTable(expenses);

        Console.Write("Enter expense ID to edit: ");
        var id = ParseInt(Console.ReadLine(), "Expense ID");

        var existing = expenses.FirstOrDefault(e => e.Id == id);
        if (existing is null)
        {
            Console.WriteLine($"Expense ID {id} was not found.");
            Pause();
            return;
        }

        Console.WriteLine("Update fields:");
        Console.WriteLine($"Current Category ID: {existing.CategoryId}");
        Console.WriteLine($"Current Amount: {existing.Amount}");
        Console.WriteLine($"Current Date: {existing.Date:yyyy-MM-dd}");
        Console.WriteLine($"Current Description: {existing.Description}");

        Console.Write("New category ID: ");
        var categoryId = ParseInt(Console.ReadLine(), "Category ID");

        Console.Write("New amount: ");
        var amount = ParseDecimal(Console.ReadLine(), "Amount");

        Console.Write("New date (yyyy-MM-dd): ");
        var date = ParseDate(Console.ReadLine(), "Expense date");

        Console.Write("New description: ");
        var description = Console.ReadLine() ?? string.Empty;

        var updated = expenseService.UpdateExpense(id, amount, categoryId, date, description);

        Console.WriteLine();
        Console.WriteLine("Expense updated successfully.");
        Console.WriteLine($"ID: {updated.Id}, Amount: {updated.Amount:C}, Category: {updated.CategoryName}, Date: {updated.Date:yyyy-MM-dd}, Description: {updated.Description}");
        Pause();
    }

    private static void DeleteExpenseFlow(ExpenseService expenseService)
    {
        Console.Clear();
        DisplayHeader();
        Console.WriteLine("Delete Expense");
        Console.WriteLine("--------------");

        var expenses = expenseService.GetAllExpenses();
        if (expenses.Count == 0)
        {
            Console.WriteLine("No expenses available to delete.");
            Pause();
            return;
        }

        PrintExpenseTable(expenses);

        Console.Write("Enter expense ID to delete: ");
        var id = ParseInt(Console.ReadLine(), "Expense ID");

        expenseService.DeleteExpense(id);
        Console.WriteLine($"Expense ID {id} deleted successfully.");
        Pause();
    }

    private static void MonthlySummaryFlow(ExpenseService expenseService)
    {
        Console.Clear();
        DisplayHeader();
        Console.WriteLine("Monthly Summary");
        Console.WriteLine("---------------");

        Console.Write("Enter month (yyyy-MM): ");
        var monthText = Console.ReadLine() ?? string.Empty;

        DateTime month;
        if (!DateTime.TryParseExact(monthText, "yyyy-MM", null, System.Globalization.DateTimeStyles.None, out month))
        {
            Console.WriteLine("Invalid month format. Use yyyy-MM");
            Pause();
            return;
        }

        var summary = expenseService.GetMonthlySummary(month);

        Console.WriteLine();
        Console.WriteLine($"Summary for {summary.Month:yyyy-MM}");
        Console.WriteLine($"Total spent: {summary.TotalSpent:C}");
        Console.WriteLine();

        if (summary.CategorySummaries.Count == 0)
        {
            Console.WriteLine("No expenses for this month.");
        }
        else
        {
            Console.WriteLine("Category totals:");
            foreach (var category in summary.CategorySummaries)
            {
                Console.WriteLine($"- {category.CategoryName}: {category.Total:C}");
            }
        }

        Pause();
    }

    private static void ShowCategories(List<Category> categories)
    {
        Console.WriteLine("Available categories:");
        foreach (var category in categories)
        {
            Console.WriteLine($"{category.Id}. {category.Name}");
        }
        Console.WriteLine();
    }

    private static void PrintExpenseTable(List<Expense> expenses)
    {
        Console.WriteLine(String.Format("{0,-5} | {1,-12} | {2,-12} | {3,-10} | {4}", "ID", "Date", "Category", "Amount", "Description"));
        Console.WriteLine(new string('-', 70));

        foreach (var expense in expenses)
        {
            Console.WriteLine(String.Format("{0,-5} | {1,-12} | {2,-12} | {3,-10:C} | {4}",
                expense.Id,
                expense.Date.ToString("yyyy-MM-dd"),
                expense.CategoryName,
                expense.Amount,
                expense.Description));
        }
    }

    private static int ParseInt(string? value, string fieldName)
    {
        if (!int.TryParse(value, out var result))
        {
            throw new ArgumentException($"{fieldName} must be a valid integer.");
        }

        return result;
    }

    private static decimal ParseDecimal(string? value, string fieldName)
    {
        if (!decimal.TryParse(value, out var result))
        {
            throw new ArgumentException($"{fieldName} must be a valid number.");
        }

        return result;
    }

    private static DateTime ParseDate(string? value, string fieldName)
    {
        if (!DateTime.TryParse(value, out var result))
        {
            throw new ArgumentException($"{fieldName} must be a valid date.");
        }

        return result.Date;
    }

    private static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}
