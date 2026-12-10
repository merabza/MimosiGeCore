namespace MimosiGeCore.Domain.Models;

/// <summary>
///     ხელფასის ბრძანებების ნომრების მთვლელი ნომრის წლის მიხედვით (D226). ჯგუფის ბრძანებების მთვლელისგან ცალკეა;
///     ნომერი თავიდან არასოდეს გამოიყენება, ამიტომ მთვლელს ბრძანების წაშლა არ ეხება
/// </summary>
public sealed class SalaryOrderNumber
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
