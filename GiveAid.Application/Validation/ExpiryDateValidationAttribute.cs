using System;
using System.ComponentModel.DataAnnotations;

public class ExpiryDateValidationAttribute : ValidationAttribute
{
    private readonly int _monthsAhead;

    public ExpiryDateValidationAttribute(int monthsAhead = 0)
    {
        _monthsAhead = monthsAhead;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null) return new ValidationResult("Expiry date is required.");

        string expiry = value.ToString()!;
        var parts = expiry.Split('/');
        if (parts.Length != 2) return new ValidationResult("Expiry date must be in MM/YY format.");

        if (!int.TryParse(parts[0], out int month) || month < 1 || month > 12)
            return new ValidationResult("Invalid month in expiry date.");

        if (!int.TryParse(parts[1], out int year))
            return new ValidationResult("Invalid year in expiry date.");

        // Convert YY to 2000+YY
        year += 2000;

        // Last day of expiry month
        var expiryDate = new DateTime(year, month, DateTime.DaysInMonth(year, month));

        // Minimum allowed date = today + _monthsAhead
        var minDate = DateTime.Today.AddMonths(_monthsAhead);

        if (expiryDate < minDate)
            return new ValidationResult($"Expiry date must be at least {_monthsAhead} months from today.");

        return ValidationResult.Success;
    }
}
