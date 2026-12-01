using project.DataLayer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace project.DataLayer.Models;

public class StudentTerm
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; }

    public int TermId { get; set; }
    public Term Term { get; set; }

    public RegistrationStatus RegistrationStatus { get; set; }
    public DateTime RegisterAt { get; set; }
    public decimal PaidAmount { get; set; }
}
