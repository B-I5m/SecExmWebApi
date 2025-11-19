using System.Net;
using SecExmWebApi.Services.Interfaces;
using SecExmWebApi.Data;
using SecExmWebApi.Services.Interfaces;
using Dapper;
using SecExmWebApi.Models;
using SecExmWebApi.Entity;
using SecExmWebApi.Response;
using SystemWebApi.Services.Interfaces;

namespace SecExmWebApi.Infrastructure.Interface;

public class AccountService(AppDbContext context):IAccountService
{
    public async Task<List<Account>> GetAccountsAsync()
    {
        try
        {
            using var conn = context.GetConnection();
            conn.Open();
            string query = "select * from accounts";
            var accounts = await conn.QueryAsync<Account>(query);
            return accounts.ToList();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<Response<Account>> GetAccountByIdAsync(int id)
    {
        try
        {
            using var conn = context.GetConnection();
            conn.Open();
            string query = "select * from accounts where id = @id";
            var account = await conn.QueryFirstOrDefaultAsync<Account>(query, new { id });
            return account == null ? new Response<Account>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                : new Response<Account>(HttpStatusCode.OK,"Found successfully!", account);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<Account>(HttpStatusCode.InternalServerError, "Internal Server Error!");
        }
    }

    public Task<Response<string>> AddAccountAsync(Account Account)
    {
        throw new NotImplementedException();
    }

    public async Task<Response<string>> CreateAccountAsync(Account Account)
    {
        try
        {
            using var conn = context.GetConnection();
            conn.Open();
          const  string query=@"insert into accounts (accountnumber,accounttype,balance,customerid) 
                           values (@accountnumber,@accounttype,@balance,@customerid)";
          var result = await conn.ExecuteAsync(query, Account);
          return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
              : new Response<string>(HttpStatusCode.OK, "Account created successfully!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error!");
        }
    }

    public async Task<Response<string>> UpdateAccountAsync(Account Account)
    {
        try
        {
            using var conn = context.GetConnection();
            conn.Open();
            string query="update accounts set accounttype=@accounttype,balance=@balance,customerid=@customerid";
            var result = await conn.ExecuteAsync(query, Account);
            return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                : new Response<string>(HttpStatusCode.OK, "Account updated successfully!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error!");
        }
    }

    public async Task<Response<string>> DeleteAccountAsync(int id)
    {
        try
        {
            using var conn = context.GetConnection();
            conn.Open();
            string query = "delete from accounts where id = @id";
            var result = await conn.ExecuteAsync(query, new { id });
            return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                : new Response<string>(HttpStatusCode.OK, "Account deleted successfully!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error!");
        }
    }
}