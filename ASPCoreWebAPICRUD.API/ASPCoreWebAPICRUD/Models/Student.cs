using System;
using System.Collections.Generic;

namespace ASPCoreWebAPICRUD.Models
{
    public partial class Student
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = null!;
        public string? StudentGender { get; set; }
        public int? Age { get; set; }
        public string? Standard { get; set; }
        public string? Father { get; set; }
    }
}
