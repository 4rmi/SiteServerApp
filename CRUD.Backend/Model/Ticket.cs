using System;
using System.Collections.Generic;

namespace CRUD.Backend.Model;

public partial class Ticket
{
    public int Id { get; set; }

    public int Eco { get; set; }

    public string Store { get; set; } = null!;

    public string? Observations { get; set; }

    public string Assignee { get; set; } = null!;

    public DateOnly? OriginDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string Problem { get; set; } = null!;

    public string Solution { get; set; } = null!;

    public string Validation { get; set; } = null!;
}
