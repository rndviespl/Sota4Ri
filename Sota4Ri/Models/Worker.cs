using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore.Storage.Json;

namespace Sota4Ri.Models
{
    public partial class Worker
    {
        public int WorkerId { get; set; }
        public int PositionId { get; set; }
        public string Surname { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Patronymic { get; set; } = null!;

        [JsonConverter(typeof(CustomDateOnlyConverter))]
        public DateOnly StartDate { get; set; }

        [JsonConverter(typeof(CustomDateOnlyConverter))]
        public DateOnly? EndDate { get; set; }
        public int OfficeId { get; set; }

        [JsonIgnore]
        public virtual Office? Office { get; set; } = null!;

        [JsonIgnore]
        public virtual PositionAtWork? Position { get; set; } = null!;
    }
}
