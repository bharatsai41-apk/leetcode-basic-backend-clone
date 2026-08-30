namespace leetcode.Services;

using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using AppContext;
public class QuestionService
{
    private readonly IDistributedCache _cache;
    private readonly AppDbContext _context;
    public QuestionService(IDistributedCache cache, AppDbContext context)
    {
        _cache = cache;
        _context = context;
    }
    public async Task<QuestionDto> GetQuestionByIdAsync(int id)
    {
        var isPresent = await _cache.GetStringAsync(id);
        if (isPresent != null)
        {
            //return
        }
        var Question = await _context.questions.FirstOrDefaultAsync(x => x.QuestionId == id);
        if (Question == null)
        {
            //return message with a dto unprojected
        }
        //add to cache and return the question
        var key = $"Question_{id}";

    }
}
