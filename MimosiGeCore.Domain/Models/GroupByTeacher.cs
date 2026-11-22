using System;

namespace MimosiGeCore.Domain.Models;

public sealed class GroupByTeacher
{
    public int Id { get; set; }

    /// <summary>
    ///     ჯგუფი
    /// </summary>
    public int GroupId { get; set; }

    /// <summary>
    ///     მასწავლებელი
    /// </summary>
    public int TeacherContractId { get; set; }

    /// <summary>
    ///     ხელფასის სქემა
    /// </summary>
    public int SalarySchemaId { get; set; }

    /// <summary>
    ///     გააქტიურების თარიღი
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    ///     გაუქმების თარიღი
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    ///     ბრძანების ხაზი, რომელმაც სტრიქონი შექმნა (ჯგუფების რეჟიმში ცარიელია)
    /// </summary>
    public int? GroupOrderTeacherId { get; set; }

    public Group Group { get; set; } = null!;

    public GroupOrderTeacher? GroupOrderTeacher { get; set; }

    public TeacherSalaryScheme SalaryScheme { get; set; } = null!;

    public TeacherContract TeacherContract { get; set; } = null!;
}
