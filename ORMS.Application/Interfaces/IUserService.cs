using ORMS.Application.DTO;
using System.Collections.Generic;

namespace ORMS.Application.Interfaces
{
    public interface IUserService
    {
        UserDto Login(string username, string password);

        List<UserDto> GetAll();
        long Add(UserDto dto);
        void Update(UserDto dto);
        void Delete(long userId);

    }
}