namespace MimosiGeCore.Domain.Models;

/// <summary>
///     ხელფასის ბრძანების სახე (D223). რიცხვები ბაზაში ინახება (SalaryOrders.OrderType), ამიტომ არ იცვლება
/// </summary>
public enum ESalaryOrderType
{
    /// <summary>
    ///     ყოველთვიური ხელფასის დანიშვნა
    /// </summary>
    Assignment = 1,

    /// <summary>
    ///     დანიშნული ხელფასის მოხსნა
    /// </summary>
    Removal = 2,

    /// <summary>
    ///     მოსწავლის სწავლის საფასურის დაკავება თანამშრომლის ხელფასიდან (AppMimosiGe#14)
    /// </summary>
    TuitionDeduction = 3,

    /// <summary>
    ///     წლიური დაუბეგრავი მინიმუმის დაწესება (AppMimosiGe#17)
    /// </summary>
    TaxFreeMinimum = 4,

    /// <summary>
    ///     დაუბეგრავი მინიმუმის გაუქმება (AppMimosiGe#17)
    /// </summary>
    TaxFreeMinimumCancellation = 5
}
