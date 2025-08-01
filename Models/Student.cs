using System;
using System.Collections.Generic;

namespace School.Models;

public partial class Student
{
    public int Id { get; set; }

    public int Age { get; set; }

    public int ClassId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public virtual Class Class { get; set; } = null!;
}
