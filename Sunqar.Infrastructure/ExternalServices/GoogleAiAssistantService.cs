// --- ЭТОТ КОД ДОЛЖЕН СКОМПИЛИРОВАТЬСЯ ПОСЛЕ ИСПРАВЛЕНИЯ ЗАВИСИМОСТЕЙ ---

using LLMSharp.Google.Ai.Generativelanguage.V1Beta2;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Sunqar.Core.DTOs;
using Sunqar.Core.Interfaces;
using Grpc.Net.Client;
using System.Linq;
using Grpc.Core;
using OpenAI;
using LLMSharp.Google.Palm;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Sunqar.Infrastructure.ExternalServices;

public class GoogleAiAssistantService : IAiAssistantService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GoogleAiAssistantService> _logger;
    private readonly GenerativeServiceClient _generativeServiceClient;
    private readonly string _modelName = "models/gemini-1.5-pro-latest";

    public GoogleAiAssistantService(IUnitOfWork unitOfWork, IConfiguration configuration, ILogger<GoogleAiAssistantService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;

        var apiKey = configuration["GoogleAI:ApiKey"];
        if (string.IsNullOrEmpty(apiKey))
        {
            throw new InvalidOperationException("Google AI API key is not configured.");
        }

        var endpoint = "https://generativelanguage.googleapis.com";

        var httpClient = new HttpClient(new AddHeaderHttpHandler(apiKey));

        var channel = GrpcChannel.ForAddress(endpoint, new GrpcChannelOptions
        {
            HttpClient = httpClient
        });

        _generativeServiceClient = new GenerativeServiceClient(channel);
    }

    public async Task<GeneratedTaskDto> GenerateTaskForLessonAsync(Guid lessonId)
    {
        var promptRecord = await _unitOfWork.AiTaskPrompts.GetByLessonIdAsync(lessonId);
        if (promptRecord == null)
        {
            throw new KeyNotFoundException($"AI Task Prompt for lesson id {lessonId} not found.");
        }
        var fullPrompt = $"""
        System instructions: You are Sunqar, a wise and precise AI falcon assisting a student developer. Your task is to generate a concise, practical programming problem based on a specific topic. The problem should be clear, solvable, and directly related to the user's prompt.
        ---
        User prompt: {promptRecord.PromptText}
        """;
        var request = new GenerateContentRequest
        {
            Model = _modelName,
            Contents =
            {
                new Content { Parts = { new Part { Text = fullPrompt } } }
            }
        };
        try
        {
            var response = await _generativeServiceClient.GenerateContentAsync(request);
            var generatedText = string.Concat(response.Candidates.SelectMany(c => c.Content.Parts.Select(p => p.Text)));
            if (string.IsNullOrWhiteSpace(generatedText))
            {
                _logger.LogWarning("Google AI service returned an empty response for lesson {LessonId}", lessonId);
                throw new InvalidOperationException("AI service returned an empty response.");
            }
            return new GeneratedTaskDto { TaskText = generatedText.Trim() };
        }
        catch (RpcException ex)
        {
            _logger.LogError(ex, "gRPC error occurred while generating task from Google AI for lesson {LessonId}. Status: {StatusCode}", lessonId, ex.StatusCode);
            throw new InvalidOperationException("A communication error with the AI service occurred.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate task from Google AI service using LLMSharp for lesson {LessonId}", lessonId);
            throw new InvalidOperationException("Failed to generate task due to an external service error.", ex);
        }
    }
}


public class AddHeaderHttpHandler : HttpClientHandler
{
    private readonly string _apiKey;

    public AddHeaderHttpHandler(string apiKey)
    {
        _apiKey = apiKey;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Add("x-goog-api-key", _apiKey);
        return base.SendAsync(request, cancellationToken);
    }
}