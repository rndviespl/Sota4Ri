using System;
using System.Collections.Generic;

namespace Sota4Ri.Models;

public partial class WorkShift
{
    public int WorkShiftId { get; set; }

    public int WorkerId { get; set; }

    public DateTime? StartShift { get; set; }

    public DateTime? EndShift { get; set; }

    public string? DescriptionManualEntry { get; set; }

    public DateTime ScheduledStartShift { get; set; }

    public DateTime ScheduledEndShift { get; set; }

    public sbyte IsCompleted { get; set; }

    public sbyte IsStarted { get; set; }
}
