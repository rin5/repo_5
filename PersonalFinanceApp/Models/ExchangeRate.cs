namespace PersonalFinanceApp.Models;

public class ExchangeRate
{
    public string Currency { get; set; } = string.Empty;
    public decimal RateToVND { get; set; }
    public DateTime UpdatedAt { get; set; }

    public override string ToString() => Currency;
}