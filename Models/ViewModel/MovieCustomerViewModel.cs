using MonProjetMvc.Models;

namespace MonProjetMvc.Models.ViewModel;

public class MovieCustomerViewModel
{
    public Movie Movie { get; set; } = new();
    public List<Customer> Customers { get; set; } = new();
}