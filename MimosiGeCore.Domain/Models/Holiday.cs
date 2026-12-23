using System;
using System.ComponentModel.DataAnnotations.Schema;
using BackendCarcass.Domain;

namespace MimosiGeCore.Domain.Models;

/// <summary>
///     არასამუშაო დღე, კვირის გარდა (D224). ყოველწლიური დღე ყოველ წელს მეორდება თარიღის დღესა და თვეზე, ამ თარიღიდან
///     მოქმედების დასასრულამდე, დასასრულის გარეშე კი მუდმივად. მოძრავი მხოლოდ თავისი თარიღია
/// </summary>
public sealed class Holiday : IDataType
{
    /// <summary>
    ///     დასახელება
    /// </summary>
    public required string HolidayName { get; set; }

    /// <summary>
    ///     თარიღი. ყოველწლიურისთვის ის პირველი დღეა, საიდანაც მოქმედებს
    /// </summary>
    public DateTime HolidayDate { get; set; }

    /// <summary>
    ///     ყოველწლიური (ფიქსირებული)
    /// </summary>
    public bool IsYearly { get; set; }

    /// <summary>
    ///     ყოველწლიურის მოქმედების დასასრული (ჩათვლით); ცარიელი: მუდმივად მოქმედებს
    /// </summary>
    public DateTime? ValidTo { get; set; }

    /// <summary>
    ///     ოფიციალური დასვენება (შრომის კოდექსის უქმე დღე)
    /// </summary>
    public bool IsOfficial { get; set; }

    /// <summary>
    ///     ცენტრის („ჩვენი“) დასვენება: ხელფასის სამუშაო დღეებს მხოლოდ ასეთი დღე აკლდება
    /// </summary>
    public bool IsOwn { get; set; } = true;

    public int Id { get; set; }

    [NotMapped] public string? Key => null;

    [NotMapped] public string Name => HolidayName;

    [NotMapped] public int? ParentId => null;

    public bool UpdateTo(IDataType data)
    {
        if (data is not Holiday other)
        {
            return false;
        }

        HolidayName = other.HolidayName;
        HolidayDate = other.HolidayDate;
        IsYearly = other.IsYearly;
        ValidTo = other.ValidTo;
        IsOfficial = other.IsOfficial;
        IsOwn = other.IsOwn;
        return true;
    }

    public dynamic EditFields()
    {
        return new Holiday
        {
            Id = Id,
            HolidayName = HolidayName,
            HolidayDate = HolidayDate,
            IsYearly = IsYearly,
            ValidTo = ValidTo,
            IsOfficial = IsOfficial,
            IsOwn = IsOwn
        };
    }
}
