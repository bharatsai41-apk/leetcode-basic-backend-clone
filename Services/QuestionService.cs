namespace leetcode.Services;

using System;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.EntityFrameworkCore;
using leetcode.AppContext;
using leetcode.Models;
using leetcode.Responses;

public class QuestionService
{
    private readonly IDistributedCache _cache;
    private readonly AppDbContext _context;

    public QuestionService(IDistributedCache cache, AppDbContext context)
    {
        _cache = cache;
        _context = context;
    }

    // 1. Get Question By ID (Plugs directly into your custom Response layout)
    public async Task<QuestionResponse<ICollection<string>>> GetQuestionByIdAsync(int id)
    {
        var cacheKey = $"Question_{id}";

        // Check Distributed Cache
        var cachedData = await _cache.GetStringAsync(cacheKey);
        if (cachedData != null)
        {
            var cachedResponse = JsonSerializer.Deserialize<QuestionResponse<ICollection<string>>>(cachedData);
            if (cachedResponse != null) return cachedResponse;
        }

        // Query Database (EF Core handles the JSON parsing behind the scenes due to .ToJson())
        var question = await _context.questions.FirstOrDefaultAsync(x => x.QuestionId == id);

        if (question == null)
        {
            // Uses your custom failure builder layout cleanly
            return QuestionResponse<ICollection<string>>.FailedQuestionResponse(
                status: false,
                questionId: id,
                message: $"Question with ID {id} not found."
            );
        }

        // Uses your custom success builder layout. 'question.Tags' passes straight in!
        var response = QuestionResponse<ICollection<string>>.SuccessQuestionResponse(
            status: true,
            questionId: question.QuestionId,
            description: question.Description ?? string.Empty,
            message: "Question successfully retrieved.",
            tags: question.Tags
        );

        // Save back to Distributed Cache
        var cacheOptions = new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10) };
        var serializedResponse = JsonSerializer.Serialize(response);
        await _cache.SetStringAsync(cacheKey, serializedResponse, cacheOptions);

        return response;
    }

    // 2. Get Questions By Tag List (Clean LINQ execution)
    public async Task<List<Question>> GetQuestionsByTagAsync(List<string> targetedTags)
    {
        // EF Core safely evaluates the .ToJson() column properties on the SQL side
        return await _context.questions
            .Where(q => q.Tags.All(t => targetedTags.Contains(t)))
            .ToListAsync();
    }
}
