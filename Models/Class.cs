using System;
using System.Collections.Generic;

namespace School.Models;

public partial class Class
{
    public int Id { get; set; }

    public int Grade { get; set; }

    public string Section { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}
