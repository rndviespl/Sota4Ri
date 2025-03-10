using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Sota4Ri.Models;

public partial class Worker
{
    public int WorkerId { get; set; }

    public int PositionId { get; set; }

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Patronymic { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; } = null!;

    public int OfficeId { get; set; }

    [JsonIgnore]
    public virtual Office Office { get; set; } = null!;
    [JsonIgnore]
    public virtual PositionAtWork Position { get; set; } = null!;
}
