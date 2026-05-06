using System;
using System.Collections.Generic;

namespace PatientInformationSystem.Entities;

public partial class Users
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;
}
