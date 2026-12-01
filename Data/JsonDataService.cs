using ExpenseTracker.Models;

namespace ExpenseTracker.Data;

/// <summary>
/// Provides JSON-based persistence for categories and expenses.
/// </summary>
public class JsonDataService
{
    private readonly string _dataDirectory;
    private readonly string _expensesFilePath;
    private readonly string _categoriesFilePath;

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonDataService"/> class.
    /// </summary>
    public JsonDataService()
    {
        var appDirectory = AppContext.BaseDirectory;
        _dataDirectory = Path.Combine(appDirectory, "data");

        if (!Directory.Exists(_dataDirectory))
        {
            Directory.CreateDirectory(_dataDirectory);
        }

        _expensesFilePath = Path.Combine(_dataDirectory, "expenses.json");
        _categoriesFilePath = Path.Combine(_dataDirectory, "categories.json");

        EnsureSeedData();
    }

    /// <summary>
    /// Gets all categories.
    /// </summary>
    /// <returns>A list of categories.</returns>
    public List<Category> GetCategories()
    {
        var categories = ReadJson<List<Category>>(_categoriesFilePath, new List<Category>());

        if (categories.Count == 0)
        {
            categories = SeedCategories();
            SaveCategories(categories);
        }

        return categories;
    }

    /// <summary>
    /// Saves the provided category list.
    /// </summary>
    /// <param name="categories">The categories to persist.</param>
    public void SaveCategories(List<Category> categories)
    {
        WriteJson(_categoriesFilePath, categories);
    }

    /// <summary>
    /// Gets all expenses.
    /// </summary>
    /// <returns>A list of expenses.</returns>
    public List<Expense> GetExpenses()
    {
        return ReadJson<List<Expense>>(_expensesFilePath, new List<Expense>());
    }

    /// <summary>
    /// Saves the provided expenses.
    /// </summary>
    /// <param name="expenses">The expenses to persist.</param>
    public void SaveExpenses(List<Expense> expenses)
    {
        WriteJson(_expensesFilePath, expenses);
    }

    private void EnsureSeedData()
    {
        if (!File.Exists(_categoriesFilePath))
        {
            SaveCategories(SeedCategories());
        }

        if (!File.Exists(_expensesFilePath))
        {
            SaveExpenses(new List<Expense>());
        }
    }

    private List<Category> SeedCategories()
    {
        return new List<Category>
        {
            new Category { Id = 1, Name = "Housing" },
            new Category { Id = 2, Name = "Food" },
            new Category { Id = 3, Name = "Transport" },
            new Category { Id = 4, Name = "Utilities" },
            new Category { Id = 5, Name = "Entertainment" },
            new Category { Id = 6, Name = "Health" },
            new Category { Id = 7, Name = "Shopping" },
            new Category { Id = 8, Name = "Other" }
        };
    }

    private static T ReadJson<T>(string filePath, T defaultValue)
    {
        if (!File.Exists(filePath))
        {
            return defaultValue;
        }

        var json = File.ReadAllText(filePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            return defaultValue;
        }

        return System.Text.Json.JsonSerializer.Deserialize<T>(json) ?? defaultValue;
    }

    private static void WriteJson(string filePath, object value)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(value, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(filePath, json);
    }
}
