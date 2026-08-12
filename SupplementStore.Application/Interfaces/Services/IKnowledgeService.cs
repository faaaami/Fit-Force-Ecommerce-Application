using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Interfaces.Services;

public interface IKnowledgeService
{
    Task<KnowledgeArticle?> SearchAsync(string question);
}