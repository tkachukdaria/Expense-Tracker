namespace ExpenseTracker.Models;

/// <summary>
/// Represents a single personal expense entry.
/// </summary>
public class Expense
{
    /// <summary>
    /// Gets or sets the unique expense identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the expense amount.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Gets or sets the category identifier.
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Gets or sets the expense date.
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Gets or sets the expense description.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the associated category name.
    /// </summary>
    public string CategoryName { get; set; } = string.Empty;
}
