using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Services;

public class KnowledgeService : IKnowledgeService
{
    private readonly IKnowledgeArticleRepository _repository;

    public KnowledgeService(
        IKnowledgeArticleRepository repository)
    {
        _repository = repository;
    }

    public async Task<KnowledgeArticle?> SearchAsync(string question)
    {
        return await _repository.SearchAsync(question);
    }
}