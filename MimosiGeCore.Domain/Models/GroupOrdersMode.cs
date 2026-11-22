using System;

namespace MimosiGeCore.Domain.Models;

/// <summary>
///     პროგრამის რეჟიმი (D183): ჯგუფების ან ბრძანებების. ცხრილში მხოლოდ ერთი სტრიქონია (SingleRowId); სტრიქონის
///     არქონა ჯგუფების რეჟიმს ნიშნავს. რეჟიმს მხოლოდ ვიზარდები ცვლის (D194, D195)
/// </summary>
public sealed class GroupOrdersMode
{
    public const int SingleRowId = 1;

    public int Id { get; set; }

    /// <summary>
    ///     ბრძანებების რეჟიმი: ჯგუფი მხოლოდ ბრძანებით იცვლება
    /// </summary>
    public bool IsOrdersMode { get; set; }

    /// <summary>
    ///     ბრძანებებზე გადასვლის დღე (D0): ახალი წესები ამ დღიდან მოწმდება (D194)
    /// </summary>
    public DateTime? TransitionDate { get; set; }

    /// <summary>
    ///     მომხმარებელი, რომელმაც რეჟიმი ბოლოს გადართო
    /// </summary>
    public string? SwitchedByUserName { get; set; }

    /// <summary>
    ///     რეჟიმის ბოლო გადართვის დრო
    /// </summary>
    public DateTime? SwitchedAt { get; set; }
}
