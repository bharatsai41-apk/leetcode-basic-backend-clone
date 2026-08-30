using System.Security;

namespace leetcode.Responses;
public class AuthResponse<T>{
    public bool Status { get; set; } = true;
    public string Message { get; set; }
   public string? JwtToken { get; set; }
    static AuthResponse<T> SuccessAuthResponse(bool status, string message,string jwtToken)
    {
        return new AuthResponse<T>
        {
            Status = status,
            Message = message,
            JwtToken=jwtToken
        };
    }
   static AuthResponse<T> FailedAuthResponse(bool status,string message){
        return new AuthResponse<T>
        {
            Status = status,
            Message=message
        };
   }

}
