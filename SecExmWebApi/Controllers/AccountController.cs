using SecExmWebApi.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SecExmWebApi.Entity;
using SecExmWebApi.Infrastructure.Interface;
using SystemWebApi.Services.Interfaces;

namespace SecExmWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IAccountService AccountService;

    public AccountController(IAccountService AccountService)
    {
        this.AccountService = AccountService;
    }

    [HttpPost]
    public async Task<string> CreateAccountAsync(Account Account)
    {
        var result = await AccountService.AddAccountAsync((Account));
        string answer = (result > 0) ? "Account Added Succefully!" : "Account not added sussefully!"; 
        return answer;
    }

    [HttpPut]
    public async Task<string> UpdateAccountAsync(Account Account)
    {
        var result = await AccountService.UpdateAccountAsync(Account);
        string answer = (result > 0) ? "Account Update Succefully!" : "Account not update sussefully!"; 
        return answer;
    }

    [HttpDelete]
    public async Task<string> DeleteAccountAsync(int id)
    {
        var result = await AccountService.DeleteAccountAsync(id);
        string answer = (result > 0) ? "Account Delete Succefully!" : "Account not delete sussefully!";
        return answer;
    }
    [HttpGet ("By Id")]
    public async Task<Account?> ShowAccountByIdAsync(int id)
    {
        var result = await AccountService.GetAccountByIdAsync(id);
        return result;
    }
    [HttpGet]
    public async Task<List<Account>> ShowAccountsAsync()
    {
        var result = await AccountService.GetAccountsAsync();
        return result;
    }
}