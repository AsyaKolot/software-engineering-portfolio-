using Data.Entities;

namespace Repositories.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> FindCustomerAsync(string cardOrPhone);
    Task<Customer?> GetCustomerByIdAsync(int customerId);
    Task<List<Discount>> GetAllDiscountsAsync();
}