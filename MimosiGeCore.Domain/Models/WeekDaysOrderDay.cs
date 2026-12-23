namespace MimosiGeCore.Domain.Models;

/// <summary>
///     კვირის დღე კვირის დღეების ბრძანებაში: არის თუ არა ის დასვენება ოფიციალურად და ცენტრისთვის
/// </summary>
public sealed class WeekDaysOrderDay
{
    /// <summary>
    ///     ბრძანება
    /// </summary>
    public int WeekDaysOrderId { get; set; }

    /// <summary>
    ///     კვირის დღე (WeekDays: 1 = ორშაბათი … 7 = კვირა)
    /// </summary>
    public int WeekDayId { get; set; }

    /// <summary>
    ///     ოფიციალური დასვენება
    /// </summary>
    public bool IsOfficial { get; set; }

    /// <summary>
    ///     ცენტრის („ჩვენი“) დასვენება
    /// </summary>
    public bool IsOwn { get; set; }

    public WeekDaysOrder WeekDaysOrder { get; set; } = null!;

    public WeekDay WeekDay { get; set; } = null!;
}
