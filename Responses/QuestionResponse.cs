namespace leetcode.Responses;

using System.Collections.Generic;
public class QuestionResponse<T>{
    public bool status{ get; set; }
    public int? QuestionId { get; set; }
    public string? Description { get; set; }
    public string Message { get; set; }
    public T? Tags { get; set; }
    static QuestionResponse<T> SuccessQuestionResponse(bool status,int QuestionId,string Description,string Message,HashSet<string> Tags){
        return new QuestionResponse<T>
        {
            this.status = status,
            this.QuestionId = QuestionId,
            this.Description = Description,
            this.Message = Message,
            this.Tags=Tags
        };
    }
    static QuestionResponse<T> FailedQuestionResponse(bool status,int QuestionId,string Message){
        return new QuestionResponse<T>
        {
            this.status = status,
            this.QuestionId = QuestionId,
            this.Message = Message,
        };
    }
}
