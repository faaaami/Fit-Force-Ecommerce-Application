using Microsoft.EntityFrameworkCore;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Domain.Entities;
using SupplementStore.Infrastructure.Persistence;

namespace SupplementStore.Infrastructure.Repositories;

public class KnowledgeArticleRepository : IKnowledgeArticleRepository
{
    private readonly AppDbContext _context;

    public KnowledgeArticleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<KnowledgeArticle>> GetAllAsync()
    {
        return await _context.KnowledgeArticles.ToListAsync();
    }

    public async Task AddAsync(KnowledgeArticle article)
    {
        await _context.KnowledgeArticles.AddAsync(article);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<KnowledgeArticle?> SearchAsync(string question)
    {
        question = question.ToLower();

        var words = question
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length > 2)
            .ToList();

        var articles = await _context.KnowledgeArticles.ToListAsync();

        var bestMatch = articles
            .Select(article => new
            {
                Article = article,
                Score = words.Count(word =>
                    article.Title.ToLower().Contains(word) ||
                    article.Category.ToLower().Contains(word) ||
                    article.Content.ToLower().Contains(word))
            })
            .OrderByDescending(x => x.Score)
            .FirstOrDefault();

        if (bestMatch == null || bestMatch.Score == 0)
            return null;

        return bestMatch.Article;
    }
}