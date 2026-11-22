using System;
using System.Collections.Generic;

namespace MimosiGeCore.Domain.Models;

/// <summary>
///     ჯგუფის ბრძანება (GROUP_ORDERS.md). ბრძანებების რეჟიმში ჯგუფის ყოველი ცვლილება თარიღიანი, დანომრილი და
///     დასაბეჭდი ბრძანებით კეთდება, ჯგუფის სტრიქონები კი ჯგუფის ყველა ბრძანებიდან ითვლება
/// </summary>
public sealed class GroupOrder
{
    public int Id { get; set; }

    /// <summary>
    ///     ბრძანების ტიპი
    /// </summary>
    public EGroupOrderType OrderType { get; set; }

    /// <summary>
    ///     სასწავლო წელი: ჯგუფის წელი, მისგან მოდის ნომრის წელიც
    /// </summary>
    public int AcademicYearId { get; set; }

    /// <summary>
    ///     ნომრის წელი: სასწავლო წლის დაწყების წლის ბოლო ორი ციფრი (2026–2027 → 26). საწყის ბრძანებას ნომერი არ აქვს
    /// </summary>
    public int? NumberYear { get; set; }

    /// <summary>
    ///     რიგითი ნომერი ნომრის წლის შიგნით
    /// </summary>
    public int? Number { get; set; }

    /// <summary>
    ///     გამოცემის თარიღი: პირველი შენახვის დღე
    /// </summary>
    public DateTime? IssueDate { get; set; }

    /// <summary>
    ///     ბრძანების თარიღი (a): ცვლილება ამ დღიდან მოქმედებს
    /// </summary>
    public DateTime OrderDate { get; set; }

    /// <summary>
    ///     დაპაუზებული შექმნის ბრძანება: მასწავლებელი ან განრიგი აკლია, ჯგუფი ჯერ არ შექმნილა (D186)
    /// </summary>
    public bool IsPaused { get; set; }

    /// <summary>
    ///     ჯგუფი (გადაყვანისას საიდან). დაპაუზებულ შექმნის ბრძანებას ჯერ არ აქვს
    /// </summary>
    public int? GroupId { get; set; }

    /// <summary>
    ///     გადაყვანის სამიზნე ჯგუფი
    /// </summary>
    public int? TargetGroupId { get; set; }

    /// <summary>
    ///     ჯგუფის კოდი (საწყისი და შექმნის ბრძანება)
    /// </summary>
    public string? GroupCode { get; set; }

    /// <summary>
    ///     საგანი (საწყისი და შექმნის ბრძანება)
    /// </summary>
    public int? CourseId { get; set; }

    /// <summary>
    ///     ჯგუფის ზომა (საწყისი და შექმნის ბრძანება)
    /// </summary>
    public int? GroupSizeId { get; set; }

    /// <summary>
    ///     მოსწავლის სტატუსი (საწყისი და შექმნის ბრძანება)
    /// </summary>
    public int? StudentStatusId { get; set; }

    /// <summary>
    ///     ჯგუფის გაუქმების თარიღი (მხოლოდ საწყისი ბრძანება)
    /// </summary>
    public DateTime? VoidDate { get; set; }

    /// <summary>
    ///     ორგანიზაცია: გამოცემისას კონფიგურაციიდან იწერება, რომ ბრძანება ყოველთვის ისე დაიბეჭდოს, როგორც გამოიცა (D193)
    /// </summary>
    public string? OrganizationName { get; set; }

    /// <summary>
    ///     ხელმომწერის თანამდებობა
    /// </summary>
    public string? SignerTitle { get; set; }

    /// <summary>
    ///     ხელმომწერის სახელი და გვარი
    /// </summary>
    public string? SignerName { get; set; }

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

    public AcademicYear AcademicYear { get; set; } = null!;

    public Course? Course { get; set; }

    public Group? Group { get; set; }

    public GroupSize? GroupSize { get; set; }

    public StudentStatus? StudentStatus { get; set; }

    public Group? TargetGroup { get; set; }

    public ICollection<GroupOrderDayTimePlace> GroupOrderDayTimePlaces { get; set; } =
        new List<GroupOrderDayTimePlace>();

    public ICollection<GroupOrderStudent> GroupOrderStudents { get; set; } = new List<GroupOrderStudent>();
    public ICollection<GroupOrderTeacher> GroupOrderTeachers { get; set; } = new List<GroupOrderTeacher>();
}
