namespace MimosiGeCore.Domain.Models;

/// <summary>
///     რომელი თვის ხელფასი ერიცხება დარიცხვის რიცხვში (AppMimosiGe#15). რიცხვები ბაზაში ინახება
///     (SalaryDayOrders.MonthKind), ამიტომ არ იცვლება
/// </summary>
public enum ESalaryMonthKind
{
    /// <summary>
    ///     წინა თვის: 5 დეკემბერს ნოემბრის ხელფასი
    /// </summary>
    Previous = 1,

    /// <summary>
    ///     მიმდინარე (იმავე) თვის. ასეთი დარიცხვა ჯერ არ კეთდება, ამიტომ ბრძანება მისით არ ინახება
    /// </summary>
    Current = 2
}
