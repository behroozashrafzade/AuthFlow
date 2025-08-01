using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyApp.Domain;
using MyApp.Domain.modelsResult;

namespace MyApp.Application.Interfaces
{
    public interface IUserService
    {
        Result Register(string username, string password);
        Result<User>Login(string  username, string password);


    }
}
