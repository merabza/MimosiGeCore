namespace MimosiGeCore.Domain.Models;

/// <summary>
///     ბრძანება, რომლითაც უწყისი დაითვალა (D230): დანიშვნა, რომელმაც უწყისში მდგენელი შექმნა, ან მოხსნა, რომელმაც
///     თავისი დანიშვნის ხელფასი ამ უწყისის თვეში შეამცირა ან გააქრო. ჩანაწერებს უწყისის გამოთვლა წერს. ბრძანება აღარ
///     იცვლება და აღარ იშლება, თუ მისით დათვლილი რომელიმე უწყისის გადარიცხვის თარიღი წარსულშია
/// </summary>
public sealed class SalaryHeaderOrder
{
    /// <summary>
    ///     უწყისი
    /// </summary>
    public int ShId { get; set; }

    /// <summary>
    ///     ბრძანება
    /// </summary>
    public int SalaryOrderId { get; set; }

    public SalaryHeader SalaryHeader { get; set; } = null!;

    public SalaryOrder SalaryOrder { get; set; } = null!;
}
