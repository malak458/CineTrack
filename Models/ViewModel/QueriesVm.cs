namespace MonProjetMvc.Models.ViewModel;

public class QueriesVm
{
    public string GenreName { get; set; } = "";
    public bool CanDeleteGenre { get; set; }
    public List<Movie> ByGenreName { get; set; } = new();
    public List<Movie> OrderedByNameThenGenre { get; set; } = new();
    public List<Movie> ByGenreId { get; set; } = new();
    public PagedResult<Movie>? AvailablePaged { get; set; }
    public List<MovieListItemVm> MovieList { get; set; } = new();
    public List<GenreCountVm> CountByGenre { get; set; } = new();
    public List<Movie> SearchResult { get; set; } = new();
    public List<RentalHistoryItemVm> LastRentals { get; set; } = new();
    public List<MostRentedVm> MostRented { get; set; } = new();
    public List<Movie> NeverRented { get; set; } = new();
    public double AverageRentals { get; set; }
}