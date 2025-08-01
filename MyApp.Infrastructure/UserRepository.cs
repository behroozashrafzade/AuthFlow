using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyApp.Domain;
using MyApp.Domain.modelsResult;
using Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.Mapping;

namespace MyApp.Infrastructure
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _appDbContext;

        public UserRepository(AppDbContext context)
        {
            _appDbContext = context;
        }
        public Result<User?> GetByUsername(string username)
        {
            var user = _appDbContext.Users.FirstOrDefault(u => u.Username == username);
            if (user == null)
                return Result<User?>.Failure("User not found .");

            return Result<User?>.Success(user);
        }

        public Result Add(User user)
        {
            if (_appDbContext.Users.Any(u => u.Username == user.Username))
                return Result.Failure("User Already Exists.");
            _appDbContext.Users.Add(user);
            _appDbContext.SaveChanges();
            return Result.Success();
        }

        public Result Update(User user)
        {
            var existing = _appDbContext.Users.Find(user.Id);
            if (existing == null)
                return Result.Failure("User does not exist.");
            existing.Username = user.Username;
            existing.PasswordHash = user.PasswordHash;
            existing.Email = user.Email;

            _appDbContext.SaveChanges();
            return Result.Success();
        }

        public Result Delete(User user)
        {
            var existing = _appDbContext.Users.Find(user.Id);
            if (existing == null)
                return Result.Failure("User does not exist.");

            _appDbContext.Remove(existing);
            _appDbContext.SaveChanges();
            return Result.Success();
        }

        public Result<bool> Exists(string username)
        {
            var exists = _appDbContext.Users.Any(u => u.Username == username);
            return Result<bool>.Success(exists);
        }
    }
}
