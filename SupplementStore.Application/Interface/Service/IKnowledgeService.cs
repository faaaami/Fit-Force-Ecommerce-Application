using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Interface.Service;

public interface IKnowledgeService
{
    Task<KnowledgeArticle?> SearchAsync(string question);
}