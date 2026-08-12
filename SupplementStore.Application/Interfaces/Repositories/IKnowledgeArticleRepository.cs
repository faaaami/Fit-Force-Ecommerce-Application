using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Interfaces.Repositories;

public interface IKnowledgeArticleRepository
{
    Task<List<KnowledgeArticle>> GetAllAsync();

    Task<KnowledgeArticle?> SearchAsync(string question);

    Task AddAsync(KnowledgeArticle article);

    Task SaveChangesAsync();
}