namespace MimosiGeCore.Domain.Models;

/// <summary>
///     თანამშრომლის სამუშაო კვირის დღე ხელფასის დანიშვნის ბრძანებაში (AppMimosiGe#16). ჩანაწერი მხოლოდ სამუშაო დღეს
///     აქვს; დანარჩენი დღეები ამ თანამშრომლისთვის არასამუშაოა
/// </summary>
public sealed class SalaryOrderWeekDay
{
    /// <summary>
    ///     დანიშვნის ბრძანება
    /// </summary>
    public int SalaryOrderId { get; set; }

    /// <summary>
    ///     სამუშაო კვირის დღე (WeekDays: 1 = ორშაბათი … 7 = კვირა)
    /// </summary>
    public int WeekDayId { get; set; }

    public SalaryOrder SalaryOrder { get; set; } = null!;

    public WeekDay WeekDay { get; set; } = null!;
}
