using System.Collections.Generic;
using System.Linq;
using ORMS.Application.DTO;
using ORMS.Application.Interfaces;
using ORMS.Domain.Entities;
using ORMS.Domain.Interfaces;

namespace ORMS.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public UserDto Login(string username, string password)
        {
            if (!_userRepository.ValidateCredentials(username, password))
                return null;

            var user = _userRepository.GetByUsername(username);
            if (user == null)
                return null;

            return new UserDto
            {
                UserID = user.UserID,
                UserName = user.UserName,
                UserFullname = user.UserFullname,
                UserTellerCode = user.UserTellerCode
            };
        }

        public List<UserDto> GetAll() =>
            _userRepository.GetAll().Select(ToDto).ToList();

        public long Add(UserDto dto)
        {
            Validate(dto, isNew: true);

            var user = new User
            {
                UserName = dto.UserName,
                UserFullname = dto.UserFullname,
                IsActive = dto.IsActive,
                UserTellerCode = dto.UserTellerCode
            };

            return _userRepository.Add(user, dto.Password);
        }

        public void Update(UserDto dto)
        {
            Validate(dto, isNew: false);

            var user = new User
            {
                UserID = dto.UserID,
                UserName = dto.UserName,
                UserFullname = dto.UserFullname,
                IsActive = dto.IsActive,
                UserTellerCode = dto.UserTellerCode
            };

            _userRepository.Update(user, dto.Password);
        }

        public void Delete(long userId) => _userRepository.Delete(userId);

        private static void Validate(UserDto dto, bool isNew)
        {
            if (string.IsNullOrWhiteSpace(dto.UserName))
                throw new System.ArgumentException("Username is required.");

            if (string.IsNullOrWhiteSpace(dto.UserFullname))
                throw new System.ArgumentException("Full name is required.");

            if (isNew && string.IsNullOrWhiteSpace(dto.Password))
                throw new System.ArgumentException("Password is required for a new user.");

            if (!string.IsNullOrWhiteSpace(dto.Password) && dto.Password.Length < 6)
                throw new System.ArgumentException("Password must be at least 6 characters.");
        }

        private static UserDto ToDto(User u) => new UserDto
        {
            UserID = u.UserID,
            UserName = u.UserName,
            UserFullname = u.UserFullname,
            IsActive = u.IsActive,
            UserTellerCode = u.UserTellerCode
        };
    }
}