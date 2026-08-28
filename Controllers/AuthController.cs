namespace leetcode.Controllers;

using System.Threading.Tasks;
using leetcode.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;

[ApiController]
[Route("/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _service;
    public AuthController(AuthService service)
    {
        _service = service;
    }
    [HttpPost("/login")]
    public async Task<IActionResult> LoginAsync([FromBody]LoginDto input)
    {
       bool isSuccess=await _service.LoginAsync(input.email,input.password);
        if (isSuccess)
        {
            return Ok(new { status = true, message = "login successful" });
        }
        return BadRequest(new {status=false,message="email does not exist or password incorrect"});
    }
    [HttpPost("/signup")]
    public async Task<IActionResult> SignUpAsync([FromBody] SignUpDto input)
    {
        var output=await _service.SignUpAsync(input.email,input.password,input.username);
        if (output)
        {
            return Ok(new { status = true, message = "sign up was successful" });
        }
        return BadRequest(new { status = false, message = "email exists" });
    }
    //----------------later to be done-----------------------//
    [HttpPost("/reset")]
    public async Task<IActionResult> ResetPasswordAsync([FromBody] ResetDto input)
    {
        
    }
}