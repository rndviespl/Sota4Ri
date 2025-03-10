using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Sota4Ri.Models;

public partial class PositionAtWork
{
    public int PositionId { get; set; }

    public string Name { get; set; } = null!;

    public int? TypeId { get; set; }

    public decimal? SalaryPerMonth { get; set; }

    [JsonIgnore]
    public virtual TypePosition? Type { get; set; }

    [JsonIgnore]
    public virtual ICollection<Worker> Workers { get; set; } = new List<Worker>();
}
