using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using LiberAI.Models.DTOs;
using LiberAI.Entities;
namespace LiberAI.Interfaces.Services;

public interface ICustomerService
{
    Task<BaseResponse> CreateCustomer(CreateCustomerDto createCustomerDto);
    Task<BaseResponse> CreateCustomerWithGoogle(CreateGoogleCustomerDto createCustomerDto);
    Task<BaseResponse> UpdateCustomer(UpdateCustomerDto updateCustomerDto);
    Task<CustomerResponse> GetCustomerById(int userId);
    Task<BaseResponse> DeleteAccount(int userId);
    Task CreatePlanForNewUser(int userId, string email);
}