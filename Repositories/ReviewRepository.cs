using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MonProjetMvc.Models;
using MonProjetMvc.Services;

namespace MonProjetMvc.Repositories;


public interface IReviewRepository
{
    Task<List<Review>> GetByMovieAsync(int movieId);
    Task AddAsync(Review review);
    Task<double> GetAverageAsync(int movieId);
}

public class ReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewRepository(IMongoClient client, IOptions<MongoSettings> options)
    {
        var db = client.GetDatabase(options.Value.Database);
        _reviews = db.GetCollection<Review>(options.Value.ReviewsCollection);
    }

    public async Task<List<Review>> GetByMovieAsync(int movieId)
        => await _reviews.Find(r => r.MovieId == movieId)
                         .SortByDescending(r => r.CreatedAt)
                         .ToListAsync();

    public Task AddAsync(Review review) => _reviews.InsertOneAsync(review);

    public async Task<double> GetAverageAsync(int movieId)
    {
        var result = await _reviews.Aggregate()
            .Match(r => r.MovieId == movieId)
            .Group(r => r.MovieId, g => new { Avg = g.Average(x => x.Rating) })
            .FirstOrDefaultAsync();
        return result?.Avg ?? 0;
    }
}