namespace MimosiGeCore.Domain.Models;

/// <summary>
///     ბრძანებების ნომრების მთვლელი ნომრის წლის მიხედვით (D192). ნომერი თავიდან არასოდეს გამოიყენება, ამიტომ მთვლელს
///     არც ბრძანების წაშლა ეხება და არც ვიზარდი 2
/// </summary>
public sealed class GroupOrderNumber
{
    /// <summary>
    ///     ნომრის წელი: სასწავლო წლის დაწყების წლის ბოლო ორი ციფრი
    /// </summary>
    public int NumberYear { get; set; }

    /// <summary>
    ///     ბოლოს გაცემული ნომერი
    /// </summary>
    public int LastNumber { get; set; }
}
