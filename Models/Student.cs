namespace ScoutWeb.Models;

public class Student
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Class { get; set; } = string.Empty;
    public string Specialties { get; set; } = string.Empty;
    public string Hobbies { get; set; } = string.Empty;
    public int Age { get; set; }
    public string PhotoUrl { get; set; } = "https://images.unsplash.com/photo-1535713875002-d1d0cf377fde?w=400&h=400&fit=crop";
}
