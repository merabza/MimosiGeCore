using System;

namespace MimosiGeCore.Domain.Models;

/// <summary>
///     ბრძანების მასწავლებლის ხაზი. ჯგუფის მასწავლებლის სტრიქონი, რომელიც ამ ხაზმა შექმნა, მას
///     GroupByTeacher.GroupOrderTeacherId-ით უკავშირდება
/// </summary>
public sealed class GroupOrderTeacher
{
    public int Id { get; set; }

    /// <summary>
    ///     ბრძანება
    /// </summary>
    public int GroupOrderId { get; set; }

    /// <summary>
    ///     მასწავლებელი
    /// </summary>
    public int TeacherContractId { get; set; }

    /// <summary>
    ///     ხელფასის სქემა
    /// </summary>
    public int SalarySchemaId { get; set; }

    /// <summary>
    ///     გააქტიურების თარიღი: მხოლოდ საწყის ბრძანებაში, სხვა ბრძანების სტრიქონი მისი თარიღიდან იწყება
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    ///     გაუქმების თარიღი: მხოლოდ საწყის ბრძანებაში
    /// </summary>
    public DateTime? EndDate { get; set; }

    public GroupOrder GroupOrder { get; set; } = null!;

    public TeacherSalaryScheme SalaryScheme { get; set; } = null!;

    public TeacherContract TeacherContract { get; set; } = null!;
}
