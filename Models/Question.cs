namespace leetcode.Models;
public class Question
{
    //primary key
    public int QuestionId { get; set; }
    public string Title { get; set; }
    public string Q_level {  get; set; }
    public string Description { get; set; }
    public long Sub_cnt {  get; set; }
    //ToJson()
    public ICollection<string> Tags { get; set; } = new HashSet<string>();
    //foreign relation
    public ICollection<Feedback> feeds { get; set; } = new List<Feedback>();
}