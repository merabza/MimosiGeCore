using System;
using System.Collections.Generic;

namespace MimosiGeCore.Domain.Models;

public sealed class SalaryHeader
{
    public int ShId { get; set; }

    /// <summary>
    ///     დარიცხვის თარიღი
    /// </summary>
    public DateTime ShChargeDate { get; set; }

    /// <summary>
    ///     გადარიცხვის თარიღი
    /// </summary>
    public DateTime ShTransferDate { get; set; }

    public ICollection<SalaryLine> SalaryLines { get; set; } = new List<SalaryLine>();

    public ICollection<SalaryPart> SalaryParts { get; set; } = new List<SalaryPart>();

    /// <summary>
    ///     ბრძანებები, რომლებითაც უწყისი დაითვალა (D230)
    /// </summary>
    public ICollection<SalaryHeaderOrder> SalaryHeaderOrders { get; set; } = new List<SalaryHeaderOrder>();
}
