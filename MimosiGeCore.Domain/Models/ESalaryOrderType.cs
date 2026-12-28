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
    TuitionDeduction = 3
}
