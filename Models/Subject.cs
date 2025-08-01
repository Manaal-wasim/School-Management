using System;
using System.Collections.Generic;

namespace School.Models;

public partial class Subject
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();

    public virtual ICollection<Teacher> TeachersNavigation { get; set; } = new List<Teacher>();
}
