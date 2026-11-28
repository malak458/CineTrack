using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MonProjetMvc.Models;

namespace MonProjetMvc.Services;

public class ReviewService
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewService(IMongoClient client, IOptions<MongoSettings> opt)
    {
        var db = client.GetDatabase(opt.Value.Database);
        _reviews = db.GetCollection<Review>(opt.Value.ReviewsCollection);
    }

    // 1. Tous les avis d'un film
    public async Task<List<Review>> GetByMovieAsync(int movieId)
        => await _reviews.Find(r => r.MovieId == movieId)
                         .SortByDescending(r => r.CreatedAt)
                         .ToListAsync();

    // 2. Insérer un avis
    public Task AddAsync(Review review) => _reviews.InsertOneAsync(review);

    // 3. Moyenne des notes (agrégation côté serveur MongoDB)
    public async Task<double> GetAverageAsync(int movieId)
    {
        var result = await _reviews.Aggregate()
            .Match(r => r.MovieId == movieId)
            .Group(r => r.MovieId, g => new { Avg = g.Average(x => x.Rating) })
            .FirstOrDefaultAsync();
        return result?.Avg ?? 0;
    }
}