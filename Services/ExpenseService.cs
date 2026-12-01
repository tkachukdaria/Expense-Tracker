using ExpenseTracker.Data;
using ExpenseTracker.Models;

namespace ExpenseTracker.Services;

/// <summary>
/// Contains business logic for expense management.
/// </summary>
public class ExpenseService
{
    private readonly JsonDataService _dataService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpenseService"/> class.
    /// </summary>
    /// <param name="dataService">A JSON data service instance.</param>
    public ExpenseService(JsonDataService dataService)
    {
        _dataService = dataService;
    }

    /// <summary>
    /// Adds a new expense.
    /// </summary>
    /// <param name="amount">The expense amount.</param>
    /// <param name="categoryId">The category identifier.</param>
    /// <param name="date">The expense date.</param>
    /// <param name="description">The expense description.</param>
    /// <returns>The created expense.</returns>
    public Expense AddExpense(decimal amount, int categoryId, DateTime date, string description)
    {
        ValidateExpenseInput(amount, categoryId, date, description);

        var categories = _dataService.GetCategories();
        var category = categories.FirstOrDefault(c => c.Id == categoryId);

        if (category is null)
        {
            throw new ArgumentException("Selected category does not exist.");
        }

        var expenses = _dataService.GetExpenses();
        var nextId = expenses.Count == 0 ? 1 : expenses.Max(e => e.Id) + 1;

        var expense = new Expense
        {
            Id = nextId,
            Amount = amount,
            CategoryId = categoryId,
            Date = date,
            Description = description.Trim(),
            CategoryName = category.Name
        };

        expenses.Add(expense);
        _dataService.SaveExpenses(expenses);

        return expense;
    }

    /// <summary>
    /// Updates an existing expense.
    /// </summary>
    /// <param name="id">The expense identifier.</param>
    /// <param name="amount">The new amount.</param>
    /// <param name="categoryId">The new category identifier.</param>
    /// <param name="date">The new expense date.</param>
    /// <param name="description">The new description.</param>
    /// <returns>The updated expense.</returns>
    public Expense UpdateExpense(int id, decimal amount, int categoryId, DateTime date, string description)
    {
        ValidateExpenseInput(amount, categoryId, date, description);

        var expenses = _dataService.GetExpenses();
        var existingExpense = expenses.FirstOrDefault(e => e.Id == id);

        if (existingExpense is null)
        {
            throw new KeyNotFoundException($"Expense with ID {id} was not found.");
        }

        var categories = _dataService.GetCategories();
        var category = categories.FirstOrDefault(c => c.Id == categoryId);

        if (category is null)
        {
            throw new ArgumentException("Selected category does not exist.");
        }

        existingExpense.Amount = amount;
        existingExpense.CategoryId = categoryId;
        existingExpense.Date = date;
        existingExpense.Description = description.Trim();
        existingExpense.CategoryName = category.Name;

        _dataService.SaveExpenses(expenses);
        return existingExpense;
    }

    /// <summary>
    /// Deletes an expense.
    /// </summary>
    /// <param name="id">The expense identifier.</param>
    public void DeleteExpense(int id)
    {
        var expenses = _dataService.GetExpenses();
        var expense = expenses.FirstOrDefault(e => e.Id == id);

        if (expense is null)
        {
            throw new KeyNotFoundException($"Expense with ID {id} was not found.");
        }

        expenses.Remove(expense);
        _dataService.SaveExpenses(expenses);
    }

    /// <summary>
    /// Gets all expenses sorted by date descending.
    /// </summary>
    /// <returns>A list of all expenses.</returns>
    public List<Expense> GetAllExpenses()
    {
        var expenses = _dataService.GetExpenses();
        return expenses.OrderByDescending(e => e.Date).ThenBy(e => e.Id).ToList();
    }

    /// <summary>
    /// Gets all categories.
    /// </summary>
    /// <returns>A list of categories.</returns>
    public List<Category> GetCategories()
    {
        return _dataService.GetCategories();
    }

    /// <summary>
    /// Filters expenses by category and optional date range.
    /// </summary>
    /// <param name="categoryId">The optional category identifier.</param>
    /// <param name="startDate">The optional start date.</param>
    /// <param name="endDate">The optional end date.</param>
    /// <returns>A filtered list of expenses.</returns>
    public List<Expense> FilterExpenses(int? categoryId = null, DateTime? startDate = null, DateTime? endDate = null)
    {
        var expenses = _dataService.GetExpenses();

        var filtered = expenses.AsEnumerable();

        if (categoryId.HasValue)
        {
            filtered = filtered.Where(e => e.CategoryId == categoryId.Value);
        }

        if (startDate.HasValue)
        {
            filtered = filtered.Where(e => e.Date >= startDate.Value.Date);
        }

        if (endDate.HasValue)
        {
            filtered = filtered.Where(e => e.Date <= endDate.Value.Date);
        }

        return filtered.OrderByDescending(e => e.Date).ToList();
    }

    /// <summary>
    /// Gets a summary of total spend and category totals for a month.
    /// </summary>
    /// <param name="month">The target month.</param>
    /// <returns>A summary object.</returns>
    public ExpenseSummary GetMonthlySummary(DateTime month)
    {
        var targetMonth = new DateTime(month.Year, month.Month, 1);
        var nextMonth = targetMonth.AddMonths(1);

        var filtered = _dataService.GetExpenses()
            .Where(e => e.Date >= targetMonth && e.Date < nextMonth)
            .ToList();

        var categoryTotals = filtered
            .GroupBy(e => e.CategoryName)
            .Select(g => new CategorySummary
            {
                CategoryName = g.Key,
                Total = g.Sum(e => e.Amount)
            })
            .OrderByDescending(s => s.Total)
            .ToList();

        return new ExpenseSummary
        {
            Month = targetMonth,
            TotalSpent = filtered.Sum(e => e.Amount),
            CategorySummaries = categoryTotals
        };
    }

    private static void ValidateExpenseInput(decimal amount, int categoryId, DateTime date, string description)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }

        if (categoryId <= 0)
        {
            throw new ArgumentException("A valid category is required.");
        }

        if (description is null || string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description is required.");
        }

        if (description.Trim().Length > 250)
        {
            throw new ArgumentException("Description must be 250 characters or fewer.");
        }

        if (date > DateTime.Today.AddDays(1))
        {
            throw new ArgumentException("Expense date cannot be in the future.");
        }
    }
}

/// <summary>
/// Represents a summary of monthly expenditure totals.
/// </summary>
public class ExpenseSummary
{
    /// <summary>
    /// Gets or sets the month represented by the summary.
    /// </summary>
    public DateTime Month { get; set; }

    /// <summary>
    /// Gets or sets the total monthly spent amount.
    /// </summary>
    public decimal TotalSpent { get; set; }

    /// <summary>
    /// Gets or sets the summary totals per category.
    /// </summary>
    public List<CategorySummary> CategorySummaries { get; set; } = new List<CategorySummary>();
}

/// <summary>
/// Represents totals for a category within a summary.
/// </summary>
public class CategorySummary
{
    /// <summary>
    /// Gets or sets the category name.
    /// </summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the total amount spent in that category.
    /// </summary>
    public decimal Total { get; set; }
}
