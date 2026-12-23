using System;
using System.Collections.Generic;

namespace MimosiGeCore.Domain.Models;

/// <summary>
///     ბრძანება კვირის დღეების შესახებ: კვირის რომელი დღეებია დასვენება ოფიციალურად და რომელი ცენტრისთვის. მოქმედებს
///     ამოქმედების თარიღიდან შემდეგი ბრძანების ამოქმედებამდე; პირველ ბრძანებამდე ცენტრის დასვენება მხოლოდ კვირაა
/// </summary>
public sealed class WeekDaysOrder
{
    public int Id { get; set; }

    /// <summary>
    ///     ნომრის წელი: გამოცემის წლის ბოლო ორი ციფრი (2026 → 26)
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
    ///     ამოქმედების თარიღი: პირველი დღე, როცა ბრძანების დღეები მოქმედებს
    /// </summary>
    public DateTime EffectiveDate { get; set; }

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
    ///     კვირის შვიდივე დღე თავისი ნიშნებით
    /// </summary>
    public ICollection<WeekDaysOrderDay> Days { get; set; } = new List<WeekDaysOrderDay>();
}
