namespace MimosiGeCore.Domain.Models;

public sealed class SalaryPart
{
    public int SpId { get; set; }

    /// <summary>
    ///     სათაურის იდენტიფიკატორი
    /// </summary>
    public int ShId { get; set; }

    /// <summary>
    ///     თანამშრომელი
    /// </summary>
    public int TeacherContractId { get; set; }

    /// <summary>
    ///     ხელფასის მდგენელის ტიპი
    /// </summary>
    public int? SalaryPartTypeId { get; set; }

    /// <summary>
    ///     თანხა (გამოქვითვაც დადებითი რიცხვით იწერება)
    /// </summary>
    public decimal SpAmount { get; set; }

    /// <summary>
    ///     დანიშვნის ბრძანება, რომლის ხელფასიც უწყისის გამოთვლამ ამ მდგენელად ჩაწერა (D227). ხელით შეტანილ მდგენელს არ
    ///     აქვს
    /// </summary>
    public int? SalaryOrderId { get; set; }

    public SalaryHeader SalaryHeader { get; set; } = null!;

    public SalaryOrder? SalaryOrder { get; set; }

    public SalaryPartType? SalaryPartType { get; set; }

    public TeacherContract TeacherContract { get; set; } = null!;
}
