using SecExmWebApi.Entity;
using SecExmWebApi.Response;

namespace SystemWebApi.Services.Interfaces;

public interface IAccountService
{
    Task<List<Account>> GetAccountsAsync();
    Task<Response<Account>> GetAccountByIdAsync(int id);
    Task<Response<string>> AddAccountAsync(Account Account);
    Task<Response<string>> UpdateAccountAsync(Account Account);
    Task<Response<string>> DeleteAccountAsync(int id);
}