using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyApp.Application.DTOs;
using MyApp.Domain;
using MyApp.Domain.modelsResult;

namespace MyApp.Application.Interfaces
{
    public interface IUserService
    {
        Result Register(RegisterRequest request);
        Result<User>Login(LoginRequest request);


    }
}
