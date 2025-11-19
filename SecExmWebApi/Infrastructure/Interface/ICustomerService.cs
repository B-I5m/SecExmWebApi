
using SecExmWebApi.Models.DTOs;
using SecExmWebApi.Response;

namespace SecExmWebApi.Services.Interfaces;

public interface ICustomerService
{
    Task<List<Customer>> GetAllCustomersAsync();
    Task<Response<Customer>> GetCustomerByIdAsync(int id);
    Task<Response<string>> CreateCustomerAsync(CustomerCreateRequestDto customerDto);
    Task<Response<string>> UpdateCustomerAsync(Customer customer);
    Task<Response<string>> DeleteCustomerAsync(int id);
    
}