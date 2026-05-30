using System.ComponentModel.DataAnnotations;

namespace Finance_tracker.Models;

public class Transaction
{
    public int Id { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public string Currency { get; set; } = string.Empty;

    [Required]
    public decimal Amount { get; set; }

    public string description { get; set; } = string.Empty;

    public string reference { get; set; } = string.Empty;

    public Category? Category { get; set; }

    public Account Account { get; set; }

}

public class Category
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
}

public class Account
{
    public int Id { get; set; }
    public int AccountNumber { get; set; }
    public int Clearing { get; set; }
}
