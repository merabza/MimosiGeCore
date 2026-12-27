namespace MimosiGeCore.Domain.Models;

/// <summary>
///     არასამუშაო კვირის დღე ხელფასის დარიცხვის რიცხვის ბრძანებაში (AppMimosiGe#15). ჩანაწერი მხოლოდ იმ დღეს აქვს,
///     რომელიც ოფიციალურად ან ცენტრისთვის არასამუშაოა
/// </summary>
public sealed class SalaryDayOrderWeekDay
{
    /// <summary>
    ///     ბრძანება
    /// </summary>
    public int SalaryDayOrderId { get; set; }

    /// <summary>
    ///     კვირის დღე (WeekDays: 1 = ორშაბათი … 7 = კვირა)
    /// </summary>
    public int WeekDayId { get; set; }

    /// <summary>
    ///     ოფიციალური არასამუშაო დღე: ხელფასი ასეთ დღეს არ გადაირიცხება
    /// </summary>
    public bool IsOfficial { get; set; }

    /// <summary>
    ///     ცენტრის („ჩვენი“) არასამუშაო დღე. მხოლოდ ინახება და იბეჭდება: ხელფასის სამუშაო დღეები თანამშრომლის დანიშვნის
    ///     ბრძანებიდან მოდის (SalaryOrderWeekDay)
    /// </summary>
    public bool IsOwn { get; set; }

    public SalaryDayOrder SalaryDayOrder { get; set; } = null!;
    public WeekDay WeekDay { get; set; } = null!;
}
