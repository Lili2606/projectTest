using project.DataLayer.Enums;

namespace project.DataLayer.Models;

public class Student : User
{
    public Student() : base("", "", "", "")
    {
    }
    public Student(string name, string lastName, string mobile, string nationalCode) : base(name, lastName, mobile, nationalCode)
    {
    }
    public Student(string name, string lastName, string mobile, string nationalCode, DateTime birthDate) : this(name, lastName, mobile, nationalCode)
    {
        if (birthDate == DateTime.MinValue)
            throw new Exception("لطفا تاریخ تولد را به صورت کامل و صحیح وارد نمایید.");

        BirthDate = birthDate;
    }

    public string GetInfo()
    {
        return $"دانشجویی با نام: {Name} و نام خانوادگی: {LastName} ثبت شده است.";
    }

    public LastDocumentTypes LastDocument { get; set; }

    public void Register()
    {
    }
}