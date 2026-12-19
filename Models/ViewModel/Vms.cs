namespace MonProjetMvc.Models.ViewModel;

public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalPages);
public record MovieListItemVm(string Name, string GenreName, bool IsAvailable);
public record GenreCountVm(string GenreName, int MovieCount);
public record RentalHistoryItemVm(int RentalId, string MovieTitle, DateTime RentedAt);
public record MostRentedVm(string MovieTitle, int RentalCount);
public record UserListItemVm(string Email, string City);