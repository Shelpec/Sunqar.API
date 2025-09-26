using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;
using Sunqar.Core.DTOs;
using Sunqar.Core.Interfaces;

namespace Sunqar.Infrastructure.ExternalServices;

public class OpenAiAssistantService : IAiAssistantService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly OpenAIClient _apiClient;

    public OpenAiAssistantService(IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;

        // Безопасно получаем ключ из конфигурации (которая читает User Secrets в режиме разработки)
        var apiKey = configuration["OpenAI:ApiKey"];
        if (string.IsNullOrEmpty(apiKey))
        {
            throw new InvalidOperationException("OpenAI API key is not configured.");
        }

        _apiClient = new OpenAIClient(apiKey);
    }

    public async Task<GeneratedTaskDto> GenerateTaskForLessonAsync(Guid lessonId)
    {
        // 1. Находим "рецепт" (промпт) в нашей базе данных
        var promptRecord = await _unitOfWork.AiTaskPrompts.GetByLessonIdAsync(lessonId);
        if (promptRecord == null)
        {
            throw new KeyNotFoundException($"AI Task Prompt for lesson id {lessonId} not found.");
        }

        // 2. Формируем запрос к AI. Это самая важная часть.
        // Мы даем AI роль ("системный промпт") и конкретную задачу ("пользовательский промпт").
        var messages = new List<Message>
        {
            new(Role.System, "You are Sunqar, a wise and precise AI falcon assisting a student developer. Your task is to generate a concise, practical programming problem based on a specific topic. The problem should be clear, solvable, and directly related to the user's prompt."),
            new(Role.User, promptRecord.PromptText)
        };

        var chatRequest = new ChatRequest(messages, model: "gpt-3.5-turbo");

        try
        {
            // 3. Отправляем запрос ("выпускаем сокола")
            var response = await _apiClient.ChatEndpoint.GetCompletionAsync(chatRequest);

            var generatedText = response.FirstChoice.Message.Content.Trim();

            return new GeneratedTaskDto { TaskText = generatedText };
        }
        catch (Exception ex)
        {
            // TODO: Добавить логгирование ошибки
            // В случае ошибки API OpenAI, возвращаем пользователю понятное сообщение
            throw new InvalidOperationException("Failed to generate task due to an external service error.", ex);
        }
    }
}