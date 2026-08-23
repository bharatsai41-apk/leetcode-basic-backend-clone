namespace leetcode.Controllers;
using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("/")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult GetHomeDescription()
    {
        return Ok(new { status = true, message = "# Welcome to CodeCraft Engine\r\n\r\nAn advanced, light-weight algorithmic problem-solving ecosystem built on top of a highly optimized relational backend. CodeCraft replicates the classic competitive programming pipeline, allowing users to sharpen their technical skills, evaluate code submissions in real-time, and provide iterative feedback.\r\n\r\n### Key Capabilities\r\n* **Interactive Problem Bank:** Browse and filter algorithmic challenges categorized by dynamic metadata tags and distinct difficulty metrics.\r\n* **Transactional Execution Ledger:** Submit solution scripts and receive instant operational execution evaluations and status verdicts.\r\n* **Account Analytics:** Track historical profile engagement indicators, active submission records, and past problem attempts.\r\n* **Community Feedback Loop:** Review peer feedback arrays and report issues linked directly to individual structural problem blocks.\r\n" });
    }
}