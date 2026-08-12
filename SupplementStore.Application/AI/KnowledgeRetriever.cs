using SupplementStore.Application.Interfaces.Repositories;

namespace SupplementStore.Application.AI;

public class KnowledgeRetriever
{
    private readonly IKnowledgeArticleRepository _repository;

    public KnowledgeRetriever(IKnowledgeArticleRepository repository)
    {
        _repository = repository;
    }

    public async Task<string> RetrieveAsync(string question)
    {
        var article = await _repository.SearchAsync(question);

        if (article == null)
        {
            return "";
        }

        return article.Content;
    }
}