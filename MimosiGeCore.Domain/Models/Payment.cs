using System;

namespace MimosiGeCore.Domain.Models;

public sealed class Payment
{
    public int Id { get; set; }

    /// <summary>
    ///     კონტრაქტი
    /// </summary>
    public int StudentContractId { get; set; }

    /// <summary>
    ///     გადახდის თარიღი
    /// </summary>
    public DateTime PayDate { get; set; }

    /// <summary>
    ///     გადახდილი თანხა
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    ///     დოკუმენტი
    /// </summary>
    public string? Document { get; set; }

    /// <summary>
    ///     ბანკის ანგარიში, სადაც შეიტანეს თანხა
    /// </summary>
    public int? BankAccountId { get; set; }

    /// <summary>
    ///     შემოწმებულია
    /// </summary>
    public bool Checked { get; set; }

    /// <summary>
    ///     ბანკის ჩარიცხვა, რომლის განაწილებაცაა ეს გადახდა (D164); ხელით შეყვანილ გადახდას არ აქვს
    /// </summary>
    public int? BankTransactionId { get; set; }

    /// <summary>
    ///     უწყისი, რომლის გამოთვლამაც ეს გადახდა თანამშრომლის ხელფასიდან დააკავა (AppMimosiGe#14); სხვა გადახდას არ აქვს
    /// </summary>
    public int? SalaryHeaderId { get; set; }

    public BankAccount? BankAccount { get; set; }

    public BankTransaction? BankTransaction { get; set; }

    public SalaryHeader? SalaryHeader { get; set; }

    public StudentContract StudentContract { get; set; } = null!;
}
