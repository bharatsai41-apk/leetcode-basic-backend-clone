namespace leetcode.Responses;

using System.Collections.Generic;
public class QuestionResponse<T>{
    public bool Status{ get; set; }
    public int? QuestionId { get; set; }
    public string? Description { get; set; }
    public string Message { get; set; }
    public T? Tags { get; set; }
    public static QuestionResponse<T> SuccessQuestionResponse(bool status,int questionId,string description,string message,T tags){
        return new QuestionResponse<T>
        {
            Status = status,
            QuestionId = questionId,
            Description = description,
            Message = message,
            Tags=tags
        };
    }
    public static QuestionResponse<T> FailedQuestionResponse(bool status,int questionId,string message){
        return new QuestionResponse<T>
        {
            Status = status,
            QuestionId = questionId,
            Message = message,
            Tags=default
        };
    }
}
