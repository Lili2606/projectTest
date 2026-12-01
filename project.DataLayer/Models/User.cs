namespace project.DataLayer.Models;

public abstract class User
{
    public User(string name, string lastName, string mobile, string nationalCode)
    {
        //if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(mobile) || string.IsNullOrEmpty(nationalCode))
        //{
        //throw new Exception("لطفا اطلاعات را به صورت کامل وارد نمایید");
        //}
        Name = name;
        LastName = lastName;
        MobileNumber = mobile;
        NationalCode = nationalCode;
    }
    public int Id { get; set; }
    public string Name { get; set; }
    public string LastName { get; set; }
    public string MobileNumber { get; set; }
    public string NationalCode { get; set; }
    public DateTime BirthDate { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime DeletedAt { get; set; }
}