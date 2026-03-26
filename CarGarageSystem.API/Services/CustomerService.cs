using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using CarGarageSystem.API.Data;
using CarGarageSystem.API.DTOs;
using CarGarageSystem.API.Models;

namespace CarGarageSystem.API.Services;

public interface ICustomerService
{
    Task<PagedResult<CustomerDto>> GetCustomersAsync(int pageNumber, int pageSize, string? searchTerm, string sortBy, string sortDirection);
    Task<CustomerDto?> GetCustomerByIdAsync(int id);
    Task<CustomerDto> CreateCustomerAsync(CustomerCreateDto dto);
    Task<CustomerDto?> UpdateCustomerAsync(int id, CustomerCreateDto dto);
    Task<bool> DeleteCustomerAsync(int id);
}

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _context;

    public CustomerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<CustomerDto>> GetCustomersAsync(
        int pageNumber, int pageSize, string? searchTerm, string sortBy, string sortDirection)
    {
        var query = _context.Customers.AsQueryable();

        // Search
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            query = query.Where(c =>
                c.FirstName.ToLower().Contains(term) ||
                c.LastName.ToLower().Contains(term) ||
                c.Email.ToLower().Contains(term) ||
                c.Phone.Contains(term) ||
                c.VehicleRegistration.ToLower().Contains(term) ||
                c.CarMake.ToLower().Contains(term) ||
                c.CarModel.ToLower().Contains(term));
        }

        // Total count before pagination
        var totalCount = await query.CountAsync();

        // Sort
        query = ApplySort(query, sortBy, sortDirection);

        // Paginate
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(c => MapToDto(c))
            .ToListAsync();

        return new PagedResult<CustomerDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<CustomerDto?> GetCustomerByIdAsync(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        return customer == null ? null : MapToDto(customer);
    }

    public async Task<CustomerDto> CreateCustomerAsync(CustomerCreateDto dto)
    {
        var customer = new Customer
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address,
            VehicleRegistration = dto.VehicleRegistration,
            CarMake = dto.CarMake,
            CarModel = dto.CarModel,
            CarYear = dto.CarYear,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return MapToDto(customer);
    }

    public async Task<CustomerDto?> UpdateCustomerAsync(int id, CustomerCreateDto dto)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null) return null;

        customer.FirstName = dto.FirstName;
        customer.LastName = dto.LastName;
        customer.Email = dto.Email;
        customer.Phone = dto.Phone;
        customer.Address = dto.Address;
        customer.VehicleRegistration = dto.VehicleRegistration;
        customer.CarMake = dto.CarMake;
        customer.CarModel = dto.CarModel;
        customer.CarYear = dto.CarYear;
        customer.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(customer);
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null) return false;

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return true;
    }

    private static IQueryable<Customer> ApplySort(IQueryable<Customer> query, string sortBy, string sortDirection)
    {
        Expression<Func<Customer, object>> keySelector = sortBy.ToLower() switch
        {
            "firstname" => c => c.FirstName,
            "lastname" => c => c.LastName,
            "email" => c => c.Email,
            "phone" => c => c.Phone,
            "vehicleregistration" => c => c.VehicleRegistration,
            "carmake" => c => c.CarMake,
            "carmodel" => c => c.CarModel,
            "caryear" => c => c.CarYear,
            "createdat" => c => c.CreatedAt,
            _ => c => c.LastName
        };

        return sortDirection.ToLower() == "desc"
            ? query.OrderByDescending(keySelector)
            : query.OrderBy(keySelector);
    }

    private static CustomerDto MapToDto(Customer c) => new()
    {
        Id = c.Id,
        FirstName = c.FirstName,
        LastName = c.LastName,
        Email = c.Email,
        Phone = c.Phone,
        Address = c.Address,
        VehicleRegistration = c.VehicleRegistration,
        CarMake = c.CarMake,
        CarModel = c.CarModel,
        CarYear = c.CarYear,
        CreatedAt = c.CreatedAt,
        UpdatedAt = c.UpdatedAt
    };
}
