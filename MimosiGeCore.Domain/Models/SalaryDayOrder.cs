using System;
using System.Collections.Generic;

namespace MimosiGeCore.Domain.Models;

/// <summary>
///     ბრძანება „ხელფასის დარიცხვის რიცხვი“ (AppMimosiGe#15): ყოველთვიურად რომელ რიცხვში ერიცხებათ თანამშრომლებს
///     ხელფასი და კვირის რომელი დღეებია არასამუშაო. მოქმედებს თავისი თარიღიდან შემდეგ ასეთ ბრძანებამდე. ნომერი
///     ხელფასის სხვა ბრძანებებთან (SalaryOrder) საერთო მთვლელიდან ეძლევა (SalaryOrderNumber)
/// </summary>
public sealed class SalaryDayOrder
{
    public int Id { get; set; }

    /// <summary>
    ///     ნომრის წელი: გამოცემის წლის ბოლო ორი ციფრი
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
    ///     თარიღი, რომლიდანაც ბრძანება მოქმედებს
    /// </summary>
    public DateTime OrderDate { get; set; }

    /// <summary>
    ///     ხელფასის დარიცხვის რიცხვი (1–31); უფრო მოკლე თვეში თვის ბოლო დღე
    /// </summary>
    public int SalaryDay { get; set; }

    /// <summary>
    ///     რომელი თვის ხელფასი ერიცხება
    /// </summary>
    public ESalaryMonthKind MonthKind { get; set; }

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

    /// <summary>
    ///     არასამუშაო კვირის დღეები, ოფიციალური და ცენტრის
    /// </summary>
    public ICollection<SalaryDayOrderWeekDay> SalaryDayOrderWeekDays { get; set; } = new List<SalaryDayOrderWeekDay>();
}
