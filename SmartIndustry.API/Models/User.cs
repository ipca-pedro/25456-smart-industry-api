using System;
using System.Collections.Generic;

namespace SmartIndustry.API.Models;

public partial class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Passwordhash { get; set; } = null!;

    public string? Role { get; set; }

    public DateTime? Createdat { get; set; }
}
