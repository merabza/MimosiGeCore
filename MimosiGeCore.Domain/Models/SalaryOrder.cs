using System;
using System.Collections.Generic;

namespace MimosiGeCore.Domain.Models;

/// <summary>
///     ხელფასის ბრძანება (D223): ყოველთვიური ხელფასის დანიშვნა ან დანიშნული ხელფასის მოხსნა. დანიშვნის ხელფასს
///     უწყისის გამოთვლა მდგენელად წერს (SalaryPart.SalaryOrderId), მოხსნა კი მას თავისი თარიღიდან წყვეტს
/// </summary>
public sealed class SalaryOrder
{
    public int Id { get; set; }

    /// <summary>
    ///     ბრძანების სახე
    /// </summary>
    public ESalaryOrderType OrderType { get; set; }

    /// <summary>
    ///     ნომრის წელი: გამოცემის წლის ბოლო ორი ციფრი (2026 → 26, D226)
    /// </summary>
    public int NumberYear { get; set; }

    /// <summary>
    ///     რიგითი ნომერი ნომრის წლის შიგნით
    /// </summary>
    public int Number { get; set; }

    /// <summary>
    ///     გამოცემის თარიღი: პირველი შენახვის დღე
    /// </summary>
    public DateTime IssueDate { get; set; }

    /// <summary>
    ///     დანიშვნისას ამოქმედების თარიღი (პირველი ანაზღაურებადი დღე), მოხსნისას პირველი დღე ხელფასის გარეშე
    /// </summary>
    public DateTime OrderDate { get; set; }

    /// <summary>
    ///     თანამშრომელი (მოხსნისას მისი დანიშვნის თანამშრომელი)
    /// </summary>
    public int TeacherContractId { get; set; }

    /// <summary>
    ///     მოხსნის ბრძანებაში: დანიშვნა, რომლის ხელფასიც იხსნება. ერთ დანიშვნას ერთი მოხსნა აქვს
    /// </summary>
    public int? AssignmentOrderId { get; set; }

    /// <summary>
    ///     ხელფასის სახე (დანიშვნა): მდგენელის ტიპი, რომლითაც ხელფასი უწყისში იწერება (D227)
    /// </summary>
    public int? SalaryPartTypeId { get; set; }

    /// <summary>
    ///     დარიცხული ხელფასი (დანიშვნა)
    /// </summary>
    public decimal? GrossAmount { get; set; }

    /// <summary>
    ///     საპენსიო 2% (დანიშვნა)
    /// </summary>
    public decimal? Pension2 { get; set; }

    /// <summary>
    ///     საშემოსავლო (დანიშვნა)
    /// </summary>
    public decimal? IncomeTax { get; set; }

    /// <summary>
    ///     ხელზე ასაღები (დანიშვნა)
    /// </summary>
    public decimal? NetAmount { get; set; }

    /// <summary>
    ///     სწავლის საფასურის ბრძანებაში: მოსწავლის კონტრაქტი (AppMimosiGe#14)
    /// </summary>
    public int? StudentContractId { get; set; }

    /// <summary>
    ///     სწავლის საფასურის ბრძანებაში: საფასურის რამდენ პროცენტს ფარავს ცენტრი (0–100)
    /// </summary>
    public decimal? FundingPercent { get; set; }

    /// <summary>
    ///     სწავლის საფასურის ბრძანებაში: ბოლო დღე, როცა ბრძანება მოქმედებს. ცარიელი: კონტრაქტის სასწავლო წლის ბოლომდე
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    ///     დაუბეგრავი მინიმუმის ბრძანებაში: წლის განმავლობაში რა თანხა არ იბეგრება საშემოსავლოთი (AppMimosiGe#17)
    /// </summary>
    public decimal? TaxFreeAmount { get; set; }

    /// <summary>
    ///     ორგანიზაცია: გამოცემისას კონფიგურაციიდან იწერება, რომ ბრძანება ყოველთვის ისე დაიბეჭდოს, როგორც გამოიცა
    /// </summary>
    public required string OrganizationName { get; set; }

    /// <summary>
    ///     ხელმომწერის თანამდებობა
    /// </summary>
    public required string SignerTitle { get; set; }

    /// <summary>
    ///     ხელმომწერის სახელი და გვარი
    /// </summary>
    public required string SignerName { get; set; }

    /// <summary>
    ///     შემქმნელი მომხმარებელი
    /// </summary>
    public required string CreatedByUserName { get; set; }

    /// <summary>
    ///     შექმნის დრო
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    ///     ბოლოს შემცვლელი მომხმარებელი
    /// </summary>
    public string? ChangedByUserName { get; set; }

    /// <summary>
    ///     ბოლო შეცვლის დრო
    /// </summary>
    public DateTime? ChangedAt { get; set; }

    public TeacherContract TeacherContract { get; set; } = null!;

    public SalaryPartType? SalaryPartType { get; set; }

    public StudentContract? StudentContract { get; set; }

    public SalaryOrder? AssignmentOrder { get; set; }

    /// <summary>
    ///     დანიშვნის მოხსნის ბრძანება, თუ აქვს
    /// </summary>
    public SalaryOrder? RemovalOrder { get; set; }

    /// <summary>
    ///     თანამშრომლის სამუშაო კვირის დღეები (დანიშვნა)
    /// </summary>
    public ICollection<SalaryOrderWeekDay> SalaryOrderWeekDays { get; set; } = new List<SalaryOrderWeekDay>();

    public ICollection<SalaryPart> SalaryParts { get; set; } = new List<SalaryPart>();

    public ICollection<SalaryHeaderOrder> SalaryHeaderOrders { get; set; } = new List<SalaryHeaderOrder>();
}
