using AutoMapper;
using Sunqar.Core.DTOs;
using Sunqar.Core.Entities;
using Sunqar.Core.Interfaces;

namespace Sunqar.Core.Services;

public class AiTaskPromptService : IAiTaskPromptService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AiTaskPromptService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AiTaskPromptViewDto> CreateOrUpdatePromptForLessonAsync(Guid lessonId, AiTaskPromptUpsertDto promptDto)
    {
        // 1. Убедимся, что сам урок существует
        var lesson = await _unitOfWork.Lessons.GetByIdAsync(lessonId);
        if (lesson == null)
        {
            throw new KeyNotFoundException($"Lesson with id {lessonId} not found.");
        }

        // 2. Ищем существующий промпт для этого урока
        var existingPrompt = await _unitOfWork.AiTaskPrompts.GetByLessonIdAsync(lessonId);

        if (existingPrompt == null)
        {
            // 3a. Создаем новый, если не нашли
            var newPrompt = _mapper.Map<AiTaskPrompt>(promptDto);
            newPrompt.LessonId = lessonId;
            await _unitOfWork.AiTaskPrompts.AddAsync(newPrompt);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<AiTaskPromptViewDto>(newPrompt);
        }
        else
        {
            // 3b. Обновляем существующий
            _mapper.Map(promptDto, existingPrompt);
            _unitOfWork.AiTaskPrompts.Update(existingPrompt);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<AiTaskPromptViewDto>(existingPrompt);
        }
    }

    public async Task<bool> DeletePromptForLessonAsync(Guid lessonId)
    {
        var prompt = await _unitOfWork.AiTaskPrompts.GetByLessonIdAsync(lessonId);
        if (prompt == null) return false;

        _unitOfWork.AiTaskPrompts.Remove(prompt);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<AiTaskPromptViewDto?> GetPromptForLessonAsync(Guid lessonId)
    {
        var prompt = await _unitOfWork.AiTaskPrompts.GetByLessonIdAsync(lessonId);
        return _mapper.Map<AiTaskPromptViewDto>(prompt);
    }
}