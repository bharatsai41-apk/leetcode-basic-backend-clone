namespace leetcode.Models;
public class Submissions
{
    //primary key
    public Guid sub_id { get; set; }
    //foreign key
    public Guid? user_id {  get; set; }
    public User? user { get; set; }
    //properties
    public  DateTime sub_time {  get; set; }
    public int q_id {  get; set; }
    public string q_level {  get; set; }
    public string Verdict {  get; set; }
}