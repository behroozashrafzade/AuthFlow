using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyApp.Application.DTOs;
using MyApp.Application.Interfaces;
using MyApp.Domain;
using MyApp.Domain.modelsResult;
using MyApp.Domain.Validator;

namespace MyApp.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;

        }

        public Result Register(RegisterRequest request)
        {
            var user = new User
            {
                Username = request.Username,
                PasswordHash = Hash(request.Password),
                Email = request.Email
            };

            if (!UserValidator.IsValid(user, out var errors))
                return Result.Failure(string.Join(" | ", errors));

            var existsResult = _userRepository.Exists(user.Username);
            if (!existsResult.IsSuccess)
                return Result.Failure(existsResult.Error);

            if (existsResult.Value)
                return Result.Failure("Username is already registered.");

            return _userRepository.Add(user);

        }

        public Result<User> Login(LoginRequest request)
        {
            var userResult = _userRepository.GetByUsername(request.Username);
            if (!userResult.IsSuccess)
                return Result<User>.Failure(userResult.Error);
            var user = userResult.Value;
            if (!VerifyPassword(request.Password, user.PasswordHash))
                return Result<User>.Failure("The username or password is incorrect.");

            return Result<User>.Success(user);

        }



        private string Hash(string password)
        {
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }

        private bool VerifyPassword(string input, string hash)
        {
            return Hash(input) == hash;
        }

    }
}
