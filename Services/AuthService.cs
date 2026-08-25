namespace leetcode.Services;
using leetcode.AppContext;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using leetcode.Models;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
public class AuthService
{
    private readonly AppDbContext _context;
    private readonly IDistributedCache _cache;
    private readonly OtpService _service;
    public AuthService(AppDbContext context,IDistributedCache cache,OtpService service)
    {
        _context = context;
        _cache= cache;
        _service= service;
    }
    //login service
    public async Task<bool> LoginAsync(string email,string password)
    {
        //step 1:check if user mail exists
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email.ToLower());
        if (user == null)
        {
                // Defensive Timing Attack Mitigation: Spend identical CPU cycles even if email doesn't exist
                BCrypt.Verify("dummy_password", "$2a$11$Z4Mda7vX36vX36vX36vX3e1Z1Z1Z1Z1Z1Z1Z1Z1Z1Z1Z1Z1Z1Z1Z.");
                return false;
        }
        //compare and return if both match or not
        return BCrypt.Verify( password, user.Password);
    }
    //signup service
    public async Task<string> SignUpAsync(string email,string password,string username)
    {
        var user=await _context.Users.FirstOrDefaultAsync(s => s.Email == email.ToLower());
        if (user!= null)
        {
            return "email exists,please login";
        }
        string hashedSecurePassword = BCrypt.HashPassword(password);
        var newUser = new User
        {
            Id = Guid.NewGuid(), 
            UserName = username.Trim(),
            Email = email.Trim().ToLowerInvariant(), 
            Password = hashedSecurePassword,
            IsActive = true,
            submissions = new List<Submissions>(),
            Feedbacks = new List<Feedback>()
        };
         _context.Users.Add(newUser);
        await _context.SaveChangesAsync();
        return "signed up successfully";
    }
    //reset password service
    public async Task<string> ResetPasswordRequestAsync(string email) { 
           //check if actually the user exist
           var user=await _context.Users.FirstOrDefaultAsync(u=>u.Email == email.ToLower());
            if (user == null) {
            return "mail doesnt exist,please sign up";
            }
        var status = await _service.OtpServiceAsync(email);
        return status;
    }
    //verify and reset service
    public async Task<string> ResetPasswordService(string email,string otp,string newPassword)
    {
        //send the otp and mail to verify service
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email.ToLower());
        if (user == null)
        {
            return "mail doesnt exist,please sign up";
        }
        var status=await _service.VerifyOtpAsync(email, otp);
        if (!status)
        {
            return "otp entered is incorrect,try again";
        }
        string newHashedPassword=BCrypt.HashPassword(newPassword);
        user.Password = newHashedPassword;
        await _context.SaveChangesAsync();
        return "updated password successfully please login";
    }
}