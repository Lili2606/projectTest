namespace project.DataLayer.Models;

public class Term
{ 
    public int Id { get; set; }
    public Course Course { get; set; }
    public string Code { get; set; }
    public decimal Price { get; set; }
}
