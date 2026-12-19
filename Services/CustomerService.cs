
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MonProjetMvc.Data;
using MonProjetMvc.Models.ViewModel;
using MonProjetMvc.Models;
using MonProjetMvc.Repositories;

namespace MonProjetMvc.Services;

public interface ICustomerService
{
    Task<List<CustomerListItemViewModel>> GetListAsync();

    Task<List<MembershipType>> GetMembershipTypesAsync();

    Task CreateAsync(Customer customer);

    Task<int> EnsureCustomerForUserAsync(ApplicationUser user);
}

public class CustomerService : ICustomerService
{
    private readonly IGenericRepository<Customer> _customers;
    private readonly IGenericRepository<MembershipType> _memberships;
    private readonly IUnitOfWork<RentalDbContext> _uow;
    private readonly UserManager<ApplicationUser> _userManager;

    public CustomerService(
        IGenericRepository<Customer> customers,
        IGenericRepository<MembershipType> memberships,
        IUnitOfWork<RentalDbContext> uow,
        UserManager<ApplicationUser> userManager)
    {
        _customers = customers;
        _memberships = memberships;
        _uow = uow;
        _userManager = userManager;
    }

    public Task<List<CustomerListItemViewModel>> GetListAsync()
        => _customers.Query()
            .OrderBy(c => c.Name)
            .Select(c => new CustomerListItemViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email,
                MembershipName = c.MembershipType!.Name,
                DiscountPercent = c.MembershipType!.DiscountPercent
            })
            .ToListAsync();

    public Task<List<MembershipType>> GetMembershipTypesAsync()
        => _memberships.GetAllAsync();

    public async Task CreateAsync(Customer customer)
    {
        await _customers.AddAsync(customer);
        await _uow.SaveChangesAsync();
    }

    public async Task<int> EnsureCustomerForUserAsync(ApplicationUser user)
    {
        if (user.CustomerId is int existing)
            return existing;

        var email = user.Email ?? user.UserName ?? user.Id;

        var customer = await _customers.Query()
            .FirstOrDefaultAsync(c => c.Email == email);

        int customerId;

        if (customer is null)
        {
            var created = new Customer
            {
                Name = user.UserName ?? email,
                Email = email,
                MembershipTypeId = 1
            };

            await _customers.AddAsync(created);
            await _uow.SaveChangesAsync();
            customerId = created.Id;
        }
        else
        {
            customerId = customer.Id;
        }

        user.CustomerId = customerId;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
            throw new InvalidOperationException(
                "Impossible de lier le client à l'utilisateur.");

        return customerId;
    }
}
