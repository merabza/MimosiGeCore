namespace MimosiGeCore.Domain.Models;

/// <summary>
///     ჯგუფის ბრძანების ტიპი (GROUP_ORDERS.md §4). რიცხვები ბაზაში ინახება (GroupOrders.OrderType), ამიტომ არ იცვლება
/// </summary>
public enum EGroupOrderType
{
    /// <summary>
    ///     საწყისი მდგომარეობა: ჯგუფის ველები და ყველა სტრიქონი თარიღებით. მხოლოდ ვიზარდი 1 ქმნის (D196)
    /// </summary>
    Initial = 0,

    /// <summary>
    ///     ჯგუფის შექმნა
    /// </summary>
    CreateGroup = 1,

    /// <summary>
    ///     მასწავლებლის შეცვლა
    /// </summary>
    ChangeTeacher = 2,

    /// <summary>
    ///     მოსწავლეების დამატება
    /// </summary>
    AddStudents = 3,

    /// <summary>
    ///     მოსწავლეების გაყვანა
    /// </summary>
    RemoveStudents = 4,

    /// <summary>
    ///     მოსწავლეების გადაყვანა სხვა ჯგუფში
    /// </summary>
    TransferStudents = 5,

    /// <summary>
    ///     განრიგის შეცვლა (კვირის საათების ჯამი იგივე რჩება)
    /// </summary>
    ChangeSchedule = 6,

    /// <summary>
    ///     ჯგუფის დახურვა
    /// </summary>
    CloseGroup = 7,

    /// <summary>
    ///     მოსწავლის საფასურის შეცვლა
    /// </summary>
    ChangeStudentFees = 8,

    /// <summary>
    ///     მასწავლებლის ხელფასის სქემის შეცვლა
    /// </summary>
    ChangeSalaryScheme = 9,

    /// <summary>
    ///     კვირის საათების შეცვლა
    /// </summary>
    ChangeWeeklyHours = 10
}
