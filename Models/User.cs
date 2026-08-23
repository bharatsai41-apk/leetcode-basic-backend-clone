namespace leetcode.Models;
public class User
{
    public Guid Id { get; set; }
    public string UserName {  get; set; }
    public string Email {  get; set; }
    public string Password { get; set; }
    public bool IsActive {  get; set; }
    public ICollection<Submissions>? submissions { get; set; } = new List<Submissions>();
    public ICollection<Feedback>? Feedbacks { get; set; } = new List<Feedback>();
}