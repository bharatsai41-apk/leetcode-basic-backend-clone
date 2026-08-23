namespace leetcode.Controllers;

using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using leetcode.Dtos;
[ApiController]
[Route("question")]
public class QuestionController : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<IActionResult>GetQuestionByIdAsync([FromRoute] int id)
    {

    }
    [HttpPost("search-by-tags")]
    public async Task<IActionResult> GetListOfQuestionsAsync([FromBody] List<string> tags)
    {

    }
    [HttpPost("run/{q_id:int}/{run_id:guid}")]
    public async Task<IActionResult> RunCodeAsync([FromRoute] int q_id,[FromRoute] Guid run_id,[FromBody] CodeDto input)
    {

    }
    [HttpPost("submit/{q_id:int}/{sub_id:guid}")]
    public async Task<IActionResult> SubmitCodeAsync([FromRoute] int q_id, [FromRoute] Guid sub_id, [FromBody] CodeDto input)
    {

    }
}