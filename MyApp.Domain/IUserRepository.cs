using MyApp.Domain.modelsResult;

namespace MyApp.Domain;

public interface IUserRepository
{
    Result<User> GetByUsername(string  username);
    Result Add(User  user);
    Result Update(User user);
    Result Delete(User user);
    Result<bool> Exists(string username);

}