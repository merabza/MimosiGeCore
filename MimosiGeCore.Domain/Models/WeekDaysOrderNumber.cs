namespace MimosiGeCore.Domain.Models;

/// <summary>
///     კვირის დღეების ბრძანებების ნომრების მთვლელი ნომრის წლის მიხედვით. სხვა ბრძანებების მთვლელებისგან ცალკეა; ნომერი
///     თავიდან არასოდეს გამოიყენება, ამიტომ მთვლელს ბრძანების წაშლა არ ეხება
/// </summary>
public sealed class WeekDaysOrderNumber
{
    /// <summary>
    ///     ნომრის წელი: გამოცემის წლის ბოლო ორი ციფრი
    /// </summary>
    public int NumberYear { get; set; }

    /// <summary>
    ///     ბოლოს გაცემული ნომერი
    /// </summary>
    public int LastNumber { get; set; }
}
