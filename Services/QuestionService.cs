namespace leetcode.Services;

using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.EntityFrameworkCore;
using AppContext;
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

    // Method now compiles cleanly without strict new() constraints
    public async Task<QuestionResponse<T>> GetQuestionByIdAsync<T>(int id)
    {
        string cacheKey = $"Question_{id}";

        // 1. Check Distributed Cache
        var cachedData = await _cache.GetStringAsync(cacheKey);
        if (cachedData != null)
        {
            var cachedResponse = JsonSerializer.Deserialize<QuestionResponse<T>>(cachedData);
            if (cachedResponse != null)
            {
                return cachedResponse;
            }
        }

        // 2. Query Database
        var question = await _context.questions.FirstOrDefaultAsync(x => x.QuestionId == id);
        if (question == null)
        {
            return QuestionResponse<T>.FailedQuestionResponse(
                status: false,
                questionId: id,
                message: $"Question with ID {id} not found."
            );
        }

        // 3. Deserialize JSON string from DB into Generic Type T
        T? mappedTags = null;
        if (!string.IsNullOrWhiteSpace(question.Tags))
        {
            try
            {
                mappedTags = JsonSerializer.Deserialize<T>(question.Tags);
            }
            catch (JsonException)
            {
                return QuestionResponse<T>.FailedQuestionResponse(
                    status: false,
                    questionId: id,
                    message: "Failed to deserialize question tags from database JSON format."
                );
            }
        }

        // 4. Generate Success Response (mappedTags can be null)
        var response = QuestionResponse<T>.SuccessQuestionResponse(
            status: true,
            questionId: question.QuestionId,
            description: question.Description ?? string.Empty,
            message: "Question successfully retrieved.",
            tags: mappedTags
        );

        // 5. Cache the entire response object
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
            SlidingExpiration = TimeSpan.FromMinutes(2)
        };

        var serializedResponse = JsonSerializer.Serialize(response);
        await _cache.SetStringAsync(cacheKey, serializedResponse, cacheOptions);
        return response;
    }
    public async Task<QuestionResponse<T>> GetQuestionsByTagAsync<T>(List<string> Tags)
    {

    }
    //run code method
    //
    //
    //
    //
    //
    //
    //
    //
    //
    //
    //
    //
    //
    //
    //
    //
    //
    //
    //
    //
    //
    // submit code method
}
