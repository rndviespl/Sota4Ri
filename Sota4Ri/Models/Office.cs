using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Sota4Ri.Models;

public partial class Office
{
    public int OfficeId { get; set; }

    public string? Town { get; set; }

    public string Address { get; set; } = null!;

    public string? OfficeNum { get; set; }

    public int? WorkersCount { get; set; }

    [JsonIgnore]
    public virtual ICollection<Worker> Workers { get; set; } = new List<Worker>();
}
