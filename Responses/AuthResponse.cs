using System.Security;

namespace leetcode.Responses;
public class AuthResponse<T>{
    public bool status { get; set; } = true;
    public string Message { get; set; }
   public string? JwtToken { get; set; }
    static AuthResponse<T> SuccessAuthResponse(bool status, string Message,string JwtToken)
    {
        return new AuthResponse<T>
        {
            this.status = status,
            this.Message = Message,
            this.JwtToken=JwtToken
        };
    }
   static AuthResponse<T> FailedAuthResponse(bool status,string Message){
        return new AuthResponse<T>
        {
            this.status = status,
            this.Message=Message
        };
   }

}
