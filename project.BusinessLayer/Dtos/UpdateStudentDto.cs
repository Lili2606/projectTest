using System;
using System.Collections.Generic;
using System.Text;

namespace project.BusinessLayer.Dtos;

public sealed class UpdateStudentDto
{
    public string Name { get; set; }
    public string LastName { get; set; }
    public int UserId { get; set; }
}
