using System;

namespace MimosiGeCore.Domain.Models;

/// <summary>
///     ბრძანების განრიგის ხაზი. ჯგუფის განრიგის სტრიქონი, რომელიც ამ ხაზმა შექმნა, მას
///     GroupDayTimePlace.GroupOrderDayTimePlaceId-ით უკავშირდება
/// </summary>
public sealed class GroupOrderDayTimePlace
{
    public int Id { get; set; }

    /// <summary>
    ///     ბრძანება
    /// </summary>
    public int GroupOrderId { get; set; }

    /// <summary>
    ///     კვირის დღე
    /// </summary>
    public int WeekDayId { get; set; }

    /// <summary>
    ///     გაკვეთილის დაწყების დრო
    /// </summary>
    public int LessonStartTimeId { get; set; }

    /// <summary>
    ///     საათები
    /// </summary>
    public float HoursCount { get; set; }

    /// <summary>
    ///     ოთახი
    /// </summary>
    public int RoomId { get; set; }

    /// <summary>
    ///     გააქტიურების თარიღი: მხოლოდ საწყის ბრძანებაში, სხვა ბრძანების სტრიქონი მისი თარიღიდან იწყება
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    ///     გაუქმების თარიღი: მხოლოდ საწყის ბრძანებაში
    /// </summary>
    public DateTime? EndDate { get; set; }

    public GroupOrder GroupOrder { get; set; } = null!;

    public LessonStartTime LessonStartTime { get; set; } = null!;

    public Room Room { get; set; } = null!;

    public WeekDay WeekDay { get; set; } = null!;
}
