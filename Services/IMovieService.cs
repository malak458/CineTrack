using MonProjetMvc.Models;
using MonProjetMvc.Models.ViewModel;

namespace MonProjetMvc.Services;

public interface IMovieService
{
    // CRUD
    Task<PagedResult<Movie>> GetPagedAsync(string? sortOrder, int page, int pageSize);
    Task<Movie?> GetByIdAsync(int id);
    Task CreateAsync(Movie movie);
    Task<bool> UpdateAsync(Movie input);
    Task DeleteAsync(int id);

    
    Task<List<Movie>> GetByGenreNameAsync(string genreName);                       
    Task<List<Movie>> GetOrderedByNameThenGenreAsync();                            
    Task<List<Movie>> GetByGenreIdAsync(Guid genreId);                             
    Task<PagedResult<Movie>> GetAvailableByGenrePagedAsync(Guid genreId, string? sortOrder, int page, int pageSize); // 4
    Task<List<Movie>> GetAvailableByGenreBadAsync(Guid genreId, int page, int pageSize);  

   
    Task<List<MovieListItemVm>> GetMovieListAsync();                               
    Task<List<GenreCountVm>> GetMovieCountByGenreAsync();                          
    Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable); 
}