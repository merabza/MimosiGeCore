using System;

namespace MimosiGeCore.Domain.Models;

/// <summary>
///     ბრძანების მოსწავლის ხაზი. ჯგუფის მოსწავლის სტრიქონი, რომელიც ამ ხაზმა შექმნა, მას
///     GroupByStudent.GroupOrderStudentId-ით უკავშირდება. გაყვანის ბრძანებაში (4) ტარიფი ცარიელია
/// </summary>
public sealed class GroupOrderStudent
{
    public int Id { get; set; }

    /// <summary>
    ///     ბრძანება
    /// </summary>
    public int GroupOrderId { get; set; }

    /// <summary>
    ///     მოსწავლე
    /// </summary>
    public int StudentContractId { get; set; }

    /// <summary>
    ///     4 კვირაში საათების რაოდენობა: 4 × კოეფიციენტი × განრიგის კვირის საათები (D187)
    /// </summary>
    public float? FourWeekHours { get; set; }

    /// <summary>
    ///     4 კვირაში გადასახადი
    /// </summary>
    public decimal? FourWeekFee { get; set; }

    /// <summary>
    ///     ერთი საათის ღირებულება
    /// </summary>
    public decimal? OneHourFee { get; set; }

    /// <summary>
    ///     საათის კოეფიციენტი
    /// </summary>
    public float? HoursCoefficient { get; set; }

    /// <summary>
    ///     შენიშვნა
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    ///     გააქტიურების თარიღი: მხოლოდ საწყის ბრძანებაში, სხვა ბრძანების სტრიქონი მისი თარიღიდან იწყება
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    ///     გაუქმების თარიღი: მხოლოდ საწყის ბრძანებაში
    /// </summary>
    public DateTime? EndDate { get; set; }

    public GroupOrder GroupOrder { get; set; } = null!;

    public StudentContract StudentContract { get; set; } = null!;
}
