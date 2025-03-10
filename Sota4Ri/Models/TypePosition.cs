using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Sota4Ri.Models;

public partial class TypePosition
{
    public int TypeId { get; set; }

    public string Name { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<PositionAtWork> PositionAtWorks { get; set; } = new List<PositionAtWork>();
}
