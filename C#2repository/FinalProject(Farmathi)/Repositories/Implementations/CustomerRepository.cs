using Data;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;

namespace Repositories.Implementations;

public class CustomerRepository : ICustomerRepository
{
    private readonly PharmacyDbContext _context;
    public CustomerRepository(PharmacyDbContext context) => _context = context;

    public Task<Customer?> FindCustomerAsync(string cardOrPhone)
    {
        var term = cardOrPhone.Trim();
        return _context.Customers
            .Include(c => c.Discount)
            .FirstOrDefaultAsync(c => c.CardNumber == term || c.Phone.Contains(term));
    }

    public Task<Customer?> GetCustomerByIdAsync(int customerId) =>
        _context.Customers.Include(c => c.Discount).FirstOrDefaultAsync(c => c.CustomerId == customerId);

    public Task<List<Discount>> GetAllDiscountsAsync() =>
        _context.Discounts.OrderByDescending(d => d.MinAmount).ToListAsync();
}