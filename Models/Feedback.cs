namespace leetcode.Models;
public class Feedback
{
    public Guid feed_id {  get; set; }
    //foreign key 1
    public int qid {  get; set; }
    public Question? question { get; set; }
    //foreign key 2
    public Guid? user_id { get; set; }
    public User? user { get; set; }
    public DateTime feed_time { get; set; }
    public string Content{  get; set; }    
}