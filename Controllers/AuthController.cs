namespace leetcode.Controllers;

using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("/auth")]
public class AuthController : ControllerBase
{
    [HttpPost("/login")]
    public async Task<IActionResult> LoginAsync([FromBody]LoginDto input)
    {
       
    }
    [HttpPost("/signup")]
    public async Task<IActionResult> SignUpAsync([FromBody] SignUpDto input)
    {

    }
    [HttpPost("/reset")]
    public async Task<IActionResult> ResetPasswordAsync([FromBody] ResetDto input)
    {

    }
    [HttpPost("/reset/verify-otp")]
    public async Task<IActionResult> ResetOtpAsync()
    {

    }
    [HttpPost("/signup/verify-otp")]
    public async Task<IActionResult> SignUpOtpAsync()
    {

    }
}